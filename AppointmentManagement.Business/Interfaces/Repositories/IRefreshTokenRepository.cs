using AppointmentManagement.Domain.Entities;

namespace AppointmentManagement.Business.Interfaces.Repositories
{
    public interface IRefreshTokenRepository : IGenericRepository<RefreshToken>
    {
        Task<bool> RevokeAsync(int refreshTokenId , DateTime revokedAt, CancellationToken cancellationToken = default);
    }
}
