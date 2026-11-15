
namespace AppointmentManagement.Business.DTOs.Payments
{
    public class UpdatePaymentDto
    {
        public decimal Amount { get; init; }
        public int PaymentMethodID { get; init; }
    }
}
