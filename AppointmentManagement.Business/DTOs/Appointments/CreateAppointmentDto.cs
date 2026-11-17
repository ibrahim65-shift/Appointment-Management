

namespace AppointmentManagement.Business.DTOs.Appointments
{
    public class CreateAppointmentDto
    {
        public int? CustomerUserID { get; init; } 
        public int EmployeeID { get; init; }
        public int ServiceID { get; init; }
        public DateTime AppointmentStartDate { get; init; }
        public string? Notes { get; init; }
    }
}
