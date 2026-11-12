
using AppointmentManagement.Business.Interfaces.Repositories;
using AppointmentManagement.DataAccess.Data;
using AppointmentManagement.DataAccess.Repositories.Generic;
using AppointmentManagement.Domain.Entities;

namespace AppointmentManagement.DataAccess.Repositories
{
    public class TimeSlotRepository : GenericRepository<TimeSlot>, ITimeSlotRepository
    {
        public TimeSlotRepository(AppointmentManagementDbContext context) : base(context)
        {
        }
    }
}
