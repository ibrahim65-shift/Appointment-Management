

namespace AppointmentManagement.Business.DTOs.Employees
{
    public class EmployeeDetailsDto
    {
        public int EmployeeId { get; init; }
        public int PersonId { get; init; }
        public string FullName { get; init; } = string.Empty;
        public string Email { get; init; } = string.Empty;
        public string MobilePhone { get; init; } = string.Empty;
        public decimal Salary { get; init; }
        public DateOnly HireDate { get; init; }
        public bool IsActive { get; init; }
        public DateTime CreatedDate { get; init; }
        public int CreatedByUserId { get; init; }
        public DateTime? EditedDate { get; init; }
        public int? EditedByUserId { get; init; }
    }
}
