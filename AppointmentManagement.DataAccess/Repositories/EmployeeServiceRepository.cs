using AppointmentManagement.Business.Interfaces.Repositories;
using AppointmentManagement.DataAccess.Data;
using AppointmentManagement.DataAccess.Repositories.Generic;
using AppointmentManagement.Domain.Entities;

namespace AppointmentManagement.DataAccess.Repositories
{
    public class EmployeeServiceRepository : GenericRepository<EmployeeService>, IEmployeeServiceRepository
    {
        public EmployeeServiceRepository(AppointmentManagementDbContext context) : base(context)
        {
        }
    }
}
