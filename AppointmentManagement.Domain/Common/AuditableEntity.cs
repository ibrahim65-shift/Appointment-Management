
namespace AppointmentManagement.Domain.Common
{
    public class AuditableEntity
    {
        public DateTime CreatedDate { get; set; }
        public int CreatedByUserId { get; set; }

        public DateTime? EditedDate { get; set; }
        public int? EditedByUserId { get; set; }
    }
}
