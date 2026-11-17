using AppointmentManagement.Business.Common.CurrentUser;
using AppointmentManagement.Business.Common.Helpers;
using AppointmentManagement.Business.Common.Pagination;
using AppointmentManagement.Business.Common.Results;
using AppointmentManagement.Business.DTOs.Services;
using AppointmentManagement.Business.Interfaces.Services;
using AppointmentManagement.Business.Interfaces.UnitOfWork;
using AppointmentManagement.Domain.Entities;
using AppointmentManagement.Domain.Enums;
using Microsoft.Extensions.Logging;
using System.Linq.Expressions;

namespace AppointmentManagement.Business.Services.Services
{
    public class ServiceService : IServiceService
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly ICurrentUserService _currentUser;
        private readonly ILogger<ServiceService> _logger;
        private readonly ServiceValidator _validator;

        public ServiceService(
            IUnitOfWork unitOfWork,
            ICurrentUserService currentUser,
            ILogger<ServiceService> logger,
            ServiceValidator validator)
        {
            _unitOfWork = unitOfWork;
            _currentUser = currentUser;
            _logger = logger;
            _validator = validator;
        }

        // ================================
        // Read Operations
        // ================================

        public async Task<ServiceResult<ServiceDto>> GetByIdAsync(int id, CancellationToken cancellationToken = default)
        {
            if (id <= 0)
                return ServiceResult<ServiceDto>.ValidationError("InvalidServiceId");

            if (!_currentUser.TryGetUserId(out _))
                return ServiceResult<ServiceDto>.Unauthorized("UserNotAuthenticated");

            var service = await _unitOfWork.Services.GetProjectedAsync(s => s.ServiceId == id, ServiceProjection, cancellationToken);
            if (service is null)
                return ServiceResult<ServiceDto>.NotFound("ServiceNotFound");

            return ServiceResult<ServiceDto>.Ok(service);
        }
        public async Task<ServiceResult<ServiceDto>> GetByServiceNameAsync(string serviceName, CancellationToken cancellationToken = default)
        {
            if (string.IsNullOrWhiteSpace(serviceName))
                return ServiceResult<ServiceDto>.ValidationError("ServiceNameRequired"); 

            if (!_currentUser.TryGetUserId(out _))
                return ServiceResult<ServiceDto>.Unauthorized("UserNotAuthenticated");

            var service = await _unitOfWork.Services.GetProjectedAsync(s => s.ServiceName.ToLower() == serviceName.ToLower(), ServiceProjection, cancellationToken);
            if (service is null)
                return ServiceResult<ServiceDto>.NotFound("ServiceNotFound");

            return ServiceResult<ServiceDto>.Ok(service);
        }
        public async Task<ServiceResult<ServiceDetailsDto>> GetDetailsByIdAsync(int id, CancellationToken cancellationToken = default)
        {
            if (id <= 0)
                return ServiceResult<ServiceDetailsDto>.ValidationError("InvalidServiceId");

            if (!_currentUser.TryGetUserId(out _))
                return ServiceResult<ServiceDetailsDto>.Unauthorized("UserNotAuthenticated");

            if (!_currentUser.IsInRole(enRole.Admin))
                return ServiceResult<ServiceDetailsDto>.Forbidden("NotAllowed");

            var service = await _unitOfWork.Services.GetProjectedAsync(s => s.ServiceId == id, ServiceDetailsProjection, cancellationToken);
            if (service is null)
                return ServiceResult<ServiceDetailsDto>.NotFound("ServiceNotFound");

            return ServiceResult<ServiceDetailsDto>.Ok(service);
        }
        public async Task<ServiceResult<ServiceDetailsDto>> GetDetailsByServiceNameAsync(string serviceName, CancellationToken cancellationToken = default)
        {
            if (string.IsNullOrWhiteSpace(serviceName))
                return ServiceResult<ServiceDetailsDto>.ValidationError("ServiceNameRequired"); 

            if (!_currentUser.TryGetUserId(out _))
                return ServiceResult<ServiceDetailsDto>.Unauthorized("UserNotAuthenticated");

            if (!_currentUser.IsInRole(enRole.Admin))
                return ServiceResult<ServiceDetailsDto>.Forbidden("NotAllowed");

            var service = await _unitOfWork.Services.GetProjectedAsync(s => s.ServiceName.ToLower() == serviceName.ToLower(), ServiceDetailsProjection, cancellationToken);
            if (service is null)
                return ServiceResult<ServiceDetailsDto>.NotFound("ServiceNotFound");

            return ServiceResult<ServiceDetailsDto>.Ok(service);
        }
        public async Task<ServiceResult<PagedResult<ServiceDto>>> GetPageAsync(int pageNumber = 1, int pageSize = 20, CancellationToken cancellationToken = default)
        {
            if (!_currentUser.TryGetUserId(out _))
                return ServiceResult<PagedResult<ServiceDto>>.Unauthorized("UserNotAuthenticated");

            pageNumber = pageNumber <= 0 ? 1 : pageNumber;
            pageSize = (pageSize <= 0 || pageSize > 100) ? 20 : pageSize;

            var result = await _unitOfWork.Services.GetPageAsync(
                pageNumber: pageNumber,
                pageSize: pageSize,
                orderBy: s => s.ServiceId,
                selector: ServiceProjection,
                predicate: null,
                descending: true,
                cancellationToken
            );

            return ServiceResult<PagedResult<ServiceDto>>.Ok(result);
        }

        // ================================
        // Write Operations
        // ================================

        public async Task<ServiceResult<ServiceDto>> CreateAsync(CreateServiceDto dto, CancellationToken cancellationToken = default)
        {
            ArgumentNullException.ThrowIfNull(dto);

            var validation = _validator.ValidateCreate(dto);
            if (!validation.IsValid)
                return ServiceResult<ServiceDto>.ValidationFail(validation);

            if (!_currentUser.TryGetUserId(out int currentUserId))
                return ServiceResult<ServiceDto>.Unauthorized("UserNotAuthenticated");

            if (!_currentUser.IsInRole(enRole.Admin))
                return ServiceResult<ServiceDto>.Forbidden("NotAllowed");

            if (await _unitOfWork.Services.ExistsAsync(s => s.ServiceName.ToLower() == dto.ServiceName.ToLower(), cancellationToken))
                return ServiceResult<ServiceDto>.BusinessRule("ServiceNameAlreadyExists");

            var entity = new Service
            {
                ServiceName = dto.ServiceName.Trim(),
                EstimatedDurationMinutes = dto.EstimatedDurationMinutes,
                Price = dto.Price,
                Description = dto.Description?.Trim(),
                IsActive = dto.IsActive,
                IsDeleted = false,
                CreatedDate = DateTime.UtcNow,
                CreatedByUserId = currentUserId
            };

            await _unitOfWork.Services.AddAsync(entity, cancellationToken);
            await _unitOfWork.SaveChangesAsync(cancellationToken);

            _logger.LogInformation("Service created successfully. ServiceId: {ServiceId} by User: {UserId}", entity.ServiceId, currentUserId);

            var createdDto = await _unitOfWork.Services.GetProjectedAsync(s => s.ServiceId == entity.ServiceId, ServiceProjection, cancellationToken);
            return ServiceResult<ServiceDto>.Created(createdDto!);
        }
        public async Task<ServiceResult<bool>> UpdateAsync(int serviceId, UpdateServiceDto dto, CancellationToken cancellationToken = default)
        {
            ArgumentNullException.ThrowIfNull(dto);

            if (serviceId <= 0)
                return ServiceResult<bool>.ValidationError("InvalidServiceId");

            var validation = _validator.ValidateUpdate(dto);
            if (!validation.IsValid)
                return ServiceResult<bool>.ValidationFail(validation);

            if (!_currentUser.TryGetUserId(out int currentUserId))
                return ServiceResult<bool>.Unauthorized("UserNotAuthenticated");

            if (!_currentUser.IsInRole(enRole.Admin))
                return ServiceResult<bool>.Forbidden("NotAllowed");

            var serviceEntity = await _unitOfWork.Services.GetByIdAsync(serviceId, cancellationToken);
            if (serviceEntity is null)
                return ServiceResult<bool>.NotFound("ServiceNotFound");

            if (!string.Equals(serviceEntity.ServiceName, dto.ServiceName, StringComparison.OrdinalIgnoreCase) &&
                await _unitOfWork.Services.ExistsAsync(s => s.ServiceName.ToLower() == dto.ServiceName.ToLower(), cancellationToken))
                return ServiceResult<bool>.BusinessRule("ServiceNameAlreadyExists");

            serviceEntity.ServiceName = dto.ServiceName.Trim();
            serviceEntity.EstimatedDurationMinutes = dto.EstimatedDurationMinutes;
            serviceEntity.Price = dto.Price;
            serviceEntity.Description = dto.Description?.Trim();
            serviceEntity.EditedDate = DateTime.UtcNow;
            serviceEntity.EditedByUserId = currentUserId;

            _unitOfWork.Services.Update(serviceEntity);
            await _unitOfWork.SaveChangesAsync(cancellationToken);

            _logger.LogInformation("Service updated successfully. ServiceId: {ServiceId} by User: {UserId}", serviceId, currentUserId);

            return ServiceResult<bool>.Ok(true);
        }
        public async Task<ServiceResult<bool>> ToggleActiveStatusAsync(int serviceId, CancellationToken cancellationToken = default)
        {
            if (serviceId <= 0)
                return ServiceResult<bool>.ValidationError("InvalidServiceId");

            if (!_currentUser.TryGetUserId(out int currentUserId))
                return ServiceResult<bool>.Unauthorized("UserNotAuthenticated");

            if (!_currentUser.IsInRole(enRole.Admin))
                return ServiceResult<bool>.Forbidden("NotAllowed");

            var serviceEntity = await _unitOfWork.Services.GetByIdAsync(serviceId, cancellationToken);
            if (serviceEntity is null)
                return ServiceResult<bool>.NotFound("ServiceNotFound");

            serviceEntity.IsActive = !serviceEntity.IsActive;
            serviceEntity.EditedDate = DateTime.UtcNow;
            serviceEntity.EditedByUserId = currentUserId;

            _unitOfWork.Services.Update(serviceEntity);
            await _unitOfWork.SaveChangesAsync(cancellationToken);

            _logger.LogInformation("Service active status toggled successfully. ServiceId: {ServiceId}, NewIsActive: {NewIsActive} by User: {UserId}",
                serviceId, serviceEntity.IsActive, currentUserId);

            return ServiceResult<bool>.Ok(true);
        }
        public async Task<ServiceResult<bool>> DeleteAsync(int serviceId, CancellationToken cancellationToken = default)
        {
            if (serviceId <= 0)
                return ServiceResult<bool>.ValidationError("InvalidServiceId");

            if (!_currentUser.TryGetUserId(out int currentUserId))
                return ServiceResult<bool>.Unauthorized("UserNotAuthenticated");

            if (!_currentUser.IsInRole(enRole.Admin))
                return ServiceResult<bool>.Forbidden("NotAllowed"); 

            var serviceEntity = await _unitOfWork.Services.GetByIdAsync(serviceId, cancellationToken);
            if (serviceEntity is null)
                return ServiceResult<bool>.NotFound("ServiceNotFound");

            serviceEntity.IsDeleted = true;
            serviceEntity.IsActive = false;
            serviceEntity.EditedDate = DateTime.UtcNow;
            serviceEntity.EditedByUserId = currentUserId;

            _unitOfWork.Services.Update(serviceEntity);
            await _unitOfWork.SaveChangesAsync(cancellationToken);

            _logger.LogInformation("Service soft-deleted successfully. ServiceId: {ServiceId} by User: {UserId}", serviceId, currentUserId);

            return ServiceResult<bool>.Ok(true);
        }

        // ================================
        // Projections & Helpers
        // ================================

        private static readonly Expression<Func<Service, ServiceDto>> ServiceProjection = s => new ServiceDto
        {
            ServiceId = s.ServiceId,
            ServiceName = s.ServiceName,
            EstimatedDurationMinutes = s.EstimatedDurationMinutes,
            Price = s.Price,
            Description = s.Description,
            IsActive = s.IsActive
        };

        private static readonly Expression<Func<Service, ServiceDetailsDto>> ServiceDetailsProjection = s => new ServiceDetailsDto
        {
            ServiceId = s.ServiceId,
            ServiceName = s.ServiceName,
            EstimatedDurationMinutes = s.EstimatedDurationMinutes,
            Price = s.Price,
            Description = s.Description,
            IsActive = s.IsActive,
            CreatedDate = s.CreatedDate,
            CreatedByUserId = s.CreatedByUserId,
            EditedDate = s.EditedDate,
            EditedByUserId = s.EditedByUserId
        };
    }
}