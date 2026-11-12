using AppointmentManagement.Business.Common.Validation;
using AppointmentManagement.Business.DTOs.TimeSlots;

namespace AppointmentManagement.Business.Services.TimeSlots
{
    public class TimeSlotValidator
    {
        public ValidationResult ValidateCreate(CreateTimeSlotDto dto)
        {
            var result = new ValidationResult();

            if (dto.EmployeeID <= 0)
                result.Add(nameof(dto.EmployeeID), "InvalidEmployeeId");

            if (dto.SlotDate < DateOnly.FromDateTime(DateTime.UtcNow.Date))
                result.Add(nameof(dto.SlotDate), "SlotDateCannotBeInPast");

            if (dto.StartTime >= dto.EndTime)
                result.Add(nameof(dto.StartTime), "StartTimeMustBeBeforeEndTime");

            return result;
        }

        public ValidationResult ValidateUpdate(UpdateTimeSlotDto dto)
        {
            var result = new ValidationResult();

            if (dto.SlotDate < DateOnly.FromDateTime(DateTime.UtcNow.Date))
                result.Add(nameof(dto.SlotDate), "SlotDateCannotBeInPast");

            if (dto.StartTime >= dto.EndTime)
                result.Add(nameof(dto.StartTime), "StartTimeMustBeBeforeEndTime");

            return result;
        }
    }
}