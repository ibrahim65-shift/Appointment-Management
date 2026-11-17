using AppointmentManagement.Business.Common.Pagination;
using AppointmentManagement.Business.Common.Results;
using AppointmentManagement.Business.DTOs.Reviews;

namespace AppointmentManagement.Business.Interfaces.Services
{
    public interface IReviewService
    {
        // ================================
        // Read Operations
        // ================================
        Task<ServiceResult<ReviewDto>> GetByIdAsync(int id, CancellationToken cancellationToken = default);
        Task<ServiceResult<ReviewDto>> GetByAppointmentIdAsync(int appointmentId, CancellationToken cancellationToken = default);
        Task<ServiceResult<PagedResult<ReviewDto>>> GetPageAsync(int pageNumber = 1, int pageSize = 20, CancellationToken cancellationToken = default);
        // ================================
        // Write Operations
        // ================================
        Task<ServiceResult<ReviewDto>> CreateAsync(CreateReviewDto dto, CancellationToken cancellationToken = default);
        Task<ServiceResult<bool>> UpdateAsync(int reviewId, UpdateReviewDto dto, CancellationToken cancellationToken = default);
        Task<ServiceResult<bool>> DeleteAsync(int reviewId, CancellationToken cancellationToken = default);
    }
}