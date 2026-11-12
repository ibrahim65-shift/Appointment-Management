
namespace AppointmentManagement.Business.DTOs.TimeSlots
{
    public class UpdateTimeSlotDto
    {
        public DateOnly SlotDate { get; init; }
        public TimeOnly StartTime { get; init; }
        public TimeOnly EndTime { get; init; }
        public bool IsAvailable { get; init; }
    }
}
