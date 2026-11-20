using AppointmentManagement.Domain.Entities;
using AppointmentManagement.Domain.Enums;

namespace AppointmentManagement.Business.Interfaces.Repositories
{
    public interface IAccountChangeRequestRepository : IGenericRepository<AccountChangeRequest>
    {
        Task<AccountChangeRequest?> GetLatestActiveAsync(int userId, enAccountChangeType type, CancellationToken cancellationToken = default);
    }
}
