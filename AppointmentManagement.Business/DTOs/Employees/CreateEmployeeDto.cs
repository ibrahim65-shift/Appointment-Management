

namespace AppointmentManagement.Business.DTOs.Employees
{
    public class CreateEmployeeDto
    {
        public int PersonId { get; init; }
        public decimal Salary { get; init; }
        public DateOnly HireDate { get; init; }
        public bool IsActive { get; init; } = true;
    }
}
