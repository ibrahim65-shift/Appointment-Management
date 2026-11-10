using AppointmentManagement.Business.Interfaces.Repositories;
using AppointmentManagement.DataAccess.Data;
using AppointmentManagement.DataAccess.Repositories.Generic;
using AppointmentManagement.Domain.Entities;

namespace AppointmentManagement.DataAccess.Repositories
{
    public class EmployeeRepository : GenericRepository<Employee>, IEmployeeRepository
    {
        public EmployeeRepository(AppointmentManagementDbContext context) : base(context)
        {
        }
    }
}
