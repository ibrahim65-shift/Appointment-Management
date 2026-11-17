using AppointmentManagement.Business.Common.CurrentUser;
using AppointmentManagement.Business.Common.Helpers;
using AppointmentManagement.Business.Common.Pagination;
using AppointmentManagement.Business.Common.Results;
using AppointmentManagement.Business.DTOs.Payments;
using AppointmentManagement.Business.Interfaces.Services;
using AppointmentManagement.Business.Interfaces.UnitOfWork;
using AppointmentManagement.Domain.Entities;
using AppointmentManagement.Domain.Enums;
using Microsoft.Extensions.Logging;
using System.Linq.Expressions;

namespace AppointmentManagement.Business.Services.Payments
{
    public class PaymentService : IPaymentService
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly ICurrentUserService _currentUser;
        private readonly ILogger<PaymentService> _logger;
        private readonly PaymentValidator _validator;

        public PaymentService(
            IUnitOfWork unitOfWork,
            ICurrentUserService currentUser,
            ILogger<PaymentService> logger,
            PaymentValidator validator)
        {
            _unitOfWork = unitOfWork;
            _currentUser = currentUser;
            _logger = logger;
            _validator = validator;
        }

        // ================================
        // Read Operations
        // ================================

        public async Task<ServiceResult<PaymentDto>> GetByIdAsync(int id, CancellationToken cancellationToken = default)
        {
            if (id <= 0)
                return ServiceResult<PaymentDto>.ValidationError("InvalidPaymentId");

            if (!_currentUser.TryGetUserId(out int currentUserId))
                return ServiceResult<PaymentDto>.Unauthorized("UserNotAuthenticated");

            var payment = await _unitOfWork.Payments.GetProjectedAsync(p => p.PaymentId == id, PaymentProjection, cancellationToken);
            if (payment is null)
                return ServiceResult<PaymentDto>.NotFound("PaymentNotFound");

            if (!await AuthorizePaymentAccessAsync(payment.AppointmentID, currentUserId, cancellationToken))
                return ServiceResult<PaymentDto>.Forbidden("NotAllowed");

            return ServiceResult<PaymentDto>.Ok(payment);
        }
        public async Task<ServiceResult<PaymentDto>> GetByAppointmentIdAsync(int appointmentId, CancellationToken cancellationToken = default)
        {
            if (appointmentId <= 0)
                return ServiceResult<PaymentDto>.ValidationError("InvalidAppointmentId");

            if (!_currentUser.TryGetUserId(out int currentUserId))
                return ServiceResult<PaymentDto>.Unauthorized("UserNotAuthenticated");

            if (!await AuthorizePaymentAccessAsync(appointmentId, currentUserId, cancellationToken))
                return ServiceResult<PaymentDto>.Forbidden("NotAllowed");

            var payment = await _unitOfWork.Payments.GetProjectedAsync(p => p.AppointmentId == appointmentId, PaymentProjection, cancellationToken);
            if (payment is null)
                return ServiceResult<PaymentDto>.NotFound("PaymentNotFound");

            return ServiceResult<PaymentDto>.Ok(payment);
        }
        public async Task<ServiceResult<PaymentDetailsDto>> GetDetailsByIdAsync(int id, CancellationToken cancellationToken = default)
        {
            if (id <= 0)
                return ServiceResult<PaymentDetailsDto>.ValidationError("InvalidPaymentId");

            if (!_currentUser.TryGetUserId(out int currentUserId))
                return ServiceResult<PaymentDetailsDto>.Unauthorized("UserNotAuthenticated");

            var payment = await _unitOfWork.Payments.GetProjectedAsync(p => p.PaymentId == id, PaymentDetailsProjection, cancellationToken);
            if (payment is null)
                return ServiceResult<PaymentDetailsDto>.NotFound("PaymentNotFound");

            if (!_currentUser.IsInRole(enRole.Admin))
                return ServiceResult<PaymentDetailsDto>.Forbidden("NotAllowed");

            return ServiceResult<PaymentDetailsDto>.Ok(payment);
        }
        public async Task<ServiceResult<PaymentDetailsDto>> GetDetailsByAppointmentIdAsync(int appointmentId, CancellationToken cancellationToken = default)
        {

            if (appointmentId <= 0)
                return ServiceResult<PaymentDetailsDto>.ValidationError("InvalidAppointmentId");

            if (!_currentUser.TryGetUserId(out int currentUserId))
                return ServiceResult<PaymentDetailsDto>.Unauthorized("UserNotAuthenticated");

            if (!_currentUser.IsInRole(enRole.Admin))
                return ServiceResult<PaymentDetailsDto>.Forbidden("NotAllowed");

            var payment = await _unitOfWork.Payments.GetProjectedAsync(p => p.AppointmentId == appointmentId,
                PaymentDetailsProjection, cancellationToken);

            if (payment is null)
                return ServiceResult<PaymentDetailsDto>.NotFound("PaymentNotFound");

            return ServiceResult<PaymentDetailsDto>.Ok(payment);
        }
        public async Task<ServiceResult<PagedResult<PaymentDetailsDto>>> GetPageAsync(int pageNumber = 1, int pageSize = 20, CancellationToken cancellationToken = default)
        {
            if (!_currentUser.TryGetUserId(out _))
                return ServiceResult<PagedResult<PaymentDetailsDto>>.Unauthorized("UserNotAuthenticated");

            if (!_currentUser.IsInRole(enRole.Admin))
                return ServiceResult<PagedResult<PaymentDetailsDto>>.Forbidden("NotAllowed");

            pageNumber = pageNumber <= 0 ? 1 : pageNumber;
            pageSize = (pageSize <= 0 || pageSize > 100) ? 20 : pageSize;

            var result = await _unitOfWork.Payments.GetPageAsync(
                pageNumber: pageNumber,
                pageSize: pageSize,
                orderBy: p => p.PaymentId,
                selector: PaymentDetailsProjection,
                predicate: null,
                descending: true,
                cancellationToken
            );

            return ServiceResult<PagedResult<PaymentDetailsDto>>.Ok(result);
        }

        // ================================
        // Write Operations
        // ================================

        public async Task<ServiceResult<PaymentDto>> CreateAsync(CreatePaymentDto dto, CancellationToken cancellationToken = default)
        {
            ArgumentNullException.ThrowIfNull(dto);

            var validation = _validator.ValidateCreate(dto);
            if (!validation.IsValid)
                return ServiceResult<PaymentDto>.ValidationFail(validation);

            if (!_currentUser.TryGetUserId(out int currentUserId))
                return ServiceResult<PaymentDto>.Unauthorized("UserNotAuthenticated");

            bool isAdminOrEmployee = _currentUser.IsInRole(enRole.Admin) || _currentUser.IsInRole(enRole.Employee);

            var appointment = await _unitOfWork.Appointments.GetProjectedAsync(
                a => a.AppointmentId == dto.AppointmentID && (isAdminOrEmployee || a.CustomerUser.UserId == currentUserId),
                a => new { a.AppointmentId, a.Service.Price },
                cancellationToken);

            if (appointment is null)
                return ServiceResult<PaymentDto>.NotFound("AppointmentNotFound");

            bool paymentExists = await _unitOfWork.Payments.ExistsAsync(p => p.AppointmentId == dto.AppointmentID, cancellationToken);
            if (paymentExists)
                return ServiceResult<PaymentDto>.BusinessRule("PaymentAlreadyExistsForThisAppointment");

            bool methodExists = await _unitOfWork.PaymentMethods.ExistsAsync(pm => pm.PaymentMethodId == dto.PaymentMethodID, cancellationToken);
            if (!methodExists)
                return ServiceResult<PaymentDto>.NotFound("PaymentMethodNotFound");

            int initialStatusId = (int)enPaymentStatus.Pending;

            var entity = new Payment
            {
                AppointmentId = dto.AppointmentID,
                Amount = appointment.Price,
                PaymentMethodId = dto.PaymentMethodID,
                PaymentStatusId = initialStatusId,
                PaymentDate = dto.PaymentDate,
                CreatedDate = DateTime.UtcNow,
                CreatedByUserId = currentUserId
            };

            await _unitOfWork.Payments.AddAsync(entity, cancellationToken);
            await _unitOfWork.SaveChangesAsync(cancellationToken);

            _logger.LogInformation("Payment created successfully. PaymentID: {PaymentId} for AppointmentID: {AppointmentId} by User: {UserId}",
                entity.PaymentId, entity.AppointmentId, currentUserId);

            var createdDto = await _unitOfWork.Payments.GetProjectedAsync(p => p.PaymentId == entity.PaymentId, PaymentProjection, cancellationToken);
            return ServiceResult<PaymentDto>.Created(createdDto!);
        }
        public async Task<ServiceResult<bool>> UpdateAsync(int paymentId, UpdatePaymentDto dto, CancellationToken cancellationToken = default)
        {
            ArgumentNullException.ThrowIfNull(dto);

            if (paymentId <= 0)
                return ServiceResult<bool>.ValidationError("InvalidPaymentId");

            var validation = _validator.ValidateUpdate(dto);
            if (!validation.IsValid)
                return ServiceResult<bool>.ValidationFail(validation);

            if (!_currentUser.TryGetUserId(out int currentUserId))
                return ServiceResult<bool>.Unauthorized("UserNotAuthenticated");

            if (!_currentUser.IsInRole(enRole.Admin))
                return ServiceResult<bool>.Forbidden("NotAllowed");

            var paymentEntity = await _unitOfWork.Payments.GetByIdAsync(paymentId, cancellationToken);
            if (paymentEntity is null)
                return ServiceResult<bool>.NotFound("PaymentNotFound");

            paymentEntity.Amount = dto.Amount;
            paymentEntity.PaymentMethodId = dto.PaymentMethodID;
            paymentEntity.EditedDate = DateTime.UtcNow;
            paymentEntity.EditedByUserId = currentUserId;

            _unitOfWork.Payments.Update(paymentEntity);
            await _unitOfWork.SaveChangesAsync(cancellationToken);

            _logger.LogInformation("Payment updated successfully. PaymentID: {PaymentId} by User: {UserId}", paymentId, currentUserId);

            return ServiceResult<bool>.Ok(true);
        }
        public async Task<ServiceResult<bool>> UpdateStatusAsync(int paymentId, UpdatePaymentStatusDto dto, CancellationToken cancellationToken = default)
        {
            ArgumentNullException.ThrowIfNull(dto);

            if (paymentId <= 0)
                return ServiceResult<bool>.ValidationError("InvalidPaymentId");

            var validation = _validator.ValidateUpdateStatus(dto);
            if (!validation.IsValid)
                return ServiceResult<bool>.ValidationFail(validation);

            if (!_currentUser.TryGetUserId(out int currentUserId))
                return ServiceResult<bool>.Unauthorized("UserNotAuthenticated");

            if (!_currentUser.IsInRole(enRole.Admin) && !_currentUser.IsInRole(enRole.Employee))
                return ServiceResult<bool>.Forbidden("NotAllowed");

            var paymentEntity = await _unitOfWork.Payments.GetByIdAsync(paymentId, cancellationToken);
            if (paymentEntity is null)
                return ServiceResult<bool>.NotFound("PaymentNotFound");

            var currentStatus = (enPaymentStatus)paymentEntity.PaymentStatusId;
            var targetStatus = (enPaymentStatus)dto.PaymentStatusID;

            if (!IsValidStateTransition(currentStatus, targetStatus))
            {
                _logger.LogWarning("Invalid payment state transition attempted from {CurrentStatus} to {TargetStatus} for PaymentID: {PaymentId}",
                    currentStatus, targetStatus, paymentId);
                return ServiceResult<bool>.BusinessRule("InvalidPaymentStateTransition");
            }

            paymentEntity.PaymentStatusId = dto.PaymentStatusID;
            paymentEntity.EditedDate = DateTime.UtcNow;
            paymentEntity.EditedByUserId = currentUserId;

            _unitOfWork.Payments.Update(paymentEntity);
            await _unitOfWork.SaveChangesAsync(cancellationToken);

            _logger.LogInformation("Payment status updated successfully. PaymentID: {PaymentId} by User: {UserId}", paymentId, currentUserId);

            return ServiceResult<bool>.Ok(true);
        }

        // ================================
        // Projections & Helpers
        // ================================
        private bool IsValidStateTransition(enPaymentStatus currentStatus, enPaymentStatus targetStatus)
        {
            if (currentStatus == targetStatus)
                return true;

            return currentStatus switch
            {
                enPaymentStatus.Pending => targetStatus is enPaymentStatus.Paid
                                                       or enPaymentStatus.Failed
                                                       or enPaymentStatus.Cancelled,

                enPaymentStatus.Paid => targetStatus is enPaymentStatus.Refunded,

                enPaymentStatus.Failed => targetStatus is enPaymentStatus.Pending
                                                       or enPaymentStatus.Cancelled,

                enPaymentStatus.Refunded => false, 
                enPaymentStatus.Cancelled => false, 

                _ => false
            };
        }
        private async Task<bool> AuthorizePaymentAccessAsync(int appointmentId, int currentUserId, CancellationToken cancellationToken)
        {
            if (_currentUser.IsInRole(enRole.Admin) || _currentUser.IsInRole(enRole.Employee))
                return true;

            return await _unitOfWork.Appointments.ExistsAsync(
                a => a.AppointmentId == appointmentId && a.CustomerUser.UserId == currentUserId,
                cancellationToken);
        }

        private static readonly Expression<Func<Payment, PaymentDto>> PaymentProjection = p => new PaymentDto
        {
            PaymentID = p.PaymentId,
            AppointmentID = p.AppointmentId,
            Amount = p.Amount,
            PaymentMethodName = p.PaymentMethod.Method,
            PaymentStatusName = p.PaymentStatus.StatusName,
            PaymentDate = p.PaymentDate
        };

        private static readonly Expression<Func<Payment, PaymentDetailsDto>> PaymentDetailsProjection = p => new PaymentDetailsDto
        {
            PaymentID = p.PaymentId,
            AppointmentID = p.AppointmentId,
            Amount = p.Amount,
            PaymentMethodName = p.PaymentMethod.Method,
            PaymentStatusName = p.PaymentStatus.StatusName,
            PaymentDate = p.PaymentDate,
            CreatedDate = p.CreatedDate,
            CreatedByUserID = p.CreatedByUserId,
            EditedDate = p.EditedDate,
            EditedByUserID = p.EditedByUserId
        };
    }
}