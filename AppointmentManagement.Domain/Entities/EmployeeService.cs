
namespace AppointmentManagement.Domain.Entities
{
    public class EmployeeService
    {
        public int EmployeeId { get; set; }
        public int ServiceId { get; set; }

        // Navigation Properties
        public Employee Employee { get; set; } = null!;
        public Service Service { get; set; } = null!;
    }
}
