
namespace AppointmentManagement.Business.DTOs.Services
{
    public class ServiceDetailsDto
    {
        public int ServiceId { get; init; }
        public string ServiceName { get; init; } = string.Empty;
        public int EstimatedDurationMinutes { get; init; }
        public decimal Price { get; init; }
        public string? Description { get; init; }
        public bool IsActive { get; init; }
        public bool IsDeleted { get; init; }
        public DateTime CreatedDate { get; init; }
        public int CreatedByUserId { get; init; }
        public DateTime? EditedDate { get; init; }
        public int? EditedByUserId { get; init; }
    }
}
