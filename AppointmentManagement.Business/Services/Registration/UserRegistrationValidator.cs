using AppointmentManagement.Business.Common.Helpers;
using AppointmentManagement.Business.Common.Validation;
using AppointmentManagement.Business.DTOs.Registration;
using AppointmentManagement.Domain.Enums;

namespace AppointmentManagement.Business.Services.Registration
{
    public class UserRegistrationValidator
    {
        public ValidationResult ValidateUserRegistration(RegisterUserDto dto)
        {
            var list = new ValidationResult();

            // ========================
            // Person Validation
            // ========================

            if (string.IsNullOrWhiteSpace(dto.FirstName))
                list.Add(nameof(dto.FirstName), "FirstNameRequired");
            else if (dto.FirstName.Length > 100)
                list.Add(nameof(dto.FirstName), "FirstNameMaxLength");

            if (string.IsNullOrWhiteSpace(dto.SecondName))
                list.Add(nameof(dto.SecondName), "SecondNameRequired");
            else if (dto.SecondName.Length > 100)
                list.Add(nameof(dto.SecondName), "SecondNameMaxLength");

            if (!string.IsNullOrWhiteSpace(dto.ThirdName) && dto.ThirdName.Length > 100)
                list.Add(nameof(dto.ThirdName), "ThirdNameMaxLength");

            if (string.IsNullOrWhiteSpace(dto.LastName))
                list.Add(nameof(dto.LastName), "LastNameRequired");
            else if (dto.LastName.Length > 100)
                list.Add(nameof(dto.LastName), "LastNameMaxLength");

            if (string.IsNullOrWhiteSpace(dto.Email))
                list.Add(nameof(dto.Email), "EmailRequired");
            else if (dto.Email.Length > 150)
                list.Add(nameof(dto.Email), "EmailMaxLength");
            else
            {
                if (!Util.IsValidEmail(dto.Email))
                    list.Add(nameof(dto.Email), "EmailNotValid");
            }

            if (string.IsNullOrWhiteSpace(dto.MobilePhone))
                list.Add(nameof(dto.MobilePhone), "MobilePhoneRequired");
            else if (dto.MobilePhone.Length > 50)
                list.Add(nameof(dto.MobilePhone), "MobilePhoneMaxLength");
            else
            {
                if (!Util.IsValidMobilePhone(dto.MobilePhone))
                    list.Add(nameof(dto.MobilePhone), "MobilePhoneNotValid");
            }

            // ========================
            // User Validation
            // ========================

            if (string.IsNullOrWhiteSpace(dto.UserName))
                list.Add(nameof(dto.UserName), "UserNameRequired");
            else if (dto.UserName.Length < 3 || dto.UserName.Length > 50)
                list.Add(nameof(dto.UserName), "UserNameLength");

            if (string.IsNullOrWhiteSpace(dto.Password))
                list.Add(nameof(dto.Password), "PasswordRequired");
            else if (dto.Password.Length < 8 || dto.Password.Length > 100)
                list.Add(nameof(dto.Password), "PasswordLength");
            else if (!Util.IsValidPassword(dto.Password))
                list.Add(nameof(dto.Password), "PasswordInvalid");

            if (!Enum.IsDefined(typeof(enRole), dto.RoleId))
                list.Add(nameof(dto.RoleId), "RoleInvalid");

            // ========================
            // User Profile Validation
            // ========================

            if (!string.IsNullOrWhiteSpace(dto.PreferredLanguage) && dto.PreferredLanguage.Length > 10)
                list.Add(nameof(dto.PreferredLanguage), "PreferredLanguageMaxLength");

            if (!string.IsNullOrWhiteSpace(dto.TimeZone) && dto.TimeZone.Length > 100)
                list.Add(nameof(dto.TimeZone), "TimeZoneMaxLength");

            return list;
        }
    }
}
