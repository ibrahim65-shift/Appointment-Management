using AppointmentManagement.Business.Common.Validation;
using AppointmentManagement.Business.DTOs.Employees;

namespace AppointmentManagement.Business.Services.Employees
{
    public class EmployeeValidator
    {
        public ValidationResult ValidateCreate(CreateEmployeeDto dto)
        {
            var list = new ValidationResult();

            if (dto.PersonId <= 0)
                list.Add(nameof(dto.PersonId), "InvalidPersonId");

            if (dto.Salary <= 0)
                list.Add(nameof(dto.Salary), "SalaryMustBeGreaterThanZero");

            if (dto.HireDate > DateOnly.FromDateTime(DateTime.UtcNow))
                list.Add(nameof(dto.HireDate), "HireDateInvalid");

            return list;
        }

        public ValidationResult ValidateUpdate(UpdateEmployeeDto dto)
        {
            var list = new ValidationResult();

            if (dto.Salary <= 0)
                list.Add(nameof(dto.Salary), "SalaryMustBeGreaterThanZero");

            return list;
        }
    }
}