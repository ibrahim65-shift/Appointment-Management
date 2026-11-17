
namespace AppointmentManagement.Business.DTOs.Appointments
{
    public class AppointmentDetailsDto : AppointmentDto
    {
        public DateTime CreatedDate { get; init; }
        public int CreatedByUserID { get; init; }
        public DateTime? EditedDate { get; init; }
        public int? EditedByUserID { get; init; }
    }
}
