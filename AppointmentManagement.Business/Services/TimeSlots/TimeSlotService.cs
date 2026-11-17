using AppointmentManagement.Business.Common.CurrentUser;
using AppointmentManagement.Business.Common.Helpers;
using AppointmentManagement.Business.Common.Pagination;
using AppointmentManagement.Business.Common.Results;
using AppointmentManagement.Business.DTOs.TimeSlots;
using AppointmentManagement.Business.Interfaces.Services;
using AppointmentManagement.Business.Interfaces.UnitOfWork;
using AppointmentManagement.Domain.Entities;
using AppointmentManagement.Domain.Enums;
using Microsoft.Extensions.Logging;
using System.Linq.Expressions;

namespace AppointmentManagement.Business.Services.TimeSlots
{
    public class TimeSlotService : ITimeSlotService
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly ICurrentUserService _currentUser;
        private readonly ILogger<TimeSlotService> _logger;
        private readonly TimeSlotValidator _validator;

        public TimeSlotService(
            IUnitOfWork unitOfWork,
            ICurrentUserService currentUser,
            ILogger<TimeSlotService> logger,
            TimeSlotValidator validator)
        {
            _unitOfWork = unitOfWork;
            _currentUser = currentUser;
            _logger = logger;
            _validator = validator;
        }

        // ================================
        // Read Operations
        // ================================

        public async Task<ServiceResult<TimeSlotDto>> GetByIdAsync(int id, CancellationToken cancellationToken = default)
        {
            if (id <= 0)
                return ServiceResult<TimeSlotDto>.ValidationError("InvalidTimeSlotId");

            if (!_currentUser.TryGetUserId(out int currentUserId))
                return ServiceResult<TimeSlotDto>.Unauthorized("UserNotAuthenticated");

            var slot = await _unitOfWork.TimeSlots.GetProjectedAsync(ts => ts.TimeSlotId == id, TimeSlotProjection, cancellationToken);
            if (slot is null)
                return ServiceResult<TimeSlotDto>.NotFound("TimeSlotNotFound");

            if (!_currentUser.IsInRole(enRole.Admin))
            {
                int? empPersonId = await _unitOfWork.Employees.GetProjectedAsync(e => e.EmployeeId == slot.EmployeeID,
                    e => e.PersonId, cancellationToken);

                int? userPersonId = await _unitOfWork.Users.GetProjectedAsync(u => u.UserId == currentUserId,
                    u => u.PersonId, cancellationToken);

                if (!empPersonId.HasValue || !userPersonId.HasValue || empPersonId != userPersonId)
                    return ServiceResult<TimeSlotDto>.Forbidden("NotAllowed");
            }

            return ServiceResult<TimeSlotDto>.Ok(slot);
        }
        public async Task<ServiceResult<PagedResult<TimeSlotDto>>> GetPageAsync(int pageNumber = 1, int pageSize = 20, CancellationToken cancellationToken = default)
        {
            if (!_currentUser.TryGetUserId(out _))
                return ServiceResult<PagedResult<TimeSlotDto>>.Unauthorized("UserNotAuthenticated");

            if (!_currentUser.IsInRole(enRole.Admin))
                return ServiceResult<PagedResult<TimeSlotDto>>.Forbidden("NotAllowed");

            pageNumber = pageNumber <= 0 ? 1 : pageNumber;
            pageSize = (pageSize <= 0 || pageSize > 100) ? 20 : pageSize;

            var result = await _unitOfWork.TimeSlots.GetPageAsync(
                pageNumber: pageNumber,
                pageSize: pageSize,
                orderBy: ts => ts.TimeSlotId,
                selector: TimeSlotProjection,
                predicate: null,
                descending: true,
                cancellationToken
            );

            return ServiceResult<PagedResult<TimeSlotDto>>.Ok(result);
        }
        public async Task<ServiceResult<IEnumerable<TimeSlotDto>>> GetByEmployeeAndDateAsync(int employeeId, DateOnly date, CancellationToken cancellationToken = default)
        {
            if (employeeId <= 0)
                return ServiceResult<IEnumerable<TimeSlotDto>>.ValidationError("InvalidEmployeeId");

            if (!_currentUser.TryGetUserId(out _))
                return ServiceResult<IEnumerable<TimeSlotDto>>.Unauthorized("UserNotAuthenticated");

            var currentDate = DateOnly.FromDateTime(DateTime.UtcNow);
            var currentTime = TimeOnly.FromDateTime(DateTime.UtcNow);

            var slots = await _unitOfWork.TimeSlots.GetProjectedListAsync(
                ts => ts.EmployeeId == employeeId && ts.SlotDate == date &&
                (ts.SlotDate > currentDate || (ts.SlotDate == currentDate && ts.StartTime > currentTime)),
                TimeSlotProjection,
                cancellationToken
            );

            return ServiceResult<IEnumerable<TimeSlotDto>>.Ok(slots ?? new List<TimeSlotDto>());
        }

        // ================================
        // Write Operations
        // ================================

        public async Task<ServiceResult<TimeSlotDto>> CreateAsync(CreateTimeSlotDto dto, CancellationToken cancellationToken = default)
        {
            ArgumentNullException.ThrowIfNull(dto);

            var validation = _validator.ValidateCreate(dto);
            if (!validation.IsValid)
                return ServiceResult<TimeSlotDto>.ValidationFail(validation);

            if (!_currentUser.TryGetUserId(out int currentUserId))
                return ServiceResult<TimeSlotDto>.Unauthorized("UserNotAuthenticated");

            if (!_currentUser.IsInRole(enRole.Admin))
                return ServiceResult<TimeSlotDto>.Forbidden("NotAllowed");

            var employee = await _unitOfWork.Employees.GetByIdAsync(dto.EmployeeID, cancellationToken);
            if (employee is null || employee.IsDeleted)
                return ServiceResult<TimeSlotDto>.NotFound("EmployeeNotFound");

            bool hasOverlap = await _unitOfWork.TimeSlots.ExistsAsync(ts =>
                ts.EmployeeId == dto.EmployeeID &&
                ts.SlotDate == dto.SlotDate &&
                dto.StartTime < ts.EndTime &&
                dto.EndTime > ts.StartTime,
                cancellationToken);

            if (hasOverlap)
                return ServiceResult<TimeSlotDto>.BusinessRule("TimeSlotOverlapDetected");

            var entity = new TimeSlot
            {
                EmployeeId = dto.EmployeeID,
                SlotDate = dto.SlotDate,
                StartTime = dto.StartTime,
                EndTime = dto.EndTime,
                IsAvailable = dto.IsAvailable
            };

            await _unitOfWork.TimeSlots.AddAsync(entity, cancellationToken);
            await _unitOfWork.SaveChangesAsync(cancellationToken);

            _logger.LogInformation("TimeSlot created successfully. TimeSlotId: {TimeSlotId} for EmployeeId: {EmployeeId} by User: {UserId}",
                entity.TimeSlotId, entity.EmployeeId, currentUserId);

            var createdDto = await _unitOfWork.TimeSlots.GetProjectedAsync(ts => ts.TimeSlotId == entity.TimeSlotId, TimeSlotProjection, cancellationToken);
            return ServiceResult<TimeSlotDto>.Created(createdDto!);
        }
        public async Task<ServiceResult<bool>> UpdateAsync(int timeSlotId, UpdateTimeSlotDto dto, CancellationToken cancellationToken = default)
        {
            ArgumentNullException.ThrowIfNull(dto);

            if (timeSlotId <= 0)
                return ServiceResult<bool>.ValidationError("InvalidTimeSlotId");

            var validation = _validator.ValidateUpdate(dto);
            if (!validation.IsValid)
                return ServiceResult<bool>.ValidationFail(validation);

            if (!_currentUser.TryGetUserId(out int currentUserId))
                return ServiceResult<bool>.Unauthorized("UserNotAuthenticated");

            var slotEntity = await _unitOfWork.TimeSlots.GetByIdAsync(timeSlotId, cancellationToken);
            if (slotEntity is null)
                return ServiceResult<bool>.NotFound("TimeSlotNotFound");

            if (!_currentUser.IsInRole(enRole.Admin))
            {
                int? empPersonId = await _unitOfWork.Employees.GetProjectedAsync(e => e.EmployeeId == slotEntity.EmployeeId,
                    e => e.PersonId, cancellationToken);

                int? userPersonId = await _unitOfWork.Users.GetProjectedAsync(u => u.UserId == currentUserId,
                    u => u.PersonId, cancellationToken);

                if (!empPersonId.HasValue || !userPersonId.HasValue || empPersonId != userPersonId)
                    return ServiceResult<bool>.Forbidden("NotAllowed");
            }

            bool hasOverlap = await _unitOfWork.TimeSlots.ExistsAsync(ts =>
                ts.TimeSlotId != timeSlotId &&
                ts.EmployeeId == slotEntity.EmployeeId &&
                ts.SlotDate == dto.SlotDate &&
                dto.StartTime < ts.EndTime &&
                dto.EndTime > ts.StartTime,
                cancellationToken);

            if (hasOverlap)
                return ServiceResult<bool>.BusinessRule("TimeSlotOverlapDetected");

            slotEntity.SlotDate = dto.SlotDate;
            slotEntity.StartTime = dto.StartTime;
            slotEntity.EndTime = dto.EndTime;
            slotEntity.IsAvailable = dto.IsAvailable;

            _unitOfWork.TimeSlots.Update(slotEntity);
            await _unitOfWork.SaveChangesAsync(cancellationToken);

            _logger.LogInformation("TimeSlot updated successfully. TimeSlotId: {TimeSlotId} by User: {UserId}", timeSlotId, currentUserId);

            return ServiceResult<bool>.Ok(true);
        }
        public async Task<ServiceResult<bool>> ToggleAvailabilityAsync(int timeSlotId, CancellationToken cancellationToken = default)
        {
            if (timeSlotId <= 0)
                return ServiceResult<bool>.ValidationError("InvalidTimeSlotId");

            if (!_currentUser.TryGetUserId(out int currentUserId))
                return ServiceResult<bool>.Unauthorized("UserNotAuthenticated");

            var slotEntity = await _unitOfWork.TimeSlots.GetByIdAsync(timeSlotId, cancellationToken);
            if (slotEntity is null)
                return ServiceResult<bool>.NotFound("TimeSlotNotFound");

            if (!_currentUser.IsInRole(enRole.Admin))
            {
                int? empPersonId = await _unitOfWork.Employees.GetProjectedAsync(e => e.EmployeeId == slotEntity.EmployeeId,
                   e => e.PersonId, cancellationToken);

                int? userPersonId = await _unitOfWork.Users.GetProjectedAsync(u => u.UserId == currentUserId,
                    u => u.PersonId, cancellationToken);

                if (!empPersonId.HasValue || !userPersonId.HasValue || empPersonId != userPersonId)
                    return ServiceResult<bool>.Forbidden("NotAllowed");
            }

            slotEntity.IsAvailable = !slotEntity.IsAvailable;

            _unitOfWork.TimeSlots.Update(slotEntity);
            await _unitOfWork.SaveChangesAsync(cancellationToken);

            _logger.LogInformation("TimeSlot availability toggled. TimeSlotId: {TimeSlotId}, NewStatus: {IsAvailable}", timeSlotId, slotEntity.IsAvailable);

            return ServiceResult<bool>.Ok(true);
        }
        public async Task<ServiceResult<bool>> DeleteAsync(int timeSlotId, CancellationToken cancellationToken = default)
        {
            if (timeSlotId <= 0)
                return ServiceResult<bool>.ValidationError("InvalidTimeSlotId");

            if (!_currentUser.TryGetUserId(out _))
                return ServiceResult<bool>.Unauthorized("UserNotAuthenticated");

            if (!_currentUser.IsInRole(enRole.Admin))
                return ServiceResult<bool>.Forbidden("NotAllowed");

            var slotEntity = await _unitOfWork.TimeSlots.GetByIdAsync(timeSlotId, cancellationToken);
            if (slotEntity is null)
                return ServiceResult<bool>.NotFound("TimeSlotNotFound");

            _unitOfWork.TimeSlots.Remove(slotEntity);
            await _unitOfWork.SaveChangesAsync(cancellationToken);

            _logger.LogInformation("TimeSlot deleted successfully. TimeSlotId: {TimeSlotId}", timeSlotId);

            return ServiceResult<bool>.Ok(true);
        }

        // ================================
        // Projections
        // ================================

        private static readonly Expression<Func<TimeSlot, TimeSlotDto>> TimeSlotProjection = ts => new TimeSlotDto
        {
            TimeSlotID = ts.TimeSlotId,
            EmployeeID = ts.EmployeeId,
            EmployeeName = Util.FormatFullName(ts.Employee.Person.FirstName, ts.Employee.Person.SecondName,
                ts.Employee.Person.ThirdName, ts.Employee.Person.LastName),
            SlotDate = ts.SlotDate,
            StartTime = ts.StartTime,
            EndTime = ts.EndTime,
            IsAvailable = ts.IsAvailable
        };
    }
}