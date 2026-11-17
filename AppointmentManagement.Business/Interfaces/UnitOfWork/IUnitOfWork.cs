using AppointmentManagement.Business.Interfaces.Repositories;

namespace AppointmentManagement.Business.Interfaces.UnitOfWork
{
    public interface IUnitOfWork
    {
        IPersonRepository People { get; }
        IUserRepository Users { get; }
        IAccountChangeRequestRepository AccountChangeRequests { get; }
        IRefreshTokenRepository RefreshTokens { get; }
        IPaymentStatusRepository PaymentStatuses { get; }
        IPaymentMethodRepository PaymentMethods { get; }
        IRoleRepository Roles { get; }
        IAppointmentStatusRepository AppointmentStatuses { get; }
        IUserProfileRepository UserProfiles { get; }
        IEmployeeRepository Employees { get; }
        IServiceRepository Services { get; }
        ITimeSlotRepository TimeSlots { get; }
        IEmployeeServiceRepository EmployeeServices { get; }
        IPaymentRepository Payments { get; }
        IAppointmentRepository Appointments { get; }
        IReviewRepository Reviews { get; }
        Task BeginTransactionAsync(CancellationToken cancellationToken = default);
        Task CommitTransactionAsync(CancellationToken cancellationToken = default);
        Task RollbackTransactionAsync(CancellationToken cancellationToken = default);
        Task<int> SaveChangesAsync(CancellationToken cancellationToken = default);
    }
}
