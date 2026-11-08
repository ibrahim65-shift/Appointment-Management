
using AppointmentManagement.Domain.Enums;

namespace AppointmentManagement.Business.DTOs.UserProfiles
{
    public class UserProfileDto
    {
        public string UserName { get; init; } = string.Empty;
        public string FullName { get; init; } = string.Empty;
        public string Email { get; init; } = string.Empty;
        public string MobilePhone { get; init; } = string.Empty;
        public string? ProfileImageUrl { get; init; }
        public string? Bio { get; init; }
        public DateOnly? DateOfBirth { get; init; }
        public enGender? Gender { get; init; }
        public string? PreferredLanguage { get; init; }
        public string? TimeZone { get; init; }
        public DateTime? CreatedDate { get; init; }
        public DateTime? EditedDate { get; init; } 
    }
}
