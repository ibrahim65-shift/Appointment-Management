using AppointmentManagement.Business.Interfaces.Repositories;
using AppointmentManagement.DataAccess.Data;
using AppointmentManagement.DataAccess.Repositories.Generic;
using AppointmentManagement.Domain.Entities;

namespace AppointmentManagement.DataAccess.Repositories
{
    public class AppointmentStatusRepository : GenericRepository<AppointmentStatus>, IAppointmentStatusRepository
    {
        public AppointmentStatusRepository(AppointmentManagementDbContext context) : base(context)
        {
        }
    }
}
