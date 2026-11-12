

namespace AppointmentManagement.Business.DTOs.TimeSlots
{
    public class CreateTimeSlotDto
    {
        public int EmployeeID { get; init; }
        public DateOnly SlotDate { get; init; }
        public TimeOnly StartTime { get; init; }
        public TimeOnly EndTime { get; init; }
        public bool IsAvailable { get; init; } = true;
    }
}
