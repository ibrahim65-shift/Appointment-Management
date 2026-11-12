
namespace AppointmentManagement.Business.DTOs.TimeSlots
{
    public class TimeSlotDto
    {
        public int TimeSlotID { get; init; }
        public int EmployeeID { get; init; }
        public string? EmployeeName { get; init; } 
        public DateOnly SlotDate { get; init; }
        public TimeOnly StartTime { get; init; }
        public TimeOnly EndTime { get; init; }
        public bool IsAvailable { get; init; }
    }
}
