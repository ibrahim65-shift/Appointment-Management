using AppointmentManagement.Business.Interfaces.Repositories;
using AppointmentManagement.DataAccess.Data;
using AppointmentManagement.DataAccess.Repositories.Generic;
using AppointmentManagement.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace AppointmentManagement.DataAccess.Repositories
{
    public class RefreshTokenRepository : GenericRepository<RefreshToken>, IRefreshTokenRepository
    {
        private readonly DbSet<RefreshToken> _refreshTokens;

        public RefreshTokenRepository(AppointmentManagementDbContext context) : base(context)
        {
            _refreshTokens = context.Set<RefreshToken>();
        }

        public async Task<bool> RevokeAsync(int refreshTokenId, DateTime revokedAt, CancellationToken cancellationToken = default)
        {
            if (refreshTokenId <= 0)
                throw new ArgumentOutOfRangeException(nameof(refreshTokenId));

            int rowsAffected = await _refreshTokens
                .Where(rt => rt.RefreshTokenId == refreshTokenId && rt.RevokedAt == null)
                .ExecuteUpdateAsync(setters => setters.SetProperty(rt => rt.RevokedAt, revokedAt), cancellationToken);

            return rowsAffected > 0;
        }
    }
}
