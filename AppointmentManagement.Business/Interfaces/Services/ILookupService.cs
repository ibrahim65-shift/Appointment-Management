
using AppointmentManagement.Business.Common.Results;
using AppointmentManagement.Business.DTOs.Lookups;

namespace AppointmentManagement.Business.Interfaces.Services
{
    public interface ILookupService
    {
        Task<ServiceResult<IEnumerable<PaymentMethodDto>>> GetPaymentMethodsAsync(CancellationToken cancellationToken = default);
        Task<ServiceResult<IEnumerable<PaymentStatusDto>>> GetPaymentStatusesAsync(CancellationToken cancellationToken = default);
        Task<ServiceResult<IEnumerable<RoleDto>>> GetRolesAsync(CancellationToken cancellationToken = default);
        Task<ServiceResult<IEnumerable<AppointmentStatusDto>>> GetAppointmentStatusesAsync(CancellationToken cancellationToken = default);
    }
}
