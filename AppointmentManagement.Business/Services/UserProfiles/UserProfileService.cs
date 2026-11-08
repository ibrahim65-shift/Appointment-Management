using AppointmentManagement.Business.Common.CurrentUser;
using AppointmentManagement.Business.Common.Helpers;
using AppointmentManagement.Business.Common.Results;
using AppointmentManagement.Business.DTOs.UserProfiles;
using AppointmentManagement.Business.Interfaces.Services;
using AppointmentManagement.Business.Interfaces.UnitOfWork;
using AppointmentManagement.Domain.Entities;
using AppointmentManagement.Domain.Enums;
using Microsoft.Extensions.Logging;
using System.Linq.Expressions;

namespace AppointmentManagement.Business.Services.UserProfiles
{
    public class UserProfileService : IUserProfileService
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly ICurrentUserService _currentUser;
        private readonly ILogger<UserProfileService> _logger;
        private readonly UserProfileValidator _validator;

        public UserProfileService(
            IUnitOfWork unitOfWork,
            ICurrentUserService currentUser,
            ILogger<UserProfileService> logger,
            UserProfileValidator validator)
        {
            _unitOfWork = unitOfWork;
            _currentUser = currentUser;
            _logger = logger;
            _validator = validator;
        }

        public async Task<ServiceResult<UserProfileDto>> GetProfileByUserIdAsync(int userId, CancellationToken cancellationToken = default)
        {
            if (userId <= 0)
                return ServiceResult<UserProfileDto>.ValidationError("InvalidUserId");

            if (!_currentUser.TryGetUserId(out int currentUserId))
                return ServiceResult<UserProfileDto>.Unauthorized("UserNotAuthenticated");

            if (!_currentUser.IsInRole(enRole.Admin) && userId != currentUserId)
                return ServiceResult<UserProfileDto>.Forbidden("NotAllowed");

            var profileDto = await _unitOfWork.UserProfiles.GetProjectedAsync(p => p.UserId == userId, ProfileProjection, cancellationToken);

            if (profileDto is null)
                return ServiceResult<UserProfileDto>.NotFound("UserProfileNotFound");

            return ServiceResult<UserProfileDto>.Ok(profileDto);
        }
        public async Task<ServiceResult<UserProfileDto>> UpsertProfileAsync(int userId, UpdateUserProfileDto dto, CancellationToken cancellationToken = default)
        {
            ArgumentNullException.ThrowIfNull(dto);

            if (userId <= 0)
                return ServiceResult<UserProfileDto>.ValidationError("InvalidUserId");

            if (!_currentUser.TryGetUserId(out int currentUserId))
                return ServiceResult<UserProfileDto>.Unauthorized("UserNotAuthenticated");

            if (!_currentUser.IsInRole(enRole.Admin) && userId != currentUserId)
                return ServiceResult<UserProfileDto>.Forbidden("NotAllowed");

            var validation = _validator.ValidateUpdate(dto);
            if (!validation.IsValid)
                return ServiceResult<UserProfileDto>.ValidationFail(validation);

            if (!await _unitOfWork.Users.ExistsAsync(u => u.UserId == userId, cancellationToken))
                return ServiceResult<UserProfileDto>.NotFound("UserNotFound");

            var profileEntity = await _unitOfWork.UserProfiles.GetByIdAsync(userId, cancellationToken);

            if (profileEntity is null)
            {
                profileEntity = new UserProfile
                {
                    UserId = userId,
                    ProfileImageUrl = dto.ProfileImageUrl,
                    Bio = dto.Bio,
                    DateOfBirth = dto.DateOfBirth,
                    Gender = (byte?)dto.Gender,
                    PreferredLanguage = dto.PreferredLanguage,
                    TimeZone = dto.TimeZone,
                    CreatedDate = DateTime.UtcNow
                };

                await _unitOfWork.UserProfiles.AddAsync(profileEntity, cancellationToken);
                _logger.LogInformation("User profile created successfully. UserId: {UserId}", userId);
            }
            else
            {
                profileEntity.ProfileImageUrl = dto.ProfileImageUrl;
                profileEntity.Bio = dto.Bio;
                profileEntity.DateOfBirth = dto.DateOfBirth;
                profileEntity.Gender = (byte?)dto.Gender;
                profileEntity.PreferredLanguage = dto.PreferredLanguage;
                profileEntity.TimeZone = dto.TimeZone;
                profileEntity.EditedDate = DateTime.UtcNow;

                _unitOfWork.UserProfiles.Update(profileEntity);
                _logger.LogInformation("User profile updated successfully. UserId: {UserId}", userId);
            }

            await _unitOfWork.SaveChangesAsync(cancellationToken);

            var resultDto = await _unitOfWork.UserProfiles.GetProjectedAsync(p => p.UserId == userId, ProfileProjection, cancellationToken);
            return ServiceResult<UserProfileDto>.Ok(resultDto!);
        }

        private static readonly Expression<Func<UserProfile, UserProfileDto>> ProfileProjection = p => new UserProfileDto
        {
            UserName = p.User.UserName,
            FullName = (p.User.Person.FirstName ?? "") + " " + (p.User.Person.SecondName ?? "") + " " + (p.User.Person.ThirdName != null ? p.User.Person.ThirdName + " " : "") + (p.User.Person.LastName ?? ""),
            Email = p.User.Person.Email,
            MobilePhone = p.User.Person.MobilePhone,
            ProfileImageUrl = p.ProfileImageUrl,
            Bio = p.Bio,
            DateOfBirth = p.DateOfBirth,
            Gender = p.Gender.HasValue ? (enGender)p.Gender.Value : null,
            PreferredLanguage = p.PreferredLanguage,
            TimeZone = p.TimeZone,
            CreatedDate = p.CreatedDate,
            EditedDate = p.EditedDate    
        };
    }
}