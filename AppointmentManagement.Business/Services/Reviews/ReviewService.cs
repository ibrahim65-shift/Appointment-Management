using AppointmentManagement.Business.Common.CurrentUser;
using AppointmentManagement.Business.Common.Helpers;
using AppointmentManagement.Business.Common.Pagination;
using AppointmentManagement.Business.Common.Results;
using AppointmentManagement.Business.DTOs.Reviews;
using AppointmentManagement.Business.Interfaces.Services;
using AppointmentManagement.Business.Interfaces.UnitOfWork;
using AppointmentManagement.Domain.Entities;
using AppointmentManagement.Domain.Enums;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using System.Linq.Expressions;

namespace AppointmentManagement.Business.Services.Reviews
{
    public class ReviewService : IReviewService
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly ICurrentUserService _currentUser;
        private readonly ILogger<ReviewService> _logger;
        private readonly ReviewValidator _validator;

        public ReviewService(
            IUnitOfWork unitOfWork,
            ICurrentUserService currentUser,
            ILogger<ReviewService> logger,
            ReviewValidator validator)
        {
            _unitOfWork = unitOfWork;
            _currentUser = currentUser;
            _logger = logger;
            _validator = validator;
        }

        // ================================
        // Read Operations
        // ================================

        public async Task<ServiceResult<ReviewDto>> GetByIdAsync(int id, CancellationToken cancellationToken = default)
        {
            if (id <= 0)
                return ServiceResult<ReviewDto>.ValidationError("InvalidReviewId");

            var review = await _unitOfWork.Reviews.GetProjectedAsync(r => r.ReviewId == id, ReviewProjection, cancellationToken);
            if (review is null)
                return ServiceResult<ReviewDto>.NotFound("ReviewNotFound");

            return ServiceResult<ReviewDto>.Ok(review);
        }
        public async Task<ServiceResult<ReviewDto>> GetByAppointmentIdAsync(int appointmentId, CancellationToken cancellationToken = default)
        {
            if (appointmentId <= 0)
                return ServiceResult<ReviewDto>.ValidationError("InvalidAppointmentId");

            var review = await _unitOfWork.Reviews.GetProjectedAsync(r => r.AppointmentId == appointmentId, ReviewProjection, cancellationToken);
            if (review is null)
                return ServiceResult<ReviewDto>.NotFound("ReviewNotFound");

            return ServiceResult<ReviewDto>.Ok(review);
        }
        public async Task<ServiceResult<PagedResult<ReviewDto>>> GetPageAsync(int pageNumber = 1, int pageSize = 20, CancellationToken cancellationToken = default)
        {
            pageNumber = pageNumber <= 0 ? 1 : pageNumber;
            pageSize = (pageSize <= 0 || pageSize > 100) ? 20 : pageSize;

            var result = await _unitOfWork.Reviews.GetPageAsync(
                pageNumber: pageNumber,
                pageSize: pageSize,
                orderBy: r => r.ReviewId,
                selector: ReviewProjection,
                predicate: null,
                descending: true,
                cancellationToken
            );

            return ServiceResult<PagedResult<ReviewDto>>.Ok(result);
        }

        // ================================
        // Write Operations
        // ================================

        public async Task<ServiceResult<ReviewDto>> CreateAsync(CreateReviewDto dto, CancellationToken cancellationToken = default)
        {
            ArgumentNullException.ThrowIfNull(dto);

            var validation = _validator.ValidateCreate(dto);
            if (!validation.IsValid)
                return ServiceResult<ReviewDto>.ValidationFail(validation);

            if (!_currentUser.TryGetUserId(out int currentUserId))
                return ServiceResult<ReviewDto>.Unauthorized("UserNotAuthenticated");

            if (_currentUser.IsInRole(enRole.Admin) || _currentUser.IsInRole(enRole.Employee))
                return ServiceResult<ReviewDto>.Forbidden("OnlyCustomersCanCreateReviews");

            var appointment = await _unitOfWork.Appointments.GetByIdAsync(dto.AppointmentID, cancellationToken);
            if (appointment is null)
                return ServiceResult<ReviewDto>.NotFound("AppointmentNotFound");

            if (appointment.CustomerUserId != currentUserId)
                return ServiceResult<ReviewDto>.Forbidden("NotAllowedToReviewThisAppointment");

            if (appointment.AppointmentStatusId != (int)enAppointmentStatus.Completed)
                return ServiceResult<ReviewDto>.BusinessRule("CanOnlyReviewCompletedAppointments");

            var entity = new Review
            {
                AppointmentId = dto.AppointmentID,
                Rating = dto.Rating,
                Comment = dto.Comment,
                CreatedDate = DateTime.UtcNow,
                CreatedByUserId = currentUserId
            };

            await _unitOfWork.Reviews.AddAsync(entity, cancellationToken);

            try
            {
                await _unitOfWork.SaveChangesAsync(cancellationToken);
            }
            catch (DbUpdateException ex)
            {
                if (ex.InnerException is SqlException sqlEx && (sqlEx.Number == 2627 || sqlEx.Number == 2601))
                {
                    _logger.LogWarning(ex, "Duplicate review attempt for Appointment ID: {AppointmentId}", dto.AppointmentID);
                    return ServiceResult<ReviewDto>.BusinessRule("AppointmentAlreadyReviewed");
                }
                throw;
            }

            _logger.LogInformation("Review created successfully. ReviewID: {ReviewId} for Appointment ID: {AppointmentId}",
                entity.ReviewId, dto.AppointmentID);

            var createdDto = await _unitOfWork.Reviews.GetProjectedAsync(r => r.ReviewId == entity.ReviewId, ReviewProjection, cancellationToken);

            return ServiceResult<ReviewDto>.Created(createdDto!);
        }
        public async Task<ServiceResult<bool>> UpdateAsync(int reviewId, UpdateReviewDto dto, CancellationToken cancellationToken = default)
        {
            ArgumentNullException.ThrowIfNull(dto);

            if (reviewId <= 0)
                return ServiceResult<bool>.ValidationError("InvalidReviewId");

            var validation = _validator.ValidateUpdate(dto);
            if (!validation.IsValid)
                return ServiceResult<bool>.ValidationFail(validation);

            if (!_currentUser.TryGetUserId(out int currentUserId))
                return ServiceResult<bool>.Unauthorized("UserNotAuthenticated");

            var reviewEntity = await _unitOfWork.Reviews.GetByIdAsync(reviewId, cancellationToken);
            if (reviewEntity is null)
                return ServiceResult<bool>.NotFound("ReviewNotFound");

            if (reviewEntity.CreatedByUserId != currentUserId)
                return ServiceResult<bool>.Forbidden("NotAllowedToUpdateThisReview");

            reviewEntity.Rating = dto.Rating;
            reviewEntity.Comment = dto.Comment;
            reviewEntity.EditedDate = DateTime.UtcNow;
            reviewEntity.EditedByUserId = currentUserId;

            _unitOfWork.Reviews.Update(reviewEntity);
            await _unitOfWork.SaveChangesAsync(cancellationToken);

            _logger.LogInformation("Review updated successfully. ReviewID: {ReviewId} by Customer: {UserId}", reviewId, currentUserId);

            return ServiceResult<bool>.Ok(true);
        }
        public async Task<ServiceResult<bool>> DeleteAsync(int reviewId, CancellationToken cancellationToken = default)
        {
            if (reviewId <= 0)
                return ServiceResult<bool>.ValidationError("InvalidReviewId");

            if (!_currentUser.TryGetUserId(out int currentUserId))
                return ServiceResult<bool>.Unauthorized("UserNotAuthenticated");

            var reviewEntity = await _unitOfWork.Reviews.GetByIdAsync(reviewId, cancellationToken);
            if (reviewEntity is null)
                return ServiceResult<bool>.NotFound("ReviewNotFound");

            if (reviewEntity.CreatedByUserId != currentUserId && !_currentUser.IsInRole(enRole.Admin))
                return ServiceResult<bool>.Forbidden("NotAllowed");

            _unitOfWork.Reviews.Remove(reviewEntity);
            await _unitOfWork.SaveChangesAsync(cancellationToken);

            _logger.LogInformation("Review deleted successfully. ReviewID: {ReviewId} by User: {UserId}", reviewId, currentUserId);

            return ServiceResult<bool>.Ok(true);
        }

        // ================================
        // Projections
        // ================================

        private static readonly Expression<Func<Review, ReviewDto>> ReviewProjection = r => new ReviewDto
        {
            ReviewID = r.ReviewId,
            Rating = r.Rating,
            Comment = r.Comment,
            CustomerName = Util.FormatFullName(r.CreatedByUser.Person.FirstName, r.CreatedByUser.Person.SecondName, r.CreatedByUser.Person.ThirdName, r.CreatedByUser.Person.LastName),
            CreatedDate = r.CreatedDate
        };
    }
}