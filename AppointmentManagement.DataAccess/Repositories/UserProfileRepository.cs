using AppointmentManagement.Business.Interfaces.Repositories;
using AppointmentManagement.DataAccess.Data;
using AppointmentManagement.DataAccess.Repositories.Generic;
using AppointmentManagement.Domain.Entities;

namespace AppointmentManagement.DataAccess.Repositories
{
    public class UserProfileRepository : GenericRepository<UserProfile>, IUserProfileRepository
    {
        public UserProfileRepository(AppointmentManagementDbContext context) : base(context)
        {
        }
    }
}
