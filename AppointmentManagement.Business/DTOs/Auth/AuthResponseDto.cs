
namespace AppointmentManagement.Business.DTOs.Auth
{
    public class AuthResponseDto
    {
        public string AccessToken { get; init; } = string.Empty;
        public DateTime ExpiresAt { get; init; }
        public string RefreshToken { get; init; } = string.Empty;
    }
}
