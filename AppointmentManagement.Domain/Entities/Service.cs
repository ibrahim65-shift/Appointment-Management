using AppointmentManagement.Domain.Common;

namespace AppointmentManagement.Domain.Entities
{

    public class Service : AuditableEntity
    {
        public int ServiceId { get; set; }
        public string ServiceName { get; set; } = null!;
        public int EstimatedDurationMinutes { get; set; }
        public decimal Price { get; set; }
        public string? Description { get; set; }
        public bool IsActive { get; set; }
        public bool IsDeleted { get; set; }


        // Navigation Properties
        public ICollection<Appointment> Appointments { get; set; } = new List<Appointment>();
        public User CreatedByUser { get; set; } = null!;
        public User? EditedByUser { get; set; }
        public ICollection<EmployeeService> EmployeeServices { get; set; } = new List<EmployeeService>();
    }
}
