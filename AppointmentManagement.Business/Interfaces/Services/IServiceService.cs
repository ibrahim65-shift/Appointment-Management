
using AppointmentManagement.Business.Common.Pagination;
using AppointmentManagement.Business.Common.Results;
using AppointmentManagement.Business.DTOs.Services;

namespace AppointmentManagement.Business.Interfaces.Services
{
    public interface IServiceService
    {
        // ================================
        // Read Operations
        // ================================

        Task<ServiceResult<ServiceDto>> GetByIdAsync(int id, CancellationToken cancellationToken = default);
        Task<ServiceResult<ServiceDto>> GetByServiceNameAsync(string serviceName, CancellationToken cancellationToken = default);
        Task<ServiceResult<ServiceDetailsDto>> GetDetailsByIdAsync(int id, CancellationToken cancellationToken = default);
        Task<ServiceResult<ServiceDetailsDto>> GetDetailsByServiceNameAsync(string serviceName, CancellationToken cancellationToken = default);
        Task<ServiceResult<PagedResult<ServiceDto>>> GetPageAsync(int pageNumber = 1, int pageSize = 20, CancellationToken cancellationToken = default);

        // ================================
        // Write Operations
        // ================================

        Task<ServiceResult<ServiceDto>> CreateAsync(CreateServiceDto dto, CancellationToken cancellationToken = default);
        Task<ServiceResult<bool>> UpdateAsync(int serviceId, UpdateServiceDto dto, CancellationToken cancellationToken = default);
        Task<ServiceResult<bool>> ToggleActiveStatusAsync(int serviceId, CancellationToken cancellationToken = default);
        Task<ServiceResult<bool>> DeleteAsync(int serviceId, CancellationToken cancellationToken = default);
    }
}
