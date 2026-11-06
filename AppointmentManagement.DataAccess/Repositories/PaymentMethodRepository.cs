using AppointmentManagement.Business.Interfaces.Repositories;
using AppointmentManagement.DataAccess.Data;
using AppointmentManagement.DataAccess.Repositories.Generic;
using AppointmentManagement.Domain.Entities;


namespace AppointmentManagement.DataAccess.Repositories
{
    public class PaymentMethodRepository : GenericRepository<PaymentMethod>, IPaymentMethodRepository
    {
        public PaymentMethodRepository(AppointmentManagementDbContext context) : base(context)
        {
        }
    }
}
