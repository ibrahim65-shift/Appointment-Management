
using AppointmentManagement.Business.Interfaces.Repositories;
using AppointmentManagement.Business.Interfaces.UnitOfWork;
using AppointmentManagement.DataAccess.Data.Configurations;
using AppointmentManagement.DataAccess.Repositories;
using AppointmentManagement.DataAccess.Repositories.Generic;
using Microsoft.Extensions.DependencyInjection;

namespace AppointmentManagement.DataAccess
{
    public static class DependencyInjection
    {
        public static IServiceCollection AddDataAccess(this IServiceCollection services)
        {
            services.AddScoped(typeof(IGenericRepository<>), typeof(GenericRepository<>));
            services.AddScoped<IUnitOfWork, AppointmentManagement.DataAccess.UnitOfWork.UnitOfWork>();
            services.AddScoped<IUserRepository, UserRepository>();
            services.AddScoped<IRefreshTokenRepository, RefreshTokenRepository>();
            services.AddScoped<IPersonRepository, PersonRepository>();
            services.AddScoped<IAccountChangeRequestRepository, AccountChangeRequestRepository>();
            services.AddScoped<IPaymentMethodRepository, PaymentMethodRepository>();
            services.AddScoped<IPaymentStatusRepository, PaymentStatusRepository>();
            services.AddScoped<IRoleRepository, RoleRepository>();
            services.AddScoped<IAppointmentStatusRepository, AppointmentStatusRepository>();
            services.AddScoped<IUserProfileRepository, UserProfileRepository>();
            services.AddScoped<IEmployeeRepository, EmployeeRepository>();
            services.AddScoped<IServiceRepository, ServiceRepository>();
            services.AddScoped<ITimeSlotRepository, TimeSlotRepository>();
            services.AddScoped<IEmployeeServiceRepository, EmployeeServiceRepository>();
            services.AddScoped<IPaymentRepository, PaymentRepository>();
            services.AddScoped<IAppointmentRepository, AppointmentRepository>();
            services.AddScoped<IReviewRepository, ReviewRepository>();

            return services;
        }
    }
}
