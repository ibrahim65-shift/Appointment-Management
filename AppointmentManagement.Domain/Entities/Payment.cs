
using AppointmentManagement.Domain.Common;

namespace AppointmentManagement.Domain.Entities
{

    public class Payment : AuditableEntity
    {
        public int PaymentId { get; set; }
        public int AppointmentId { get; set; }
        public decimal Amount { get; set; }
        public int PaymentMethodId { get; set; }
        public DateTime PaymentDate { get; set; }
        public int PaymentStatusId { get; set; }

        // Navigation Properties
        public Appointment Appointment { get; set; } = null!;
        public User CreatedByUser { get; set; } = null!;
        public User? EditedByUser { get; set; }
        public PaymentMethod PaymentMethod { get; set; } = null!;
        public PaymentStatus PaymentStatus { get; set; } = null!;
    }
}
