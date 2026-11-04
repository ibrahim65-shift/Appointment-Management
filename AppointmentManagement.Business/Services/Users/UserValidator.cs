using AppointmentManagement.Business.Common.Helpers;
using AppointmentManagement.Business.Common.Validation;
using AppointmentManagement.Business.DTOs.Users;
using AppointmentManagement.Domain.Enums;

namespace AppointmentManagement.Business.Services.Users
{
    public class UserValidator
    {
        public ValidationResult ValidateCreateUser(CreateUserDto dto)
        {
            var list = new ValidationResult();

            if (string.IsNullOrWhiteSpace(dto.UserName))
                list.Add(nameof(dto.UserName), "UserNameRequired");
            else if (dto.UserName.Length < 3 || dto.UserName.Length > 50)
                list.Add(nameof(dto.UserName), "UserNameLength");

            ValidatePasswordInternal(dto.Password, nameof(dto.Password), list);

            if (!Enum.IsDefined(typeof(enRole), dto.RoleId))
                list.Add(nameof(dto.RoleId), "RoleInvalid");

            return list;
        }

        public ValidationResult ValidateChangePassword(ChangePasswordDto dto)
        {
            var list = new ValidationResult();

            if (string.IsNullOrWhiteSpace(dto.CurrentPassword))
                list.Add(nameof(dto.CurrentPassword), "CurrentPasswordRequired");

            ValidatePasswordInternal(dto.NewPassword, nameof(dto.NewPassword), list);

            if (string.IsNullOrWhiteSpace(dto.ConfirmPassword))
                list.Add(nameof(dto.ConfirmPassword), "ConfirmPasswordRequired");
            else if (dto.NewPassword != dto.ConfirmPassword)
                list.Add(nameof(dto.ConfirmPassword), "ConfirmPasswordMismatch");

            return list;
        }

        public ValidationResult ValidateResetPassword(ResetPasswordDto dto)
        {
            var list = new ValidationResult();

            if (string.IsNullOrWhiteSpace(dto.Identifier))
                list.Add(nameof(dto.Identifier), "IdentifierRequired");

            if (string.IsNullOrWhiteSpace(dto.VerificationCode))
                list.Add(nameof(dto.VerificationCode), "VerificationCodeRequired");

            ValidatePasswordInternal(dto.NewPassword, nameof(dto.NewPassword), list);

            if (string.IsNullOrWhiteSpace(dto.ConfirmPassword))
                list.Add(nameof(dto.ConfirmPassword), "ConfirmPasswordRequired");
            else if (dto.NewPassword != dto.ConfirmPassword)
                list.Add(nameof(dto.ConfirmPassword), "ConfirmPasswordMismatch");

            return list;
        }

        private static void ValidatePasswordInternal(string password, string propertyName, ValidationResult list)
        {
            if (string.IsNullOrWhiteSpace(password))
                list.Add(propertyName, "PasswordRequired");
            else if (password.Length < 8 || password.Length > 100)
                list.Add(propertyName, "PasswordLength");
            else if (!Util.IsValidPassword(password))
                list.Add(propertyName, "PasswordInvalid");
        }
    }
}