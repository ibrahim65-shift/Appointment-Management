
namespace AppointmentManagement.Business.DTOs.Users
{
    public class UserDetailsDto
    {
        public int UserId { get; init; }
        public string FullName { get; init; } = string.Empty;
        public string UserName { get; init; } = string.Empty;
        public string Email { get; init; } = string.Empty;
        public string MobilePhone { get; init; } = string.Empty;
        public string RoleName { get; init; } = string.Empty;
        public bool IsActive { get; init; } 
        public bool IsDeleted { get; init; } 
        public DateTime CreatedDate { get; init; } 
        public int? CreatedByUserId { get; init; } 
        public DateTime? EditedDate { get; init; }
        public int? EditedByUserId { get; init; }
    }
}
