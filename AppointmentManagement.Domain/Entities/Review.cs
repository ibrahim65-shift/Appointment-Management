
using AppointmentManagement.Domain.Common;

namespace AppointmentManagement.Domain.Entities
{

    public class Review : AuditableEntity
    {
        public int ReviewId { get; set; }
        public int AppointmentId { get; set; }
        public byte Rating { get; set; }
        public string? Comment { get; set; }


        // Navigation Properties
        public Appointment Appointment { get; set; } = null!;
        public User CreatedByUser { get; set; } = null!;
        public User? EditedByUser { get; set; }
    }
}
