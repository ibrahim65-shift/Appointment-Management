
namespace AppointmentManagement.Business.DTOs.Users
{
    public class UserDto
    {
        public int UserId { get; init; }
        public string FullName { get; init; } = string.Empty;
        public string UserName { get; init; } = string.Empty;
    }
}
