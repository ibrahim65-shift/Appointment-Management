
using AppointmentManagement.Domain.Enums;

namespace AppointmentManagement.Business.DTOs.Users
{
    public class ResetPasswordDto
    {
        public string Identifier { get; init; } = string.Empty;
        public enRecoveryType RecoveryType { get; init; } 
        public string VerificationCode { get; init; } = string.Empty;
        public string NewPassword { get; init; } = string.Empty;
        public string ConfirmPassword { get; init; } = string.Empty;
    }
}
