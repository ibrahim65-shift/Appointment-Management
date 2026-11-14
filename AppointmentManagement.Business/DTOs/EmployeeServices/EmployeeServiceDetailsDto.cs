
namespace AppointmentManagement.Business.DTOs.EmployeeServices
{
    public class EmployeeServiceDetailsDto
    {
        public int EmployeeID { get; init; }
        public string EmployeeName { get; init; } = string.Empty;
        public int ServiceID { get; init; }
        public string ServiceName { get; init; } = string.Empty;
        public decimal Price { get; init; }
        public int EstimatedDurationMinutes { get; init; }
    }
}
