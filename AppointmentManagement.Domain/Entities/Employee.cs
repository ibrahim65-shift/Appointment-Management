using AppointmentManagement.Domain.Common;

namespace AppointmentManagement.Domain.Entities
{

    public class Employee : AuditableEntity
    {
        public int EmployeeId { get; set; }
        public int PersonId { get; set; }
        public decimal Salary { get; set; }
        public DateOnly HireDate { get; set; }
        public bool IsActive { get; set; }
        public bool IsDeleted { get; set; }

        // Navigation Properties
        public ICollection<Appointment> Appointments { get; set; } = new List<Appointment>();
        public User CreatedByUser { get; set; } = null!;
        public User? EditedByUser { get; set; }
        public Person Person { get; set; } = null!;
        public ICollection<TimeSlot> TimeSlots { get; set; } = new List<TimeSlot>();
        public ICollection<EmployeeService> EmployeeServices { get; set; } = new List<EmployeeService>();
    }
}
