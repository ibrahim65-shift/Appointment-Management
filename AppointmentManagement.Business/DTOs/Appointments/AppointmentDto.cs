
namespace AppointmentManagement.Business.DTOs.Appointments
{
    public class AppointmentDto
    {
        public int AppointmentID { get; init; }
        public int CustomerUserID { get; init; }
        public string CustomerName { get; init; } = string.Empty;
        public int EmployeeID { get; init; }
        public string EmployeeName { get; init; } = string.Empty;
        public int ServiceID { get; init; }
        public string ServiceName { get; init; } = string.Empty;
        public DateTime AppointmentStartDate { get; init; }
        public DateTime AppointmentEndDate { get; init; }
        public int AppointmentStatusID { get; init; }
        public string AppointmentStatusName { get; init; } = string.Empty;
        public string? Notes { get; init; }
    }
}
