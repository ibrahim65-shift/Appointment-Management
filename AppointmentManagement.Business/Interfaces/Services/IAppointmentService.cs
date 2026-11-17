using AppointmentManagement.Business.Common.Pagination;
using AppointmentManagement.Business.Common.Results;
using AppointmentManagement.Business.DTOs.Appointments;

namespace AppointmentManagement.Business.Interfaces.Services
{
    public interface IAppointmentService
    {
        // ================================
        // Read Operations
        // ================================
        Task<ServiceResult<AppointmentDto>> GetByIdAsync(int id, CancellationToken cancellationToken = default);
        Task<ServiceResult<AppointmentDetailsDto>> GetDetailsByIdAsync(int id, CancellationToken cancellationToken = default);
        Task<ServiceResult<PagedResult<AppointmentDto>>> GetPageAsync(int pageNumber = 1, int pageSize = 20, CancellationToken cancellationToken = default);
        Task<ServiceResult<PagedResult<AppointmentDetailsDto>>> GetPageDetailsAsync(int pageNumber = 1, int pageSize = 20, CancellationToken cancellationToken = default);
        // ================================
        // Write Operations
        // ================================
        Task<ServiceResult<AppointmentDto>> CreateAsync(CreateAppointmentDto dto, CancellationToken cancellationToken = default);
        Task<ServiceResult<bool>> UpdateAsync(int appointmentId, UpdateAppointmentDto dto, CancellationToken cancellationToken = default);
        Task<ServiceResult<bool>> UpdateStatusAsync(int appointmentId, UpdateAppointmentStatusDto dto, CancellationToken cancellationToken = default);
        Task<ServiceResult<bool>> DeleteAsync(int appointmentId, CancellationToken cancellationToken = default);
    }
}