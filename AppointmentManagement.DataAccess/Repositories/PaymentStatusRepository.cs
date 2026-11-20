using AppointmentManagement.Business.Interfaces.Repositories;
using AppointmentManagement.DataAccess.Data;
using AppointmentManagement.DataAccess.Repositories.Generic;
using AppointmentManagement.Domain.Entities;


namespace AppointmentManagement.DataAccess.Repositories
{
    public class PaymentStatusRepository : GenericRepository<PaymentStatus>, IPaymentStatusRepository
    {
        public PaymentStatusRepository(AppointmentManagementDbContext context) : base(context)
        {
        }
    }
}
