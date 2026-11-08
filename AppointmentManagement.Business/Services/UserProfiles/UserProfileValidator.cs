using AppointmentManagement.Business.Common.Validation;
using AppointmentManagement.Business.DTOs.UserProfiles;
using AppointmentManagement.Domain.Enums;

namespace AppointmentManagement.Business.Services.UserProfiles
{
    public class UserProfileValidator
    {
        public ValidationResult ValidateUpdate(UpdateUserProfileDto dto)
        {
            var list = new ValidationResult();

            if (!string.IsNullOrWhiteSpace(dto.ProfileImageUrl) && dto.ProfileImageUrl.Length > 500)
                list.Add(nameof(dto.ProfileImageUrl), "ProfileImageUrlMaxLength");

            if (!string.IsNullOrWhiteSpace(dto.Bio) && dto.Bio.Length > 500)
                list.Add(nameof(dto.Bio), "BioMaxLength");

            if (dto.Gender.HasValue && !Enum.IsDefined(typeof(enGender), dto.Gender.Value))
                list.Add(nameof(dto.Gender), "GenderInvalid");

            if (!string.IsNullOrWhiteSpace(dto.PreferredLanguage) && dto.PreferredLanguage.Length > 10)
                list.Add(nameof(dto.PreferredLanguage), "PreferredLanguageMaxLength");

            if (!string.IsNullOrWhiteSpace(dto.TimeZone) && dto.TimeZone.Length > 100)
                list.Add(nameof(dto.TimeZone), "TimeZoneMaxLength");

            if (dto.DateOfBirth.HasValue && dto.DateOfBirth.Value > DateOnly.FromDateTime(DateTime.Today))
                list.Add(nameof(dto.DateOfBirth), "DateOfBirthInvalid");

            return list;
        }
    }
}