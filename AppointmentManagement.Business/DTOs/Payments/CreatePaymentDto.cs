
namespace AppointmentManagement.Business.DTOs.Payments
{
    public class CreatePaymentDto
    {
        public int AppointmentID { get; init; }
        public int PaymentMethodID { get; init; }
        public DateTime PaymentDate { get; init; } = DateTime.UtcNow;
    }
}
