using AppointmentManagement.Business.Common.Pagination;
using System.Linq.Expressions;

namespace AppointmentManagement.Business.Interfaces.Repositories
{
    public interface IGenericRepository<T> where T : class
    {
        // ==========================================
        // 1. Write & Entity Operations (للـ CUD & Tracking)
        // ==========================================
        Task<T?> GetByIdAsync(int id, CancellationToken cancellationToken = default);
        Task<T?> GetByAsync(Expression<Func<T, bool>> predicate, bool asNoTracking = true, CancellationToken cancellationToken = default);
        Task<IReadOnlyList<T>> FindAsync(Expression<Func<T, bool>> predicate, bool trackChanges = false, CancellationToken cancellationToken = default);
        Task<IReadOnlyList<T>> GetAllAsync(bool trackChanges = false, CancellationToken cancellationToken = default);

        Task<PagedResult<TResult>> GetPageAsync<TProperty, TResult>(int pageNumber, int pageSize,
            Expression<Func<T, TProperty>>? orderBy,
            Expression<Func<T, TResult>> selector,
            Expression<Func<T, bool>>? predicate = null,
            bool descending = false,
            CancellationToken cancellationToken = default);

        Task<bool> ExistsAsync(Expression<Func<T, bool>> predicate, CancellationToken cancellationToken = default);
        Task<int> CountAsync(Expression<Func<T, bool>>? predicate = null, CancellationToken cancellationToken = default);

        Task AddAsync(T entity, CancellationToken cancellationToken = default);
        Task AddRange(IEnumerable<T> entities, CancellationToken cancellationToken = default);
        void Update(T entity);
        void Remove(T entity);

        // ==========================================
        // 2. Projections (للـ Read Only / DTOs)
        // ==========================================

        Task<TResult?> GetProjectedAsync<TResult>(Expression<Func<T, bool>> predicate,
            Expression<Func<T, TResult>> selector, CancellationToken cancellationToken = default);
        Task<IReadOnlyList<TResult>> GetProjectedListAsync<TResult>(Expression<Func<T, bool>>? predicate,
            Expression<Func<T, TResult>> selector, CancellationToken cancellationToken = default);
    }
}