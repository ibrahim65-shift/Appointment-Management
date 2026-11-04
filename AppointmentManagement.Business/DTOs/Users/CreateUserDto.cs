
namespace AppointmentManagement.Business.DTOs.Users
{
    public class CreateUserDto
    {
        public int PersonId { get; init; }
        public string UserName { get; init; } = string.Empty;
        public string Password { get; init; } = string.Empty;
        public int RoleId { get; init; } 
        public bool IsActive { get; init; }
    }
}
