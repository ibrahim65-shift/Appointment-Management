using AppointmentManagement.Business.Common.Results;
using AppointmentManagement.Business.DTOs.Lookups;
using AppointmentManagement.Business.Interfaces.Services;
using AppointmentManagement.Business.Interfaces.UnitOfWork;
using Microsoft.Extensions.Caching.Memory;
using Microsoft.Extensions.DependencyInjection;

namespace AppointmentManagement.Business.Services
{
    public class LookupService : ILookupService
    {
        private readonly IMemoryCache _memoryCache;
        private readonly IServiceScopeFactory _scopeFactory;

        private const string PaymentMethodsCacheKey = "Cache_PaymentMethods";
        private const string PaymentStatusesCacheKey = "Cache_PaymentStatuses";
        private const string RolesCacheKey = "Cache_Roles";
        private const string AppointmentStatusesCacheKey = "Cache_AppointmentStatuses";

        private readonly TimeSpan _cacheDuration = TimeSpan.FromHours(24);

        public LookupService(IMemoryCache memoryCache, IServiceScopeFactory scopeFactory)
        {
            _memoryCache = memoryCache;
            _scopeFactory = scopeFactory;
        }

        public async Task<ServiceResult<IEnumerable<PaymentMethodDto>>> GetPaymentMethodsAsync(CancellationToken cancellationToken = default)
        {
            return await GetOrSetCacheAsync<PaymentMethodDto>(
                PaymentMethodsCacheKey,
                "PaymentMethodsNotFound",
                async (uow) => await uow.PaymentMethods.GetProjectedListAsync(null, p => new PaymentMethodDto
                {
                    Id = p.PaymentMethodId,
                    Method = p.Method
                }, cancellationToken),
                cancellationToken
            );
        }
        public async Task<ServiceResult<IEnumerable<PaymentStatusDto>>> GetPaymentStatusesAsync(CancellationToken cancellationToken = default)
        {
            return await GetOrSetCacheAsync<PaymentStatusDto>(
                PaymentStatusesCacheKey,
                "PaymentStatusesNotFound",
                async (uow) => await uow.PaymentStatuses.GetProjectedListAsync(null, p => new PaymentStatusDto
                {
                    Id = p.StatusId,
                    StatusName = p.StatusName
                }, cancellationToken),
                cancellationToken
            );
        }
        public async Task<ServiceResult<IEnumerable<RoleDto>>> GetRolesAsync(CancellationToken cancellationToken = default)
        {
            return await GetOrSetCacheAsync<RoleDto>(
                RolesCacheKey,
                "RolesNotFound",
                async (uow) => await uow.Roles.GetProjectedListAsync(null, r => new RoleDto
                {
                    Id = r.RoleId,
                    RoleName = r.RoleName
                }, cancellationToken),
                cancellationToken
            );
        }
        public async Task<ServiceResult<IEnumerable<AppointmentStatusDto>>> GetAppointmentStatusesAsync(CancellationToken cancellationToken = default)
        {
            return await GetOrSetCacheAsync<AppointmentStatusDto>(
                AppointmentStatusesCacheKey,
                "AppointmentStatusesNotFound",
                async (uow) => await uow.AppointmentStatuses.GetProjectedListAsync(null, a => new AppointmentStatusDto
                {
                    Id = a.StatusId,
                    Status = a.StatusName
                }, cancellationToken),
                cancellationToken
            );
        }

        // ==========================================
        // Helper Method
        // ==========================================
        private async Task<ServiceResult<IEnumerable<TDto>>> GetOrSetCacheAsync<TDto>(string cacheKey,string notFoundMessage,
            Func<IUnitOfWork, Task<IEnumerable<TDto>>> fetchAction, CancellationToken cancellationToken)
        {
            if (_memoryCache.TryGetValue(cacheKey, out IEnumerable<TDto>? cachedData) && cachedData is not null)
            {
                return ServiceResult<IEnumerable<TDto>>.Ok(cachedData);
            }

            using( var scope = _scopeFactory.CreateScope())
            {
                var unitOfWork =  scope.ServiceProvider.GetRequiredService<IUnitOfWork>();

                var data = await fetchAction(unitOfWork);

                if (data is null || !data.Any())
                {
                    return ServiceResult<IEnumerable<TDto>>.NotFound(notFoundMessage);
                }

                _memoryCache.Set(cacheKey, data, _cacheDuration);

                return ServiceResult<IEnumerable<TDto>>.Ok(data);
            }
        }
    }
}