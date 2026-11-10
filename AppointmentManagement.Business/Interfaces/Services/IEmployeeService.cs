using AppointmentManagement.Business.Common.Pagination;
using AppointmentManagement.Business.Common.Results;
using AppointmentManagement.Business.DTOs.Employees;
using AppointmentManagement.Business.DTOs.People;

namespace AppointmentManagement.Business.Interfaces.Services
{
    public interface IEmployeeService
    {
        // ================================
        // Read Operations
        // ================================
        Task<ServiceResult<EmployeeDto>> GetByIdAsync(int Id, CancellationToken cancellationToken = default);
        Task<ServiceResult<EmployeeDetailsDto>> GetDetailsByIdAsync(int Id, CancellationToken cancellationToken = default);
        Task<ServiceResult<PagedResult<EmployeeDetailsDto>>> GetPageAsync(int pageNumber = 1, int pageSize = 20, CancellationToken cancellationToken = default);
        // ================================
        // Write Operations
        // ================================
        Task<ServiceResult<EmployeeDto>> CreateAsync(CreateEmployeeDto dto, CancellationToken cancellationToken = default);
        Task<ServiceResult<bool>> UpdateAsync(int employeeId, UpdateEmployeeDto dto, CancellationToken cancellationToken = default);
        Task<ServiceResult<bool>> DeleteAsync(int employeeId, CancellationToken cancellationToken = default);
    }
}