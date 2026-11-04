
namespace AppointmentManagement.Domain.Entities
{

    public class TimeSlot
    {
        public int TimeSlotId { get; set; }
        public int EmployeeId { get; set; }
        public DateOnly SlotDate { get; set; }
        public TimeOnly StartTime { get; set; }
        public TimeOnly EndTime { get; set; }
        public bool IsAvailable { get; set; }


        // Navigation Properties
        public Employee Employee { get; set; } = null!;
    }
}
