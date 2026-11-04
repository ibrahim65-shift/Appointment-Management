

namespace AppointmentManagement.Domain.Entities
{

    public class AppointmentStatus
    {
        public int StatusId { get; set; }
        public string StatusName { get; set; } = null!;


        // Navigation Properties
        public ICollection<Appointment> Appointments { get; set; } = new List<Appointment>();
    }
}
