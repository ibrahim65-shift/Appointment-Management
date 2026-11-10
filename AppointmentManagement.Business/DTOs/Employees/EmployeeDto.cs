
namespace AppointmentManagement.Business.DTOs.Employees
{
    public class EmployeeDto
    {
        public int EmployeeId { get; init; }
        public string FullName { get; init; } = string.Empty;
        public string Email { get; init; } = string.Empty;
        public string MobilePhone { get; init; } = string.Empty;
        public decimal Salary { get; init; }
        public DateOnly HireDate { get; init; }
    }
}
