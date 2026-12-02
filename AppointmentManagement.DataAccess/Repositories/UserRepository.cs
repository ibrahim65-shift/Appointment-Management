using AppointmentManagement.Business.Interfaces.Repositories;
using AppointmentManagement.DataAccess.Data;
using AppointmentManagement.DataAccess.Repositories.Generic;
using AppointmentManagement.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using System.Linq.Expressions;

namespace AppointmentManagement.DataAccess.Repositories
{
    public class UserRepository : GenericRepository<User>, IUserRepository
    {
        private readonly DbSet<User> _Users;
        public UserRepository(AppointmentManagementDbContext context) : base(context)
        {
            _Users = context.Set<User>();
        }

        public async Task<User?> GetAsync(Expression<Func<User, bool>> predicate, CancellationToken cancellationToken = default)
        {
            return await _Users
                .Include(u => u.Person)
                .Include(u => u.Role)
                .FirstOrDefaultAsync(predicate, cancellationToken);
        }

        public async Task<bool> UpdatePasswordHashAsync(int userId, string newPasswordHash, CancellationToken cancellationToken = default)
        {
            var rowAffected = await _Users
                .Where(u => u.UserId == userId)
                .ExecuteUpdateAsync(u => u.SetProperty(u => u.PasswordHash, newPasswordHash), cancellationToken);

            return rowAffected > 0;
        }
    }
}
