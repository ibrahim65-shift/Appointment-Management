
using AppointmentManagement.Business.Common.Jwt;
using AppointmentManagement.Business.Interfaces.Auth;
using AppointmentManagement.Business.Interfaces.Services;
using AppointmentManagement.Business.Services;
using AppointmentManagement.Business.Services.Appointments;
using AppointmentManagement.Business.Services.Auth;
using AppointmentManagement.Business.Services.Employees;
using AppointmentManagement.Business.Services.EmployeeServices;
using AppointmentManagement.Business.Services.Payments;
using AppointmentManagement.Business.Services.People;
using AppointmentManagement.Business.Services.Registration;
using AppointmentManagement.Business.Services.Reviews;
using AppointmentManagement.Business.Services.Services;
using AppointmentManagement.Business.Services.TimeSlots;
using AppointmentManagement.Business.Services.UserProfiles;
using AppointmentManagement.Business.Services.Users;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
namespace AppointmentManagement.Business
{
    public static class DependencyInjection
    {
        public static IServiceCollection AddBusiness(this IServiceCollection services, IConfiguration configuration)
        {
            services.Configure<JwtSettings>(configuration.GetSection("JwtSettings"));

            // ==================
            // Services
            // ==================

            services.AddScoped<IPasswordHasher, PasswordHasherService>();
            services.AddScoped<IJwtTokenService, JwtTokenService>();
            services.AddScoped<IAuthService, AuthService>();
            services.AddScoped<IPersonService, PersonService>();
            services.AddScoped<IEmailService, EmailService>();
            services.AddScoped<ISmsService, SmsService>();
            services.AddScoped<IUserService, UserService>();
            services.AddSingleton<ILookupService, LookupService>();
            services.AddScoped<IUserProfileService, UserProfileService>();
            services.AddScoped<IUserRegistrationService, UserRegistrationService>();
            services.AddScoped<IEmployeeService, EmployeeService>();
            services.AddScoped<IServiceService, ServiceService>();
            services.AddScoped<ITimeSlotService, TimeSlotService>();
            services.AddScoped<IEmployeeServiceAssignmentService, EmployeeServiceAssignmentService>();
            services.AddScoped<IPaymentService, PaymentService>();
            services.AddScoped<IAppointmentService, AppointmentService>();
            services.AddScoped<IReviewService, ReviewService>();


            // ==================
            // Validators
            // ==================

            services.AddScoped<AuthValidator>();
            services.AddScoped<PersonValidator>();
            services.AddScoped<UserValidator>();
            services.AddScoped<UserProfileValidator>();
            services.AddScoped<UserRegistrationValidator>();
            services.AddScoped<EmployeeValidator>();
            services.AddScoped<ServiceValidator>();
            services.AddScoped<TimeSlotValidator>();
            services.AddScoped<EmployeeServiceValidator>();
            services.AddScoped<PaymentValidator>();
            services.AddScoped<AppointmentValidator>();
            services.AddScoped<ReviewValidator>();

            return services;
        }
    }
}
