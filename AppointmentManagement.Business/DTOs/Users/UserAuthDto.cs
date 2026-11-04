
namespace AppointmentManagement.Business.DTOs.Users
{
    public class UserAuthDto
    {
        public int UserId { get; init; }
        public string UserName { get; init; } = string.Empty;
        public string PasswordHash { get; init; } = string.Empty;
        public int RoleId { get; init; }
        public string RoleName { get; init; } = string.Empty;
        public bool IsActive { get; init; }
        public bool IsDeleted { get; init; }
    }
}
