using AppointmentManagement.Business.Common.Validation;
using AppointmentManagement.Business.DTOs.Appointments;
using AppointmentManagement.Domain.Enums;

namespace AppointmentManagement.Business.Services.Appointments
{
    public class AppointmentValidator
    {
        public ValidationResult ValidateCreate(CreateAppointmentDto dto)
        {
            var result = new ValidationResult();

            if (dto.EmployeeID <= 0)
                result.Add(nameof(dto.EmployeeID), "InvalidEmployeeId");

            if (dto.ServiceID <= 0)
                result.Add(nameof(dto.ServiceID), "InvalidServiceId");

            if (dto.AppointmentStartDate <= DateTime.UtcNow)
                result.Add(nameof(dto.AppointmentStartDate), "AppointmentStartDateMustBeInTheFuture");

            if (!string.IsNullOrEmpty(dto.Notes) && dto.Notes.Length > 500)
                result.Add(nameof(dto.Notes), "NotesExceedsMaxLength");

            return result;
        }
        public ValidationResult ValidateUpdate(UpdateAppointmentDto dto)
        {
            var result = new ValidationResult();

            if (dto.EmployeeID <= 0)
                result.Add(nameof(dto.EmployeeID), "InvalidEmployeeId");

            if (dto.ServiceID <= 0)
                result.Add(nameof(dto.ServiceID), "InvalidServiceId");

            if (dto.AppointmentStartDate <= DateTime.UtcNow)
                result.Add(nameof(dto.AppointmentStartDate), "AppointmentStartDateMustBeInTheFuture");

            if (!string.IsNullOrEmpty(dto.Notes) && dto.Notes.Length > 500)
                result.Add(nameof(dto.Notes), "NotesExceedsMaxLength");

            return result;
        }
        public ValidationResult ValidateUpdateStatus(UpdateAppointmentStatusDto dto)
        {
            var result = new ValidationResult();

            if (dto.AppointmentStatusID <= 0 || !Enum.IsDefined(typeof(enAppointmentStatus), dto.AppointmentStatusID))
                result.Add(nameof(dto.AppointmentStatusID), "InvalidAppointmentStatusId");

            return result;
        }
    }
}