
namespace AppointmentManagement.Business.DTOs.People
{
    public class PersonDetailsDto
    {
        public int PersonId { get; init; }
        public string FullName { get; init; } = string.Empty;
        public string Email { get; init; } = string.Empty;
        public string MobilePhone { get; init; } = string.Empty;
        public bool IsDeleted { get; init; }
        public DateTime CreatedDate { get; init; }
        public int? CreatedByUserId { get; init; }
        public DateTime? EditedDate { get; init; }
        public int? EditedByUserId { get; init; }
    }
}
