using AppointmentManagement.Business.Interfaces.Repositories;
using AppointmentManagement.Business.Interfaces.UnitOfWork;
using AppointmentManagement.DataAccess.Data;
using Microsoft.EntityFrameworkCore.Storage;

namespace AppointmentManagement.DataAccess.UnitOfWork
{
    public class UnitOfWork : IUnitOfWork,IDisposable,IAsyncDisposable
    {
        private readonly AppointmentManagementDbContext _context;
        private IDbContextTransaction? _transaction;

        public IPersonRepository People { get; }
        public IUserRepository Users { get; }
        public IRefreshTokenRepository RefreshTokens { get; }
        public IAccountChangeRequestRepository AccountChangeRequests { get; }
        public IPaymentStatusRepository PaymentStatuses{ get; }                                    
        public IPaymentMethodRepository PaymentMethods { get; }
        public IRoleRepository Roles { get; }
        public IAppointmentStatusRepository AppointmentStatuses { get; }
        public IUserProfileRepository UserProfiles { get; }
        public IEmployeeRepository Employees { get; }
        public IServiceRepository Services { get; }

        public ITimeSlotRepository TimeSlots { get; }

        public IEmployeeServiceRepository EmployeeServices{ get; }

        public IPaymentRepository Payments { get; }

        public IAppointmentRepository Appointments { get; }

        public IReviewRepository Reviews { get; }

        public UnitOfWork(
            AppointmentManagementDbContext context,
            IPersonRepository personRepository,
            IUserRepository userRepository,
            IRefreshTokenRepository refreshTokenRepository,
            IAccountChangeRequestRepository accountChangeRequestRepository,
            IPaymentMethodRepository paymentMethodRepository,
            IPaymentStatusRepository paymentStatusRepository,
            IRoleRepository roleRepository,
            IAppointmentStatusRepository appointmentStatusRepository,
            IUserProfileRepository userProfileRepository,
            IEmployeeRepository employeeRepository,
            IServiceRepository serviceRepository,
            ITimeSlotRepository timeSlotRepository,
            IEmployeeServiceRepository employeeServiceRepository,
            IPaymentRepository paymentRepository,
            IAppointmentRepository appointmentRepository,
            IReviewRepository reviewRepository
            )
        {
            _context = context;
            People = personRepository;
            Users = userRepository;
            RefreshTokens = refreshTokenRepository;
            AccountChangeRequests = accountChangeRequestRepository;
            PaymentMethods = paymentMethodRepository;
            PaymentStatuses = paymentStatusRepository;
            Roles = roleRepository;
            AppointmentStatuses = appointmentStatusRepository;
            UserProfiles = userProfileRepository;
            Employees = employeeRepository;
            Services = serviceRepository;
            TimeSlots = timeSlotRepository;
            EmployeeServices = employeeServiceRepository;
            Payments = paymentRepository;
            Appointments = appointmentRepository;
            Reviews = reviewRepository;
        }

        public async Task BeginTransactionAsync(CancellationToken cancellationToken = default)
        {
            if (_transaction != null)
            {
                throw new InvalidOperationException("A transaction is already active");
            }

            _transaction = await _context.Database.BeginTransactionAsync(cancellationToken);
        }
        public async Task CommitTransactionAsync(CancellationToken cancellationToken = default)
        {
            if (_transaction == null)
            {
                throw new InvalidOperationException("no active transaction exists");
            }

            try
            {
                await _transaction.CommitAsync(cancellationToken);
            }
            finally
            {
                await _transaction.DisposeAsync();
                _transaction = null;
            }
        }
        public async Task RollbackTransactionAsync(CancellationToken cancellationToken = default)
        {
            if (_transaction == null)
            {
                throw new InvalidOperationException("no active transaction exists");
            }
            try
            {
                await _transaction.RollbackAsync(cancellationToken);
            }
            finally
            {
                await _transaction.DisposeAsync();
                _transaction = null;
            }
        }
        public async Task<int> SaveChangesAsync(CancellationToken cancellationToken = default)
        {
            return await _context.SaveChangesAsync(cancellationToken);
        }
        public async ValueTask DisposeAsync()
        {
            if (_transaction is null)
                return;

            try
            {
                await _transaction.RollbackAsync(CancellationToken.None);
            }
            finally
            {
                await _transaction.DisposeAsync();
                _transaction = null;
            }
        }

        public void Dispose()
        {
            _context.Dispose();
        }
    }
}
