

namespace AppointmentManagement.Business.DTOs.Payments
{
    public class PaymentDetailsDto : PaymentDto
    {
        public DateTime CreatedDate { get; init; }
        public int CreatedByUserID { get; init; }
        public DateTime? EditedDate { get; init; }
        public int? EditedByUserID { get; init; }
    }
}
