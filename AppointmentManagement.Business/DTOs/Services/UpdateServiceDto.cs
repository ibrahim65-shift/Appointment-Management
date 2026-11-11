

namespace AppointmentManagement.Business.DTOs.Services
{
    public class UpdateServiceDto
    {
        public string ServiceName { get; init; } = string.Empty;
        public int EstimatedDurationMinutes { get; init; }
        public decimal Price { get; init; } 
        public string? Description { get; init; }
    }
}
