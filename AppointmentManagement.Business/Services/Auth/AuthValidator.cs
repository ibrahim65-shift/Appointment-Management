using AppointmentManagement.Business.Common.Localization.Auth;
using AppointmentManagement.Business.Common.Validation;
using AppointmentManagement.Business.DTOs.Auth;
using Microsoft.Extensions.Localization;

namespace AppointmentManagement.Business.Services.Auth
{
  
    public class AuthValidator
    {

        public ValidationResult ValidateLogin(LoginRequestDto dto)
        {
            ArgumentNullException.ThrowIfNull(dto);

            var result = new ValidationResult();

            if (string.IsNullOrWhiteSpace(dto.UserName))
                result.Add(nameof(dto.UserName), "UserNameRequired");

            if (string.IsNullOrWhiteSpace(dto.Password))
                result.Add(nameof(dto.Password), "PasswordRequired");

            return result;
        }
    }
}