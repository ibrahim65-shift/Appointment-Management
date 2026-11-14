using AppointmentManagement.Business.Common.Pagination;
using AppointmentManagement.Business.Common.Results;
using AppointmentManagement.Business.DTOs.EmployeeServices;
using AppointmentManagement.Business.DTOs.Services;

namespace AppointmentManagement.Business.Interfaces.Services
{
    public interface IEmployeeServiceAssignmentService
    {
        Task<ServiceResult<IEnumerable<ServiceDto>>> GetServicesByEmployeeIdAsync(int employeeId, CancellationToken cancellationToken = default);
        Task<ServiceResult<IEnumerable<EmployeeServiceDto>>> GetEmployeesByServiceIdAsync(int serviceId, CancellationToken cancellationToken = default);
        Task<ServiceResult<PagedResult<EmployeeServiceDetailsDto>>> GetPageAsync(int pageNumber = 1, int pageSize = 20, CancellationToken cancellationToken = default);
        Task<ServiceResult<bool>> AssignServiceToEmployeeAsync(AssignServiceToEmployeeDto dto, CancellationToken cancellationToken = default);
        Task<ServiceResult<bool>> RemoveServiceFromEmployeeAsync(int employeeId, int serviceId, CancellationToken cancellationToken = default);
    }
}