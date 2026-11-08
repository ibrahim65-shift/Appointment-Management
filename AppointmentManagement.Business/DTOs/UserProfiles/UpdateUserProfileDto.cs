
using AppointmentManagement.Domain.Enums;

namespace AppointmentManagement.Business.DTOs.UserProfiles
{
    public class UpdateUserProfileDto
    {
        public string? ProfileImageUrl { get; init; }
        public string? Bio { get; init; }
        public DateOnly? DateOfBirth { get; init; }
        public enGender? Gender { get; init; }
        public string? PreferredLanguage { get; init; }
        public string? TimeZone { get; init; }
    }
}
