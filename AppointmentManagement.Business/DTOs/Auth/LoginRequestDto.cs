
namespace AppointmentManagement.Business.DTOs.Auth
{
    public class LoginRequestDto
    {
        public string UserName { get; init; } = string.Empty;
        public string Password { get; init; } = string.Empty;
    }
}
