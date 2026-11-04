
namespace AppointmentManagement.Domain.Entities
{

    public class PaymentMethod
    {
        public int PaymentMethodId { get; set; }
        public string Method { get; set; } = null!;


        // Navigation Properties
        public ICollection<Payment> Payments { get; set; } = new List<Payment>();
    }
}
