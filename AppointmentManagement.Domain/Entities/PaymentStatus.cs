
namespace AppointmentManagement.Domain.Entities
{

    public class PaymentStatus
    {
        public int StatusId { get; set; }
        public string StatusName { get; set; } = null!;


        // Navigation Properties
        public ICollection<Payment> Payments { get; set; } = new List<Payment>();
    }
}
