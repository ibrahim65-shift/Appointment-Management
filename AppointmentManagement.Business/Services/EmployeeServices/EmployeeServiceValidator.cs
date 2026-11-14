using AppointmentManagement.Business.Common.Validation;
using AppointmentManagement.Business.DTOs.EmployeeServices;

namespace AppointmentManagement.Business.Services.EmployeeServices
{
    public class EmployeeServiceValidator
    {
        public ValidationResult ValidateAssignment(AssignServiceToEmployeeDto dto)
        {
            var result = new ValidationResult();

            if (dto.EmployeeID <= 0)
                result.Add(nameof(dto.EmployeeID), "InvalidEmployeeId");

            if (dto.ServiceID <= 0)
                result.Add(nameof(dto.ServiceID), "InvalidServiceId");

            return result;
        }
    }
}