using AppointmentManagement.Business.Common.CurrentUser;
using AppointmentManagement.Business.Common.Helpers;
using AppointmentManagement.Business.Common.Pagination;
using AppointmentManagement.Business.Common.Results;
using AppointmentManagement.Business.DTOs.Users;
using AppointmentManagement.Business.Interfaces.Auth;
using AppointmentManagement.Business.Interfaces.Services;
using AppointmentManagement.Business.Interfaces.UnitOfWork;
using AppointmentManagement.Domain.Entities;
using AppointmentManagement.Domain.Enums;
using Microsoft.Extensions.Logging;
using System.Linq.Expressions;

namespace AppointmentManagement.Business.Services.Users
{
    public class UserService : IUserService
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly ICurrentUserService _currentUser;
        private readonly ILogger<UserService> _logger;
        private readonly IEmailService _emailService;
        private readonly ISmsService _smsService;
        private readonly IPasswordHasher _passwordHasher;
        private readonly UserValidator _validator;
        private const int MaxOtpAttempts = 3;

        public UserService(
            IUnitOfWork unitOfWork,
            ICurrentUserService currentUser,
            ILogger<UserService> logger,
            UserValidator validator,
            IEmailService emailService,
            ISmsService smsService,
            IPasswordHasher passwordHasher)
        {
            _unitOfWork = unitOfWork;
            _currentUser = currentUser;
            _logger = logger;
            _validator = validator;
            _emailService = emailService;
            _smsService = smsService;
            _passwordHasher = passwordHasher;
        }

        // ================================
        // Read Operations
        // ================================

        public async Task<ServiceResult<UserDto>> GetUserByIdAsync(int id, CancellationToken cancellationToken = default)
        {
            if (id <= 0)
                return ServiceResult<UserDto>.ValidationError("InvalidUserId");

            if (!_currentUser.TryGetUserId(out int currentUserId))
                return ServiceResult<UserDto>.Unauthorized("UserNotAuthenticated");

            if (!_currentUser.HasAdminOrEmployeeRole() && id != currentUserId)
                return ServiceResult<UserDto>.Forbidden("NotAllowed");

            var result = await _unitOfWork.Users.GetProjectedAsync(u => u.UserId == id, UserProjection, cancellationToken);
            if (result is null)
                return ServiceResult<UserDto>.NotFound("UserNotFound");

            return ServiceResult<UserDto>.Ok(result);
        }
        public async Task<ServiceResult<UserDto>> GetUserByUserNameAsync(string userName, CancellationToken cancellationToken = default)
        {
            if (string.IsNullOrWhiteSpace(userName))
                return ServiceResult<UserDto>.ValidationError("UserNameRequired");

            if (!_currentUser.TryGetUserId(out _))
                return ServiceResult<UserDto>.Unauthorized("UserNotAuthenticated");

            if (!_currentUser.HasAdminOrEmployeeRole() && userName != _currentUser.UserName)
                return ServiceResult<UserDto>.Forbidden("NotAllowed");

            var result = await _unitOfWork.Users.GetProjectedAsync(u => u.UserName == userName, UserProjection, cancellationToken);
            if (result is null)
                return ServiceResult<UserDto>.NotFound("UserNotFound");

            return ServiceResult<UserDto>.Ok(result);
        }
        public async Task<ServiceResult<UserDetailsDto>> GetUserDetailsByIdAsync(int id, CancellationToken cancellationToken = default)
        {
            if (id <= 0)
                return ServiceResult<UserDetailsDto>.ValidationError("InvalidUserId");

            if (!_currentUser.TryGetUserId(out _))
                return ServiceResult<UserDetailsDto>.Unauthorized("UserNotAuthenticated");

            if (!_currentUser.IsInRole(enRole.Admin))
                return ServiceResult<UserDetailsDto>.Forbidden("NotAllowed");

            var result = await _unitOfWork.Users.GetProjectedAsync(u => u.UserId == id, UserDetailsProjection, cancellationToken);
            if (result is null)
                return ServiceResult<UserDetailsDto>.NotFound("UserNotFound");

            return ServiceResult<UserDetailsDto>.Ok(result);
        }
        public async Task<ServiceResult<UserDetailsDto>> GetUserDetailsByUserNameAsync(string userName, CancellationToken cancellationToken = default)
        {
            if (string.IsNullOrWhiteSpace(userName))
                return ServiceResult<UserDetailsDto>.ValidationError("UserNameRequired");

            if (!_currentUser.TryGetUserId(out _))
                return ServiceResult<UserDetailsDto>.Unauthorized("UserNotAuthenticated");

            if (!_currentUser.IsInRole(enRole.Admin))
                return ServiceResult<UserDetailsDto>.Forbidden("NotAllowed");

            var result = await _unitOfWork.Users.GetProjectedAsync(u => u.UserName == userName, UserDetailsProjection, cancellationToken);
            if (result is null)
                return ServiceResult<UserDetailsDto>.NotFound("UserNotFound");

            return ServiceResult<UserDetailsDto>.Ok(result);
        }
        public async Task<ServiceResult<PagedResult<UserDetailsDto>>> GetPageAsync(int pageNumber = 1, int pageSize = 20, CancellationToken cancellationToken = default)
        {
            if (!_currentUser.TryGetUserId(out _))
                return ServiceResult<PagedResult<UserDetailsDto>>.Unauthorized("UserNotAuthenticated");

            if (!_currentUser.IsInRole(enRole.Admin))
                return ServiceResult<PagedResult<UserDetailsDto>>.Forbidden("NotAllowed");

            pageNumber = pageNumber <= 0 ? 1 : pageNumber;
            pageSize = (pageSize <= 0 || pageSize > 100) ? 20 : pageSize;

            var result = await _unitOfWork.Users.GetPageAsync(
                pageNumber: pageNumber,
                pageSize: pageSize,
                orderBy: u => u.UserId,
                selector: UserDetailsProjection,
                predicate: null,
                descending: true,
                cancellationToken
            );

            return ServiceResult<PagedResult<UserDetailsDto>>.Ok(result);
        }

        // ================================
        // Write Operations
        // ================================

        public async Task<ServiceResult<UserDto>> CreateUserAsync(CreateUserDto dto, CancellationToken cancellationToken = default)
        {
            ArgumentNullException.ThrowIfNull(dto);

            var validation = _validator.ValidateCreateUser(dto);
            if (!validation.IsValid)
                return ServiceResult<UserDto>.ValidationFail(validation);

            if (!_currentUser.TryGetUserId(out int currentUserId))
                return ServiceResult<UserDto>.Unauthorized("UserNotAuthenticated");

            if (!_currentUser.HasAdminOrEmployeeRole())
                return ServiceResult<UserDto>.Forbidden("NotAllowed");

            if (!await _unitOfWork.People.ExistsAsync(p => p.PersonId == dto.PersonId, cancellationToken))
                return ServiceResult<UserDto>.ValidationError("PersonNotFound");

            if (await _unitOfWork.Users.ExistsAsync(u => u.PersonId == dto.PersonId, cancellationToken))
                return ServiceResult<UserDto>.ValidationError("PersonAlreadyUser");

            if (await _unitOfWork.Users.ExistsAsync(u => u.UserName == dto.UserName, cancellationToken))
                return ServiceResult<UserDto>.ValidationError("UserNameAlreadyExists");

            var entity = new User
            {
                PersonId = dto.PersonId,
                UserName = dto.UserName,
                PasswordHash = _passwordHasher.HashPassword(dto.Password),
                RoleId = dto.RoleId,
                IsActive = dto.IsActive,
                IsDeleted = false,
                CreatedDate = DateTime.UtcNow,
                CreatedByUserId = currentUserId
            };

            await _unitOfWork.Users.AddAsync(entity, cancellationToken);
            await _unitOfWork.SaveChangesAsync(cancellationToken);

            _logger.LogInformation("User created successfully. UserId: {UserId}, CreatedBy: {CreatedBy}", entity.UserId, currentUserId);

            var createdUserDto = await _unitOfWork.Users.GetProjectedAsync(u => u.UserId == entity.UserId, UserProjection, cancellationToken);
            return ServiceResult<UserDto>.Created(createdUserDto!);
        }
        public async Task<ServiceResult<bool>> UpdateUserRoleAsync(int targetUserId, int newRoleId, CancellationToken cancellationToken = default)
        {
            if (!_currentUser.TryGetUserId(out int currentUserId))
                return ServiceResult<bool>.Unauthorized("UserNotAuthenticated");

            if (targetUserId <= 0)
                return ServiceResult<bool>.ValidationError("InvalidUserId");

            if (!Enum.IsDefined(typeof(enRole), newRoleId))
                return ServiceResult<bool>.ValidationError("RoleInvalid");

            if (!_currentUser.IsInRole(enRole.Admin))
                return ServiceResult<bool>.Forbidden("NotAllowed");

            var entity = await _unitOfWork.Users.GetByIdAsync(targetUserId, cancellationToken);
            if (entity is null)
                return ServiceResult<bool>.NotFound("UserNotFound");

            entity.RoleId = newRoleId;
            entity.EditedDate = DateTime.UtcNow;
            entity.EditedByUserId = currentUserId;

            _unitOfWork.Users.Update(entity);
            await _unitOfWork.SaveChangesAsync(cancellationToken);

            _logger.LogInformation("User role updated successfully. UserId: {UserId}, NewRoleId: {NewRoleId}, UpdatedBy: {UpdatedByUserId}", entity.UserId, newRoleId, currentUserId);

            return ServiceResult<bool>.Ok(true);
        }
        public async Task<ServiceResult<bool>> ToggleUserActiveStatusAsync(int targetUserId, CancellationToken cancellationToken = default)
        {
            if (!_currentUser.TryGetUserId(out int currentUserId))
                return ServiceResult<bool>.Unauthorized("UserNotAuthenticated");

            if (targetUserId <= 0)
                return ServiceResult<bool>.ValidationError("InvalidUserId");

            if (!_currentUser.IsInRole(enRole.Admin))
                return ServiceResult<bool>.Forbidden("NotAllowed");

            var entity = await _unitOfWork.Users.GetByIdAsync(targetUserId, cancellationToken);
            if (entity is null)
                return ServiceResult<bool>.NotFound("UserNotFound");

            entity.IsActive = !entity.IsActive;
            entity.EditedDate = DateTime.UtcNow;
            entity.EditedByUserId = currentUserId;

            _unitOfWork.Users.Update(entity);
            await _unitOfWork.SaveChangesAsync(cancellationToken);

            _logger.LogInformation("User active status toggled successfully. UserId: {UserId}, NewIsActive: {NewIsActive}, UpdatedBy: {UpdatedByUserId}", entity.UserId, entity.IsActive, currentUserId);

            return ServiceResult<bool>.Ok(true);
        }
        public async Task<ServiceResult<bool>> ChangePasswordAsync(ChangePasswordDto dto, CancellationToken cancellationToken = default)
        {
            ArgumentNullException.ThrowIfNull(dto);

            if (!_currentUser.TryGetUserId(out int currentUserId))
                return ServiceResult<bool>.Unauthorized("UserNotAuthenticated");

            var validation = _validator.ValidateChangePassword(dto);
            if (!validation.IsValid)
                return ServiceResult<bool>.ValidationFail(validation);

            var entity = await _unitOfWork.Users.GetByIdAsync(currentUserId, cancellationToken);
            if (entity is null)
                return ServiceResult<bool>.NotFound("UserNotFound");

            if (_passwordHasher.VerifyHashedPassword(dto.CurrentPassword, entity.PasswordHash) == PasswordVerificationStatus.Failed)
                return ServiceResult<bool>.ValidationError("CurrentPasswordIncorrect");

            entity.PasswordHash = _passwordHasher.HashPassword(dto.NewPassword);
            entity.EditedDate = DateTime.UtcNow;
            entity.EditedByUserId = currentUserId;

            _unitOfWork.Users.Update(entity);
            await _unitOfWork.SaveChangesAsync(cancellationToken);

            _logger.LogInformation("User password changed successfully. UserId: {UserId}", entity.UserId);

            return ServiceResult<bool>.Ok(true);
        }
        public async Task<ServiceResult<bool>> ForgetPasswordAsync(string identifier, enRecoveryType recoveryType, CancellationToken cancellationToken = default)
        {
            if (string.IsNullOrWhiteSpace(identifier))
                return ServiceResult<bool>.ValidationError("IdentifierRequired");

            if (!Enum.IsDefined(typeof(enRecoveryType), recoveryType))
                return ServiceResult<bool>.ValidationError("RecoveryTypeInvalid");

            // 👈 رحلة واحدة لقاعدة البيانات تجلب كل ما نحتاجه (UserId + Person Data)
            var user = await GetUserByRecoveryTypeAsync(identifier, recoveryType, cancellationToken);
            if (user is null)
            {
                _logger.LogWarning("Password recovery attempted for non-existent identifier: {Identifier} with type {RecoveryType}", identifier, recoveryType);
                return ServiceResult<bool>.Ok(true); // Anti-Enumeration
            }

            var (otpHash, rawOtp) = Util.GenerateOtpHashBytes();
            var changeRequest = new AccountChangeRequest
            {
                UserId = user.UserId,
                ChangeType = enAccountChangeType.PasswordReset,
                NewValue = identifier,
                VerificationCodeHash = otpHash,
                ExpiresAt = DateTime.UtcNow.AddMinutes(2),
                AttemptCount = 0,
                CreatedDate = DateTime.UtcNow
            };

            await _unitOfWork.AccountChangeRequests.AddAsync(changeRequest, cancellationToken);
            await _unitOfWork.SaveChangesAsync(cancellationToken);

            // 👈 إرسال الـ OTP ببيانات جاهزة ومضمونة بدون استعلامات إضافية
            if (recoveryType == enRecoveryType.MobilePhone)
            {
                bool isSent = await _smsService.SendSmsAsync(identifier, $"Your OTP is: {rawOtp}", cancellationToken);
                if (!isSent)
                    _logger.LogWarning("Failed to send password recovery SMS to {MobilePhone}. UserId: {UserId}", identifier, user.UserId);
            }
            else
            {
                string? email = user.Person?.Email;
                if (!string.IsNullOrWhiteSpace(email))
                {
                    bool isSent = await _emailService.SendEmailAsync(email, "Password Recovery", $"Your OTP is: {rawOtp}", cancellationToken);
                    if (!isSent)
                        _logger.LogWarning("Failed to send password recovery email to {Email}. UserId: {UserId}", email, user.UserId);
                }
            }

            return ServiceResult<bool>.Ok(true);
        }
        public async Task<ServiceResult<bool>> ResetPasswordAsync(ResetPasswordDto dto, CancellationToken cancellationToken = default)
        {
            ArgumentNullException.ThrowIfNull(dto);

            var validation = _validator.ValidateResetPassword(dto);
            if (!validation.IsValid)
                return ServiceResult<bool>.ValidationFail(validation);

            var user = await GetUserByRecoveryTypeAsync(dto.Identifier, dto.RecoveryType, cancellationToken);
            if (user is null)
                return ServiceResult<bool>.NotFound("UserNotFound");

            var request = await _unitOfWork.AccountChangeRequests.GetLatestActiveAsync(user.UserId, enAccountChangeType.PasswordReset, cancellationToken);
            if (request is null || request.ExpiresAt <= DateTime.UtcNow)
                return ServiceResult<bool>.ValidationError("InvalidOrExpiredToken");

            if (request.AttemptCount >= MaxOtpAttempts)
            {
                _logger.LogWarning("Maximum OTP attempts exceeded for UserId: {UserId}.", user.UserId);
                return ServiceResult<bool>.ValidationError("TooManyFailedAttempts");
            }

            if (!Util.VerifyOtpHash(dto.VerificationCode, request.VerificationCodeHash))
            {
                request.AttemptCount++;
                _unitOfWork.AccountChangeRequests.Update(request);
                await _unitOfWork.SaveChangesAsync(cancellationToken);

                _logger.LogWarning("Invalid OTP attempt for UserId: {UserId}. AttemptCount: {AttemptCount}", user.UserId, request.AttemptCount);
                return ServiceResult<bool>.ValidationError("InvalidVerificationCode");
            }

            // 👈 المستخدم موجود ومحمل بالكامل في الذاكرة، نقوم بتعديله مباشرة وحفظه
            user.PasswordHash = _passwordHasher.HashPassword(dto.NewPassword);
            user.EditedDate = DateTime.UtcNow;
            user.EditedByUserId = user.UserId;

            request.VerifiedAt = DateTime.UtcNow;

            _unitOfWork.Users.Update(user);
            _unitOfWork.AccountChangeRequests.Update(request);
            await _unitOfWork.SaveChangesAsync(cancellationToken);

            _logger.LogInformation("User password reset successfully. UserId: {UserId}", user.UserId);
            return ServiceResult<bool>.Ok(true);
        }
        // ===================
        // Helpers
        // ===================
        private async Task<User?> GetUserByRecoveryTypeAsync(string identifier, enRecoveryType recoveryType, CancellationToken cancellationToken)
        {
            return recoveryType switch
            {
                enRecoveryType.Email => await _unitOfWork.Users.GetAsync(u => u.Person.Email == identifier, cancellationToken),
                enRecoveryType.UserName => await _unitOfWork.Users.GetAsync(u => u.UserName == identifier, cancellationToken),
                enRecoveryType.MobilePhone => await _unitOfWork.Users.GetAsync(u => u.Person.MobilePhone == identifier, cancellationToken),
                _ => null
            };
        }
        private static readonly Expression<Func<User, UserDto>> UserProjection = u => new UserDto
        {
            UserId = u.UserId,
            FullName = (u.Person.FirstName ?? "") + " " + (u.Person.SecondName ?? "") + " " + (u.Person.ThirdName != null ? u.Person.ThirdName + " " : "") + (u.Person.LastName ?? ""),
            UserName = u.UserName
        };

        private static readonly Expression<Func<User, UserDetailsDto>> UserDetailsProjection = u => new UserDetailsDto
        {
            UserId = u.UserId,
            FullName = (u.Person.FirstName ?? "") + " " + (u.Person.SecondName ?? "") + " " + (u.Person.ThirdName != null ? u.Person.ThirdName + " " : "") + (u.Person.LastName ?? ""),
            UserName = u.UserName,
            Email = u.Person.Email,
            MobilePhone = u.Person.MobilePhone,
            RoleName = u.Role.RoleName,
            IsActive = u.IsActive,
            CreatedDate = u.CreatedDate,
            CreatedByUserId = u.CreatedByUserId,
            EditedDate = u.EditedDate,
            EditedByUserId = u.EditedByUserId
        };
    }
}