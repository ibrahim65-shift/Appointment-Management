using AppointmentManagement.Business.Common.Pagination;
using AppointmentManagement.Business.Common.Results;
using AppointmentManagement.Business.DTOs.Payments;

namespace AppointmentManagement.Business.Interfaces.Services
{
    public interface IPaymentService
    {
        // ================================
        // Read Operations
        // ================================
        Task<ServiceResult<PaymentDto>> GetByIdAsync(int id, CancellationToken cancellationToken = default);
        Task<ServiceResult<PaymentDto>> GetByAppointmentIdAsync(int appointmentId, CancellationToken cancellationToken = default);
        Task<ServiceResult<PaymentDetailsDto>> GetDetailsByIdAsync(int id, CancellationToken cancellationToken = default);
        Task<ServiceResult<PaymentDetailsDto>> GetDetailsByAppointmentIdAsync(int appointmentId, CancellationToken cancellationToken = default);
        Task<ServiceResult<PagedResult<PaymentDetailsDto>>> GetPageAsync(int pageNumber = 1, int pageSize = 20, CancellationToken cancellationToken = default);
        // ================================
        // Write Operations
        // ================================
        Task<ServiceResult<PaymentDto>> CreateAsync(CreatePaymentDto dto, CancellationToken cancellationToken = default);
        Task<ServiceResult<bool>> UpdateAsync(int paymentId, UpdatePaymentDto dto, CancellationToken cancellationToken = default);
        Task<ServiceResult<bool>> UpdateStatusAsync(int paymentId, UpdatePaymentStatusDto dto, CancellationToken cancellationToken = default);
    }
}