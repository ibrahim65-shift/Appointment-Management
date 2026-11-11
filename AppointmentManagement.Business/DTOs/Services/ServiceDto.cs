
namespace AppointmentManagement.Business.DTOs.Services
{
    public class ServiceDto
    {
        public int ServiceId { get; init; }
        public string ServiceName { get; init; } = string.Empty;
        public int EstimatedDurationMinutes { get; init; }
        public decimal Price { get; init; }
        public string? Description { get; init; }
        public bool IsActive { get; init; }
    }
}
