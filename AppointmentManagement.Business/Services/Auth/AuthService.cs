using AppointmentManagement.Business.Common.Jwt;
using AppointmentManagement.Business.Common.Results;
using AppointmentManagement.Business.DTOs.Auth;
using AppointmentManagement.Business.DTOs.RefreshTokens;
using AppointmentManagement.Business.DTOs.Users;
using AppointmentManagement.Business.Interfaces.Auth;
using AppointmentManagement.Business.Interfaces.Services;
using AppointmentManagement.Business.Interfaces.UnitOfWork;
using AppointmentManagement.Domain.Entities;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using System.Security.Cryptography;
using System.Text;

namespace AppointmentManagement.Business.Services.Auth
{
    public class AuthService : IAuthService
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IPasswordHasher _passwordHasher;
        private readonly IJwtTokenService _jwtTokenService;
        private readonly JwtSettings _jwtSettings;
        private readonly AuthValidator _validator;
        private readonly ILogger<AuthService> _logger;

        public AuthService(
            IUnitOfWork unitOfWork,
            IPasswordHasher passwordHasher,
            IJwtTokenService tokenService,
            IOptions<JwtSettings> jwtSettings,
            AuthValidator validator,
            ILogger<AuthService> logger)
        {
            _unitOfWork = unitOfWork;
            _passwordHasher = passwordHasher;
            _jwtTokenService = tokenService;
            _jwtSettings = jwtSettings.Value;
            _validator = validator;
            _logger = logger;
        }

        public async Task<ServiceResult<AuthResponseDto>> LoginAsync(LoginRequestDto loginRequestDto, CancellationToken cancellation = default)
        {
            ArgumentNullException.ThrowIfNull(loginRequestDto);

            var validation = _validator.ValidateLogin(loginRequestDto);
            if (!validation.IsValid)
            {
                _logger.LogWarning("Login validation failed for user: {UserName}", loginRequestDto.UserName);
                return ServiceResult<AuthResponseDto>.ValidationFail(validation);
            }

            var user = await _unitOfWork.Users.GetProjectedAsync
                (
                    u => u.UserName == loginRequestDto.UserName,
                    u => new UserAuthDto
                    {
                        UserId = u.UserId,
                        UserName = u.UserName,
                        PasswordHash = u.PasswordHash,
                        RoleId = u.RoleId,
                        RoleName = u.Role.RoleName,
                        IsActive = u.IsActive,
                        IsDeleted = u.IsDeleted
                    },
                    cancellation
                );

            if (user is null || !user.IsActive || user.IsDeleted)
            {
                _logger.LogWarning("Login failed: User not found or inactive/deleted. UserName: {UserName}", loginRequestDto.UserName);
                return ServiceResult<AuthResponseDto>.Unauthorized("InvalidCredentials");
            }

            var passwordStatus = _passwordHasher.VerifyHashedPassword(loginRequestDto.Password, user.PasswordHash);
            if (passwordStatus == PasswordVerificationStatus.Failed)
            {
                _logger.LogWarning("Login failed: Invalid password for user: {UserName}", loginRequestDto.UserName);
                return ServiceResult<AuthResponseDto>.Unauthorized("InvalidCredentials");
            }

            if (passwordStatus == PasswordVerificationStatus.SuccessRehashNeeded)
            {
                try
                {
                    var newHash = _passwordHasher.HashPassword(loginRequestDto.Password);
                    var updated = await _unitOfWork.Users.UpdatePasswordHashAsync(user.UserId, newHash, cancellation);

                    if (updated)
                    {
                        _logger.LogInformation("Password hash upgraded for UserId: {UserId}", user.UserId);
                    }
                    else
                    {
                        _logger.LogWarning("Password hash upgrade skipped: user not found. UserId: {UserId}", user.UserId);
                    }
                }
                catch (Exception ex)
                {
                    _logger.LogError(ex, "Failed to upgrade password hash for UserId: {UserId}", user.UserId);
                }
            }

            var now = DateTime.UtcNow;

            var accessToken = _jwtTokenService.GenerateAccessToken(user.UserId, user.UserName, user.RoleName);
            var accessTokenExpiresAt = now.AddMinutes(_jwtSettings.AccessTokenExpirationMinutes);

            var refreshToken = Convert.ToBase64String(RandomNumberGenerator.GetBytes(64));
            var refreshTokenHash = Convert.ToHexString(SHA256.HashData(Encoding.UTF8.GetBytes(refreshToken)));

            var refreshTokenEntity = new RefreshToken
            {
                UserId = user.UserId,
                TokenHash = refreshTokenHash,
                ExpiresAt = now.AddDays(_jwtSettings.RefreshTokenExpirationDays),
                CreatedAt = now,
                RevokedAt = null
            };

            await _unitOfWork.RefreshTokens.AddAsync(refreshTokenEntity, cancellation);
            await _unitOfWork.SaveChangesAsync(cancellation);

            _logger.LogInformation("User successfully logged in. UserId: {UserId}, UserName: {UserName}", user.UserId, user.UserName);

            var response = new AuthResponseDto
            {
                AccessToken = accessToken,
                ExpiresAt = accessTokenExpiresAt,
                RefreshToken = refreshToken
            };

            return ServiceResult<AuthResponseDto>.Ok(response);
        }
        public async Task<ServiceResult<bool>> LogoutAsync(LogoutRequestDto dto, CancellationToken cancellation = default)
        {
            ArgumentNullException.ThrowIfNull(dto);

            if (string.IsNullOrWhiteSpace(dto.RefreshToken))
            {
                _logger.LogWarning("Logout failed: RefreshToken is missing or empty.");
                return ServiceResult<bool>.ValidationError("RefreshTokenRequired");
            }

            var tokenHash = Convert.ToHexString(SHA256.HashData(Encoding.UTF8.GetBytes(dto.RefreshToken)));
            var storedToken = await _unitOfWork.RefreshTokens.GetProjectedAsync
                (
                     rt => rt.TokenHash == tokenHash,
                     rt => new RefreshTokenDto
                     {
                         RefreshTokenId = rt.RefreshTokenId,
                         UserId = rt.UserId,
                         TokenHash = rt.TokenHash,
                         ExpiresAt = rt.ExpiresAt,
                         CreatedAt = rt.CreatedAt,
                         RevokedAt = rt.RevokedAt
                     },
                     cancellation
                );

            if (storedToken is null || storedToken.RevokedAt.HasValue)
            {
                _logger.LogInformation("Logout: Token not found or already revoked (Idempotent success).");
                return ServiceResult<bool>.Ok(true);
            }

            var now = DateTime.UtcNow;

            bool revoked = await _unitOfWork.RefreshTokens.RevokeAsync(storedToken.RefreshTokenId, now, cancellation);
            if (!revoked)
            {
                _logger.LogError("Logout failed: Could not revoke token ID: {RefreshTokenId}", storedToken.RefreshTokenId);
                return ServiceResult<bool>.Failure("LogoutFailed");
            }

            await _unitOfWork.SaveChangesAsync(cancellation);

            _logger.LogInformation("User successfully logged out. RefreshTokenId: {RefreshTokenId}", storedToken.RefreshTokenId);
            return ServiceResult<bool>.Ok(true);
        }
        public async Task<ServiceResult<AuthResponseDto>> RefreshTokenAsync(RefreshTokenRequestDto dto, CancellationToken cancellation = default)
        {
            ArgumentNullException.ThrowIfNull(dto);

            if (string.IsNullOrWhiteSpace(dto.RefreshToken))
            {
                _logger.LogWarning("RefreshToken failed: RefreshToken is missing or empty.");
                return ServiceResult<AuthResponseDto>.ValidationError("RefreshTokenRequired");
            }

            var tokenHash = Convert.ToHexString(SHA256.HashData(Encoding.UTF8.GetBytes(dto.RefreshToken)));
            var storedToken = await _unitOfWork.RefreshTokens.GetProjectedAsync
                (
                     rt => rt.TokenHash == tokenHash,
                     rt => new RefreshTokenDto
                     {
                         RefreshTokenId = rt.RefreshTokenId,
                         UserId = rt.UserId,
                         TokenHash = rt.TokenHash,
                         ExpiresAt = rt.ExpiresAt,
                         CreatedAt = rt.CreatedAt,
                         RevokedAt = rt.RevokedAt
                     },
                     cancellation
                );

            var now = DateTime.UtcNow;

            if (storedToken is null || storedToken.RevokedAt.HasValue || storedToken.ExpiresAt <= now)
            {
                _logger.LogWarning("RefreshToken failed: Token is invalid, revoked, or expired.");
                return ServiceResult<AuthResponseDto>.Unauthorized("InvalidRefreshToken");
            }

            var user = await _unitOfWork.Users.GetProjectedAsync(
                u => u.UserId == storedToken.UserId,
                u => new UserAuthDto
                {
                    UserId = u.UserId,
                    UserName = u.UserName,
                    PasswordHash = u.PasswordHash,
                    RoleId = u.RoleId,
                    RoleName = u.Role.RoleName,
                    IsActive = u.IsActive,
                    IsDeleted = u.IsDeleted
                },
                cancellation
            );

            if (user is null || !user.IsActive || user.IsDeleted)
            {
                _logger.LogWarning("RefreshToken failed: Associated user not found or inactive/deleted. UserId: {UserId}", storedToken.UserId);
                return ServiceResult<AuthResponseDto>.Unauthorized("InvalidRefreshToken");
            }

            var newAccessToken = _jwtTokenService.GenerateAccessToken(user.UserId, user.UserName, user.RoleName);

            var accessTokenExpiresAt = now.AddMinutes(_jwtSettings.AccessTokenExpirationMinutes);

            var newRefreshToken = Convert.ToBase64String(RandomNumberGenerator.GetBytes(64));
            var newRefreshTokenHash = Convert.ToHexString(SHA256.HashData(Encoding.UTF8.GetBytes(newRefreshToken)));

            var newRefreshTokenEntity = new RefreshToken
            {
                UserId = user.UserId,
                TokenHash = newRefreshTokenHash,
                ExpiresAt = now.AddDays(_jwtSettings.RefreshTokenExpirationDays),
                CreatedAt = now,
                RevokedAt = null
            };

            bool transactionStarted = false;

            try
            {
                await _unitOfWork.BeginTransactionAsync(cancellation);
                transactionStarted = true;

                bool revoked = await _unitOfWork.RefreshTokens.RevokeAsync(storedToken.RefreshTokenId, now, cancellation);

                if (!revoked)
                {
                    _logger.LogWarning("RefreshToken transaction failed: Could not revoke old token ID: {RefreshTokenId}", storedToken.RefreshTokenId);
                    await _unitOfWork.RollbackTransactionAsync(cancellation);
                    return ServiceResult<AuthResponseDto>.Unauthorized("InvalidRefreshToken");
                }

                await _unitOfWork.RefreshTokens.AddAsync(newRefreshTokenEntity, cancellation);
                await _unitOfWork.SaveChangesAsync(cancellation);

                await _unitOfWork.CommitTransactionAsync(cancellation);
                transactionStarted = false;

                _logger.LogInformation("Successfully refreshed token for UserId: {UserId}", user.UserId);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "An error occurred during RefreshToken transaction for UserId: {UserId}", user.UserId);

                if (transactionStarted)
                {
                    try
                    {
                        await _unitOfWork.RollbackTransactionAsync(cancellation);
                    }
                    catch (Exception rollbackEx)
                    {
                        _logger.LogError(rollbackEx, "Failed to rollback RefreshToken transaction.");
                    }
                }

                throw;
            }

            var response = new AuthResponseDto
            {
                AccessToken = newAccessToken,
                ExpiresAt = accessTokenExpiresAt,
                RefreshToken = newRefreshToken
            };

            return ServiceResult<AuthResponseDto>.Ok(response);
        }
    }
}