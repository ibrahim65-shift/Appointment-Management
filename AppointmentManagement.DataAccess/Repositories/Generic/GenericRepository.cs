using AppointmentManagement.Business.Common.Pagination;
using AppointmentManagement.Business.Interfaces.Repositories;
using AppointmentManagement.DataAccess.Data;
using Microsoft.EntityFrameworkCore;
using System.Linq.Expressions;

namespace AppointmentManagement.DataAccess.Repositories.Generic
{
    public class GenericRepository<T> : IGenericRepository<T> where T : class
    {
        private readonly DbSet<T> _dbSet;
        private const int _maxPageSize = 100;
        public GenericRepository(AppointmentManagementDbContext context)
        {
            _dbSet = context.Set<T>();
        }
        public async Task<T?> GetByIdAsync(int id, CancellationToken cancellationToken = default)
        {
            return await _dbSet.FindAsync(new object[] { id }, cancellationToken);
        }
        public async Task<T?> GetByAsync(Expression<Func<T, bool>> predicate, bool asNoTracking = true, CancellationToken cancellationToken = default)
        {
            IQueryable<T> query = _dbSet;
            if (asNoTracking)
                query = query.AsNoTracking();

            return await query.FirstOrDefaultAsync(predicate, cancellationToken);
        }
        public async Task<TResult?> GetProjectedAsync<TResult>(Expression<Func<T, bool>> predicate,
         Expression<Func<T, TResult>> selector, CancellationToken cancellationToken = default)
        {
            return await _dbSet
                .AsNoTracking()
                .Where(predicate)
                .Select(selector)
                .FirstOrDefaultAsync(cancellationToken);
        }
        public async Task<IReadOnlyList<TResult>> GetProjectedListAsync<TResult>(Expression<Func<T, bool>>? predicate,
            Expression<Func<T, TResult>> selector, CancellationToken cancellationToken = default)
        {
            IQueryable<T> query = _dbSet.AsNoTracking();

            query = predicate != null ? query.Where(predicate) : query;

            return await query.Select(selector).ToListAsync(cancellationToken);

        }
        public async Task<IReadOnlyList<T>> FindAsync(Expression<Func<T, bool>> predicate, bool trackChanges = false, CancellationToken cancellationToken = default)
        {
            ArgumentNullException.ThrowIfNull(predicate);

            IQueryable<T> query = trackChanges ? _dbSet : _dbSet.AsNoTracking();
            return await query.Where(predicate).ToListAsync(cancellationToken);
        }
        public async Task<IReadOnlyList<T>> GetAllAsync(bool trackChanges = false, CancellationToken cancellationToken = default)
        {
            IQueryable<T> query = trackChanges ? _dbSet : _dbSet.AsNoTracking();
            return await query.ToListAsync(cancellationToken);
        }
        public async Task<PagedResult<TResult>> GetPageAsync<TProperty, TResult>(int pageNumber, int pageSize,
            Expression<Func<T, TProperty>>? orderBy,
            Expression<Func<T, TResult>> selector,
            Expression<Func<T, bool>>? predicate = null,
            bool descending = false,
            CancellationToken cancellationToken = default)
        {
            ArgumentNullException.ThrowIfNull(selector);

            _ValidatePagination(pageNumber, pageSize);

            if (pageSize > _maxPageSize)
            {
                throw new ArgumentOutOfRangeException(nameof(pageSize), $"Page size cannot exceed {_maxPageSize}.");
            }

            IQueryable<T> query = _dbSet.AsNoTracking();

            if (predicate is not null)
            {
                query = query.Where(predicate);
            }

            var totalCount = await query.CountAsync(cancellationToken);

            if (orderBy is not null)
            {
                query = descending ? query.OrderByDescending(orderBy) : query.OrderBy(orderBy);
            }

            var items = await query
                .Select(selector)
                .Skip((pageNumber - 1) * pageSize)
                .Take(pageSize)
                .ToListAsync(cancellationToken);

            return new PagedResult<TResult>
            {
                Items = items,
                PageNumber = pageNumber,
                PageSize = pageSize,
                TotalCount = totalCount
            };
        }
        public async Task<bool> ExistsAsync(Expression<Func<T, bool>> predicate, CancellationToken cancellationToken = default)
        {
            return await _dbSet.AnyAsync(predicate, cancellationToken);
        }
        public async Task<int> CountAsync(Expression<Func<T, bool>>? predicate = null, CancellationToken cancellationToken = default)
        {
            if (predicate == null)
                return await _dbSet.CountAsync(cancellationToken);

            return await _dbSet.CountAsync(predicate, cancellationToken);
        }
        public async Task AddAsync(T entity, CancellationToken cancellationToken = default)
        {
            await _dbSet.AddAsync(entity, cancellationToken);
        }
        public async Task AddRange(IEnumerable<T> entities, CancellationToken cancellationToken = default)
        {
            ArgumentNullException.ThrowIfNull(entities);
            await _dbSet.AddRangeAsync(entities, cancellationToken);
        }
        public void Update(T entity)
        {
            _dbSet.Update(entity);
        }
        public void Remove(T entity)
        {
            _dbSet.Remove(entity);
        }
        private void _ValidatePagination(int pageNumber, int pageSize)
        {
            if (pageNumber < 1)
                throw new ArgumentOutOfRangeException(nameof(pageNumber), "Page number must be greater than 0.");

            if (pageSize < 1)
                throw new ArgumentOutOfRangeException(nameof(pageSize), "Page size must be greater than 0.");
        }
    }
}
