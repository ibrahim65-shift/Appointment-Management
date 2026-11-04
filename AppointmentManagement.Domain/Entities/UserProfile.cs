

namespace AppointmentManagement.Domain.Entities
{

    public class UserProfile
    {
        public int UserId { get; set; }
        public string? ProfileImageUrl { get; set; }
        public string? Bio { get; set; }
        public DateOnly? DateOfBirth { get; set; }
        public byte? Gender { get; set; }
        public string? PreferredLanguage { get; set; }
        public string? TimeZone { get; set; }
        public DateTime CreatedDate { get; set; }
        public DateTime? EditedDate { get; set; }


        // Navigation Properties
        public User User { get; set; } = null!;
    }
}
