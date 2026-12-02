using AppointmentManagement.Domain.Entities;
using System.Linq.Expressions;


namespace AppointmentManagement.Business.Interfaces.Repositories
{
    public interface IUserRepository : IGenericRepository<User>
    {
        Task<User?> GetAsync(Expression<Func<User, bool>> predicate, CancellationToken cancellationToken = default);
        Task<bool> UpdatePasswordHashAsync(int userId, string newPasswordHash, CancellationToken cancellationToken = default);
    }
}
