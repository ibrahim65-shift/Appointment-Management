using AppointmentManagement.Business.Interfaces.Repositories;
using AppointmentManagement.DataAccess.Repositories.Generic;
using AppointmentManagement.Domain.Entities;

namespace AppointmentManagement.DataAccess.Data.Configurations
{
    public class ServiceRepository : GenericRepository<Service>, IServiceRepository
    {
        public ServiceRepository(AppointmentManagementDbContext context) : base(context)
        {
        }
    }
}
