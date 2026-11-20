
using AppointmentManagement.Business.Interfaces.Repositories;
using AppointmentManagement.DataAccess.Data;
using AppointmentManagement.DataAccess.Repositories.Generic;
using AppointmentManagement.Domain.Entities;
using AppointmentManagement.Domain.Enums;
using Microsoft.EntityFrameworkCore;

namespace AppointmentManagement.DataAccess.Repositories
{
    public class AccountChangeRequestRepository : GenericRepository<AccountChangeRequest>, IAccountChangeRequestRepository
    {
        private readonly DbSet<AccountChangeRequest> _accountChangeRequests;

        public AccountChangeRequestRepository(AppointmentManagementDbContext context)
            : base(context)
        {
            _accountChangeRequests = context.Set<AccountChangeRequest>();
        }

        public async Task<AccountChangeRequest?> GetLatestActiveAsync(int userId, enAccountChangeType type, CancellationToken cancellationToken = default)
        {
            return await _accountChangeRequests.Where(
                x => x.UserId == userId &&
                x.ChangeType == type &&
                x.ExpiresAt > DateTime.UtcNow &&
                x.VerifiedAt == null)
                .OrderByDescending(x => x.AccountChangeRequestId).FirstOrDefaultAsync(cancellationToken);
        }
    }
}
