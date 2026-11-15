
namespace AppointmentManagement.Business.DTOs.Payments
{
    public class PaymentDto
    {
        public int PaymentID { get; init; }
        public int AppointmentID { get; init; }
        public decimal Amount { get; init; }
        public string? PaymentMethodName { get; init; }
        public string? PaymentStatusName { get; init; }
        public DateTime PaymentDate { get; init; }
    }
}
