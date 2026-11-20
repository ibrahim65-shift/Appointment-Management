using AppointmentManagement.Business.Common.CurrentUser;
using AppointmentManagement.Business.Common.Helpers;
using AppointmentManagement.Business.Common.Pagination;
using AppointmentManagement.Business.Common.Results;
using AppointmentManagement.Business.DTOs.Appointments;
using AppointmentManagement.Business.Interfaces.Services;
using AppointmentManagement.Business.Interfaces.UnitOfWork;
using AppointmentManagement.Domain.Entities;
using AppointmentManagement.Domain.Enums;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using System.Linq.Expressions;

namespace AppointmentManagement.Business.Services.Appointments
{
    public class AppointmentService : IAppointmentService
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly ICurrentUserService _currentUser;
        private readonly ILogger<AppointmentService> _logger;
        private readonly AppointmentValidator _validator;

        public AppointmentService(
            IUnitOfWork unitOfWork,
            ICurrentUserService currentUser,
            ILogger<AppointmentService> logger,
            AppointmentValidator validator)
        {
            _unitOfWork = unitOfWork;
            _currentUser = currentUser;
            _logger = logger;
            _validator = validator;
        }

        // ================================
        // Read Operations
        // ================================

        public async Task<ServiceResult<AppointmentDto>> GetByIdAsync(int id, CancellationToken cancellationToken = default)
        {
            if (id <= 0)
                return ServiceResult<AppointmentDto>.ValidationError("InvalidAppointmentId");

            if (!_currentUser.TryGetUserId(out int currentUserId))
                return ServiceResult<AppointmentDto>.Unauthorized("UserNotAuthenticated");

            var appointment = await _unitOfWork.Appointments.GetProjectedAsync(
                a => a.AppointmentId == id,
                AppointmentProjection,
                cancellationToken);

            if (appointment is null)
                return ServiceResult<AppointmentDto>.NotFound("AppointmentNotFound");

            if (!await AuthorizeAccessAsync(appointment, currentUserId, cancellationToken))
                return ServiceResult<AppointmentDto>.Forbidden("NotAllowed");

            return ServiceResult<AppointmentDto>.Ok(appointment);
        }
        public async Task<ServiceResult<PagedResult<AppointmentDto>>> GetPageAsync(int pageNumber = 1, int pageSize = 20, CancellationToken cancellationToken = default)
        {
            if (!_currentUser.TryGetUserId(out int currentUserId))
                return ServiceResult<PagedResult<AppointmentDto>>.Unauthorized("UserNotAuthenticated");

            pageNumber = pageNumber <= 0 ? 1 : pageNumber;
            pageSize = (pageSize <= 0 || pageSize > 100) ? 20 : pageSize;

            Expression<Func<Appointment, bool>>? predicate = null;

            if (_currentUser.IsInRole(enRole.Admin))
            {
                predicate = null;
            }
            else if (_currentUser.IsInRole(enRole.Employee))
            {
                int? employeeId = await GetEmployeeIdByUserIdAsync(currentUserId, cancellationToken);
                if (employeeId is null)
                    return ServiceResult<PagedResult<AppointmentDto>>.Forbidden("EmployeeNotFound");

                predicate = a => a.EmployeeId == employeeId.Value;
            }
            else
            {
                predicate = a => a.CustomerUserId == currentUserId;
            }

            var result = await _unitOfWork.Appointments.GetPageAsync(
                pageNumber: pageNumber,
                pageSize: pageSize,
                orderBy: a => a.AppointmentId,
                selector: AppointmentProjection,
                predicate: predicate,
                descending: true,
                cancellationToken
            );

            return ServiceResult<PagedResult<AppointmentDto>>.Ok(result);
        }
        public async Task<ServiceResult<AppointmentDetailsDto>> GetDetailsByIdAsync(int id, CancellationToken cancellationToken = default)
        {
            if (id <= 0)
                return ServiceResult<AppointmentDetailsDto>.ValidationError("InvalidAppointmentId");

            if (!_currentUser.TryGetUserId(out int currentUserId))
                return ServiceResult<AppointmentDetailsDto>.Unauthorized("UserNotAuthenticated");

            if (!_currentUser.IsInRole(enRole.Admin))
                return ServiceResult<AppointmentDetailsDto>.Forbidden("NotAllowed");

            var appointment = await _unitOfWork.Appointments.GetProjectedAsync(
                a => a.AppointmentId == id,
                AppointmentDetailsProjection,
                cancellationToken);

            if (appointment is null)
                return ServiceResult<AppointmentDetailsDto>.NotFound("AppointmentNotFound");

            return ServiceResult<AppointmentDetailsDto>.Ok(appointment);
        }
        public async Task<ServiceResult<PagedResult<AppointmentDetailsDto>>> GetPageDetailsAsync(int pageNumber = 1, int pageSize = 20, CancellationToken cancellationToken = default)
        {
            if (!_currentUser.TryGetUserId(out _))
                return ServiceResult<PagedResult<AppointmentDetailsDto>>.Unauthorized("UserNotAuthenticated");

            if (!_currentUser.IsInRole(enRole.Admin))
                return ServiceResult<PagedResult<AppointmentDetailsDto>>.Forbidden("NotAllowed");

            pageNumber = pageNumber <= 0 ? 1 : pageNumber;
            pageSize = (pageSize <= 0 || pageSize > 100) ? 20 : pageSize;

            var result = await _unitOfWork.Appointments.GetPageAsync(
                pageNumber: pageNumber,
                pageSize: pageSize,
                orderBy: a => a.AppointmentId,
                selector: AppointmentDetailsProjection,
                predicate: null,
                descending: true,
                cancellationToken
            );

            return ServiceResult<PagedResult<AppointmentDetailsDto>>.Ok(result);
        }

        // ================================
        // Write Operations
        // ================================

        public async Task<ServiceResult<AppointmentDto>> CreateAsync(CreateAppointmentDto dto, CancellationToken cancellationToken = default)
        {
            ArgumentNullException.ThrowIfNull(dto);

            var validation = _validator.ValidateCreate(dto);
            if (!validation.IsValid)
                return ServiceResult<AppointmentDto>.ValidationFail(validation);

            if (!_currentUser.TryGetUserId(out int currentUserId))
                return ServiceResult<AppointmentDto>.Unauthorized("UserNotAuthenticated");

            int customerUserId;

            if (_currentUser.HasAdminOrEmployeeRole())
            {
                if (!dto.CustomerUserID.HasValue || dto.CustomerUserID.Value <= 0)
                    return ServiceResult<AppointmentDto>.ValidationError("CustomerUserIdIsRequired");

                bool customerExists = await _unitOfWork.Users.ExistsAsync(u => u.UserId == dto.CustomerUserID.Value, cancellationToken);
                if (!customerExists)
                    return ServiceResult<AppointmentDto>.NotFound("CustomerNotFound");

                customerUserId = dto.CustomerUserID.Value;
            }
            else
            {
                customerUserId = currentUserId;
            }

            var employee = await _unitOfWork.Employees.GetByIdAsync(dto.EmployeeID, cancellationToken);
            if (employee is null)
                return ServiceResult<AppointmentDto>.NotFound("EmployeeNotFound");

            var service = await _unitOfWork.Services.GetByIdAsync(dto.ServiceID, cancellationToken);
            if (service is null || !service.IsActive)
                return ServiceResult<AppointmentDto>.NotFound("ServiceNotFound");

            bool isServiceAssignedToEmployee = await _unitOfWork.EmployeeServices.ExistsAsync(
                es => es.EmployeeId == dto.EmployeeID && es.ServiceId == dto.ServiceID,
                cancellationToken);

            if (!isServiceAssignedToEmployee)
                return ServiceResult<AppointmentDto>.BusinessRule("EmployeeDoesNotProvideThisService");

            var startDate = dto.AppointmentStartDate;
            var endDate = startDate.AddMinutes(service.EstimatedDurationMinutes);

            bool hasOverlap = await _unitOfWork.Appointments.ExistsAsync(a =>
                a.EmployeeId == dto.EmployeeID &&
                a.AppointmentStatusId != (int)enAppointmentStatus.Cancelled &&
                a.AppointmentStartDate < endDate &&
                a.AppointmentEndDate > startDate,
                cancellationToken);

            if (hasOverlap)
                return ServiceResult<AppointmentDto>.BusinessRule("AppointmentTimeSlotOverlap");

            int initialStatusId = (int)enAppointmentStatus.Pending;

            var entity = new Appointment
            {
                CustomerUserId = customerUserId,
                EmployeeId = dto.EmployeeID,
                ServiceId = dto.ServiceID,
                AppointmentStartDate = startDate,
                AppointmentEndDate = endDate,
                AppointmentStatusId = initialStatusId,
                Notes = dto.Notes,
                IsDeleted = false,
                CreatedDate = DateTime.UtcNow,
                CreatedByUserId = currentUserId
            };

            await _unitOfWork.Appointments.AddAsync(entity, cancellationToken);

            try
            {
                await _unitOfWork.SaveChangesAsync(cancellationToken);
            }
            catch (DbUpdateException ex)
            {
                if (ex.InnerException is SqlException sqlEx && sqlEx.Message.Contains("Overlapping appointment"))
                {
                    _logger.LogWarning(ex, "Race condition caught by database trigger for Employee ID: {EmployeeId}", dto.EmployeeID);
                    return ServiceResult<AppointmentDto>.BusinessRule("AppointmentTimeSlotOverlap");
                }
                throw;
            }

            _logger.LogInformation("Appointment created successfully. AppointmentID: {AppointmentId} for Customer: {CustomerId} with Employee: {EmployeeId}",
                entity.AppointmentId, customerUserId, dto.EmployeeID);

            var createdDto = await _unitOfWork.Appointments.GetProjectedAsync(a => a.AppointmentId == entity.AppointmentId,
                AppointmentProjection, cancellationToken);

            return ServiceResult<AppointmentDto>.Created(createdDto!);
        }
        public async Task<ServiceResult<bool>> UpdateAsync(int appointmentId, UpdateAppointmentDto dto, CancellationToken cancellationToken = default)
        {
            ArgumentNullException.ThrowIfNull(dto);

            if (appointmentId <= 0)
                return ServiceResult<bool>.ValidationError("InvalidAppointmentId");

            var validation = _validator.ValidateUpdate(dto);
            if (!validation.IsValid)
                return ServiceResult<bool>.ValidationFail(validation);

            if (!_currentUser.TryGetUserId(out int currentUserId))
                return ServiceResult<bool>.Unauthorized("UserNotAuthenticated");

            var appointmentEntity = await _unitOfWork.Appointments.GetByIdAsync(appointmentId, cancellationToken);
            if (appointmentEntity is null)
                return ServiceResult<bool>.NotFound("AppointmentNotFound");

            var mappedDto = new AppointmentDto { CustomerUserID = appointmentEntity.CustomerUserId, EmployeeID = appointmentEntity.EmployeeId };
            if (!await AuthorizeAccessAsync(mappedDto, currentUserId, cancellationToken))
                return ServiceResult<bool>.Forbidden("NotAllowed");

            var employee = await _unitOfWork.Employees.GetByIdAsync(dto.EmployeeID, cancellationToken);
            if (employee is null)
                return ServiceResult<bool>.NotFound("EmployeeNotFound");

            var service = await _unitOfWork.Services.GetByIdAsync(dto.ServiceID, cancellationToken);
            if (service is null || !service.IsActive)
                return ServiceResult<bool>.NotFound("ServiceNotFound");

            bool isServiceAssigned = await _unitOfWork.EmployeeServices.ExistsAsync(
                es => es.EmployeeId == dto.EmployeeID && es.ServiceId == dto.ServiceID,
                cancellationToken);

            if (!isServiceAssigned)
                return ServiceResult<bool>.BusinessRule("EmployeeDoesNotProvideThisService");

            var startDate = dto.AppointmentStartDate;
            var endDate = startDate.AddMinutes(service.EstimatedDurationMinutes);

            bool hasOverlap = await _unitOfWork.Appointments.ExistsAsync(a =>
                a.AppointmentId != appointmentId &&
                a.EmployeeId == dto.EmployeeID &&
                a.AppointmentStatusId != (int)enAppointmentStatus.Cancelled &&
                a.AppointmentStartDate < endDate &&
                a.AppointmentEndDate > startDate,
                cancellationToken);

            if (hasOverlap)
                return ServiceResult<bool>.BusinessRule("AppointmentTimeSlotOverlap");

            appointmentEntity.EmployeeId = dto.EmployeeID;
            appointmentEntity.ServiceId = dto.ServiceID;
            appointmentEntity.AppointmentStartDate = startDate;
            appointmentEntity.AppointmentEndDate = endDate;
            appointmentEntity.Notes = dto.Notes;
            appointmentEntity.EditedDate = DateTime.UtcNow;
            appointmentEntity.EditedByUserId = currentUserId;

            _unitOfWork.Appointments.Update(appointmentEntity);

            try
            {
                await _unitOfWork.SaveChangesAsync(cancellationToken);
            }
            catch (DbUpdateException ex)
            {
                if (ex.InnerException is SqlException sqlEx && sqlEx.Message.Contains("Overlapping appointment"))
                {
                    _logger.LogWarning(ex, "Race condition caught by database trigger during update for Appointment ID: {AppointmentId}", appointmentId);
                    return ServiceResult<bool>.BusinessRule("AppointmentTimeSlotOverlap");
                }
                throw;
            }

            _logger.LogInformation("Appointment updated successfully. AppointmentID: {AppointmentId} by User: {UserId}", appointmentId, currentUserId);

            return ServiceResult<bool>.Ok(true);
        }
        public async Task<ServiceResult<bool>> UpdateStatusAsync(int appointmentId, UpdateAppointmentStatusDto dto, CancellationToken cancellationToken = default)
        {
            ArgumentNullException.ThrowIfNull(dto);

            if (appointmentId <= 0)
                return ServiceResult<bool>.ValidationError("InvalidAppointmentId");

            var validation = _validator.ValidateUpdateStatus(dto);
            if (!validation.IsValid)
                return ServiceResult<bool>.ValidationFail(validation);

            if (!_currentUser.TryGetUserId(out int currentUserId))
                return ServiceResult<bool>.Unauthorized("UserNotAuthenticated");

            var appointmentEntity = await _unitOfWork.Appointments.GetByIdAsync(appointmentId, cancellationToken);
            if (appointmentEntity is null)
                return ServiceResult<bool>.NotFound("AppointmentNotFound");

            enAppointmentStatus currentStatus = (enAppointmentStatus)appointmentEntity.AppointmentStatusId;
            enAppointmentStatus targetStatus = (enAppointmentStatus)dto.AppointmentStatusID;

            if (!IsValidStateTransition(currentStatus, targetStatus))
                return ServiceResult<bool>.BusinessRule("InvalidAppointmentStateTransition");

            if (_currentUser.IsInRole(enRole.Customer))
            {
                bool isOwner = appointmentEntity.CustomerUserId == currentUserId;
                bool isCancelling = dto.AppointmentStatusID == (int)enAppointmentStatus.Cancelled;

                if (!isOwner || !isCancelling)
                    return ServiceResult<bool>.Forbidden("NotAllowed");
            }
            else if (_currentUser.IsInRole(enRole.Employee))
            {
                int? employeeId = await GetEmployeeIdByUserIdAsync(currentUserId, cancellationToken);
                if (appointmentEntity.EmployeeId != employeeId)
                    return ServiceResult<bool>.Forbidden("NotAllowed");
            }

            appointmentEntity.AppointmentStatusId = dto.AppointmentStatusID;
            appointmentEntity.EditedDate = DateTime.UtcNow;
            appointmentEntity.EditedByUserId = currentUserId;

            _unitOfWork.Appointments.Update(appointmentEntity);
            await _unitOfWork.SaveChangesAsync(cancellationToken);

            _logger.LogInformation("Appointment status updated to {StatusId}. AppointmentID: {AppointmentId} by User: {UserId}",
                dto.AppointmentStatusID, appointmentId, currentUserId);

            return ServiceResult<bool>.Ok(true);
        }
        public async Task<ServiceResult<bool>> DeleteAsync(int appointmentId, CancellationToken cancellationToken = default)
        {
            if (appointmentId <= 0)
                return ServiceResult<bool>.ValidationError("InvalidAppointmentId");

            if (!_currentUser.TryGetUserId(out int currentUserId))
                return ServiceResult<bool>.Unauthorized("UserNotAuthenticated");

            if (!_currentUser.IsInRole(enRole.Admin))
                return ServiceResult<bool>.Forbidden("NotAllowed");

            var appointmentEntity = await _unitOfWork.Appointments.GetByIdAsync(appointmentId, cancellationToken);
            if (appointmentEntity is null)
                return ServiceResult<bool>.NotFound("AppointmentNotFound");

            appointmentEntity.IsDeleted = true;
            appointmentEntity.EditedDate = DateTime.UtcNow;
            appointmentEntity.EditedByUserId = currentUserId;

            _unitOfWork.Appointments.Update(appointmentEntity);
            await _unitOfWork.SaveChangesAsync(cancellationToken);

            _logger.LogInformation("Appointment soft-deleted. AppointmentID: {AppointmentId} by User: {UserId}", appointmentId, currentUserId);

            return ServiceResult<bool>.Ok(true);
        }

        // ================================
        // Helpers & Projections
        // ================================

        private bool IsValidStateTransition(enAppointmentStatus currentStatus, enAppointmentStatus targetStatus)
        {
            if (currentStatus == targetStatus)
                return true;

            return currentStatus switch
            {
                enAppointmentStatus.Pending => targetStatus is enAppointmentStatus.Confirmed
                                                             or enAppointmentStatus.Cancelled,

                enAppointmentStatus.Confirmed => targetStatus is enAppointmentStatus.Completed
                                                              or enAppointmentStatus.Cancelled
                                                              or enAppointmentStatus.NoShow,

                enAppointmentStatus.Completed => false,
                enAppointmentStatus.Cancelled => false,
                enAppointmentStatus.NoShow => false,

                _ => false
            };
        }
        private async Task<bool> AuthorizeAccessAsync(AppointmentDto appointment, int currentUserId, CancellationToken cancellationToken)
        {
            if (_currentUser.IsInRole(enRole.Admin))
                return true;

            if (_currentUser.IsInRole(enRole.Employee))
            {
                int? employeeId = await GetEmployeeIdByUserIdAsync(currentUserId, cancellationToken);
                return appointment.EmployeeID == employeeId;
            }

            return appointment.CustomerUserID == currentUserId;
        }
        private async Task<int?> GetEmployeeIdByUserIdAsync(int userId, CancellationToken cancellationToken)
        {
            return await _unitOfWork.Employees.GetProjectedAsync(e => e.Person.User != null && e.Person.User.UserId == userId,
            e => (int?)e.EmployeeId, cancellationToken);
        }

        private static readonly Expression<Func<Appointment, AppointmentDto>> AppointmentProjection = a => new AppointmentDto
        {
            AppointmentID = a.AppointmentId,
            CustomerUserID = a.CustomerUserId,
            CustomerName = Util.FormatFullName(a.CustomerUser.Person.FirstName, a.CustomerUser.Person.SecondName, a.CustomerUser.Person.ThirdName, a.CustomerUser.Person.LastName),
            EmployeeID = a.EmployeeId,
            EmployeeName = Util.FormatFullName(a.Employee.Person.FirstName, a.Employee.Person.SecondName, a.Employee.Person.ThirdName, a.Employee.Person.LastName),
            ServiceID = a.ServiceId,
            ServiceName = a.Service.ServiceName,
            AppointmentStartDate = a.AppointmentStartDate,
            AppointmentEndDate = a.AppointmentEndDate,
            AppointmentStatusID = a.AppointmentStatusId,
            AppointmentStatusName = a.AppointmentStatus.StatusName,
            Notes = a.Notes
        };

        private static readonly Expression<Func<Appointment, AppointmentDetailsDto>> AppointmentDetailsProjection = a => new AppointmentDetailsDto
        {
            AppointmentID = a.AppointmentId,
            CustomerUserID = a.CustomerUserId,
            CustomerName = Util.FormatFullName(a.CustomerUser.Person.FirstName, a.CustomerUser.Person.SecondName, a.CustomerUser.Person.ThirdName, a.CustomerUser.Person.LastName),
            EmployeeID = a.EmployeeId,
            EmployeeName = Util.FormatFullName(a.Employee.Person.FirstName, a.Employee.Person.SecondName, a.Employee.Person.ThirdName, a.Employee.Person.LastName),
            ServiceID = a.ServiceId,
            ServiceName = a.Service.ServiceName,
            AppointmentStartDate = a.AppointmentStartDate,
            AppointmentEndDate = a.AppointmentEndDate,
            AppointmentStatusID = a.AppointmentStatusId,
            AppointmentStatusName = a.AppointmentStatus.StatusName,
            Notes = a.Notes,
            CreatedDate = a.CreatedDate,
            CreatedByUserID = a.CreatedByUserId,
            EditedDate = a.EditedDate,
            EditedByUserID = a.EditedByUserId
        };
    }
}