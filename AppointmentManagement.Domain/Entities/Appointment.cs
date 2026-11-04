
using AppointmentManagement.Domain.Common;
using System.ComponentModel.DataAnnotations;

namespace AppointmentManagement.Domain.Entities
{

    public class Appointment : AuditableEntity
    {
        public int AppointmentId { get; set; }
        public int CustomerUserId { get; set; }
        public int EmployeeId { get; set; }
        public int ServiceId { get; set; }
        public DateTime AppointmentStartDate { get; set; }
        public DateTime AppointmentEndDate { get; set; }
        public int AppointmentStatusId { get; set; }
        public string? Notes { get; set; }
        public bool IsDeleted { get; set; }

        // Navigation Properties

        public AppointmentStatus AppointmentStatus { get; set; } = null!;
        public User CreatedByUser { get; set; } = null!;
        public User CustomerUser { get; set; } = null!;
        public User? EditedByUser { get; set; }
        public Employee Employee { get; set; } = null!;
        public Payment? Payment { get; set; }
        public Review? Review { get; set; }
        public Service Service { get; set; } = null!;

        [Timestamp]
        public byte[] RowVersion { get; set; } = Array.Empty<byte>();
    }
}
