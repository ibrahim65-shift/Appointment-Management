using AppointmentManagement.API.Common.Responses;
using AppointmentManagement.API.Extensions;
using AppointmentManagement.Business.Common.Localization.Reviews;
using AppointmentManagement.Business.Common.Pagination;
using AppointmentManagement.Business.DTOs.Reviews;
using AppointmentManagement.Business.Interfaces.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Localization;
using System.ComponentModel.DataAnnotations;

namespace AppointmentManagement.API.Controllers
{
    /// <summary>
    /// Exposes endpoints for retrieving, creating, updating, and deleting appointment reviews.
    /// </summary>
    /// <remarks>
    /// Base route: <c>api/reviews</c>.
    /// Read endpoints allow anonymous access (<c>[AllowAnonymous]</c>), creating and updating reviews
    /// require the <c>Customer</c> role, and deleting requires <c>Customer</c> or <c>Admin</c>.
    /// Successful responses return data directly, while errors return localized <see cref="ApiErrorResponse"/>
    /// messages based on <c>Accept-Language</c> (<c>en</c> or <c>ar</c>).
    /// </remarks>
    [ApiController]
    [Route("api/reviews")]
    [Authorize]
    [Produces("application/json")]
    public class ReviewsController : ControllerBase
    {
        private readonly IReviewService _reviewService;
        private readonly IStringLocalizer<ReviewMessages> _localizer;
        private readonly ILogger<ReviewsController> _logger;

        /// <summary>
        /// Initializes a new instance of <see cref="ReviewsController"/>.
        /// </summary>
        /// <param name="reviewService">Service handling review business operations.</param>
        /// <param name="localizer">Localizer providing review-specific response messages.</param>
        /// <param name="logger">Logger for recording incoming requests and diagnostics.</param>
        public ReviewsController(
            IReviewService reviewService,
            IStringLocalizer<ReviewMessages> localizer,
            ILogger<ReviewsController> logger)
        {
            _reviewService = reviewService;
            _localizer = localizer;
            _logger = logger;
        }

        // ================================
        // Read Endpoints
        // ================================

        /// <summary>
        /// Retrieves a review by its unique identifier.
        /// </summary>
        /// <param name="id">The unique review identifier.</param>
        /// <param name="cancellationToken">Token used to cancel the asynchronous request.</param>
        /// <returns>The <see cref="ReviewDto"/> on success, or an error response on failure.</returns>
        /// <remarks>Allows anonymous access (<c>[AllowAnonymous]</c>).</remarks>
        /// <response code="200">Review retrieved successfully.</response>
        /// <response code="400">Invalid review identifier or validation error.</response>
        /// <response code="404">Review was not found.</response>
        /// <response code="500">Unexpected server or service failure.</response>
        [HttpGet("{id:int}")]
        [AllowAnonymous]
        [ProducesResponseType(typeof(ReviewDto), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ApiErrorResponse), StatusCodes.Status400BadRequest)]
        [ProducesResponseType(typeof(ApiErrorResponse), StatusCodes.Status404NotFound)]
        [ProducesResponseType(typeof(ApiErrorResponse), StatusCodes.Status500InternalServerError)]
        public async Task<IActionResult> GetById(int id, CancellationToken cancellationToken = default)
        {
            _logger.LogInformation("API Request: Get review by ID: {ReviewId}", id);
            var result = await _reviewService.GetByIdAsync(id, cancellationToken);
            return this.ToActionResult(result, _localizer);
        }

        /// <summary>
        /// Retrieves the review associated with a specific appointment.
        /// </summary>
        /// <param name="appointmentId">The unique appointment identifier.</param>
        /// <param name="cancellationToken">Token used to cancel the asynchronous request.</param>
        /// <returns>The <see cref="ReviewDto"/> on success, or an error response on failure.</returns>
        /// <remarks>Allows anonymous access (<c>[AllowAnonymous]</c>).</remarks>
        /// <response code="200">Review retrieved successfully.</response>
        /// <response code="400">Invalid appointment identifier or validation error.</response>
        /// <response code="404">No review found for the specified appointment.</response>
        /// <response code="500">Unexpected server or service failure.</response>
        [HttpGet("appointment/{appointmentId:int}")]
        [AllowAnonymous]
        [ProducesResponseType(typeof(ReviewDto), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ApiErrorResponse), StatusCodes.Status400BadRequest)]
        [ProducesResponseType(typeof(ApiErrorResponse), StatusCodes.Status404NotFound)]
        [ProducesResponseType(typeof(ApiErrorResponse), StatusCodes.Status500InternalServerError)]
        public async Task<IActionResult> GetByAppointmentId(int appointmentId, CancellationToken cancellationToken = default)
        {
            _logger.LogInformation("API Request: Get review by Appointment ID: {AppointmentId}", appointmentId);
            var result = await _reviewService.GetByAppointmentIdAsync(appointmentId, cancellationToken);
            return this.ToActionResult(result, _localizer);
        }

        /// <summary>
        /// Retrieves a paginated list of reviews.
        /// </summary>
        /// <param name="pageNumber">1-based page number (default is <c>1</c>).</param>
        /// <param name="pageSize">Items per page between <c>1</c> and <c>100</c> (default is <c>20</c>).</param>
        /// <param name="cancellationToken">Token used to cancel the asynchronous request.</param>
        /// <returns>A <see cref="PagedResult{T}"/> of <see cref="ReviewDto"/> on success, or an error response on failure.</returns>
        /// <remarks>Allows anonymous access (<c>[AllowAnonymous]</c>).</remarks>
        /// <response code="200">Paginated reviews retrieved successfully.</response>
        /// <response code="400">Pagination parameters are out of range or invalid.</response>
        /// <response code="500">Unexpected server or service failure.</response>
        [HttpGet("paged")]
        [AllowAnonymous]
        [ProducesResponseType(typeof(PagedResult<ReviewDto>), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ApiErrorResponse), StatusCodes.Status400BadRequest)]
        [ProducesResponseType(typeof(ApiErrorResponse), StatusCodes.Status500InternalServerError)]
        public async Task<IActionResult> GetPage(
            [FromQuery, Range(1, int.MaxValue)] int pageNumber = 1,
            [FromQuery, Range(1, 100)] int pageSize = 20,
            CancellationToken cancellationToken = default)
        {
            _logger.LogInformation("API Request: Get paged reviews. PageNumber: {PageNumber}, PageSize: {PageSize}", pageNumber, pageSize);
            var result = await _reviewService.GetPageAsync(pageNumber, pageSize, cancellationToken);
            return this.ToActionResult(result, _localizer);
        }

        // ================================
        // Write Endpoints
        // ================================

        /// <summary>
        /// Creates a new review for an appointment.
        /// </summary>
        /// <param name="dto">Payload containing review rating, comment, and appointment identifier.</param>
        /// <param name="cancellationToken">Token used to cancel the asynchronous request.</param>
        /// <returns>The created <see cref="ReviewDto"/> on success, or an error response on failure.</returns>
        /// <remarks>Restricted to users in the <c>Customer</c> role.</remarks>
        /// <response code="201">Review created successfully.</response>
        /// <response code="400">Invalid request payload or validation failure.</response>
        /// <response code="401">Missing or invalid authentication token.</response>
        /// <response code="403">Authenticated user lacks the <c>Customer</c> role.</response>
        /// <response code="404">Referenced appointment was not found.</response>
        /// <response code="409">A review already exists for this appointment or conflicts with current state.</response>
        /// <response code="415">Unsupported request content type. Only application/json is accepted.</response>
        /// <response code="422">Request violates a review business rule.</response>
        /// <response code="500">Unexpected server or service failure.</response>
        [HttpPost]
        [Authorize(Roles = "Customer")]
        [Consumes("application/json")]
        [ProducesResponseType(typeof(ReviewDto), StatusCodes.Status201Created)]
        [ProducesResponseType(typeof(ApiErrorResponse), StatusCodes.Status400BadRequest)]
        [ProducesResponseType(typeof(ApiErrorResponse), StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(typeof(ApiErrorResponse), StatusCodes.Status403Forbidden)]
        [ProducesResponseType(typeof(ApiErrorResponse), StatusCodes.Status404NotFound)]
        [ProducesResponseType(typeof(ApiErrorResponse), StatusCodes.Status409Conflict)]
        [ProducesResponseType(StatusCodes.Status415UnsupportedMediaType)]
        [ProducesResponseType(typeof(ApiErrorResponse), StatusCodes.Status422UnprocessableEntity)]
        [ProducesResponseType(typeof(ApiErrorResponse), StatusCodes.Status500InternalServerError)]
        public async Task<IActionResult> Create([FromBody] CreateReviewDto dto, CancellationToken cancellationToken = default)
        {
            _logger.LogInformation("API Request: Create a new review for Appointment ID: {AppointmentId}", dto?.AppointmentID);
            var result = await _reviewService.CreateAsync(dto, cancellationToken);
            return this.ToActionResult(result, _localizer);
        }

        /// <summary>
        /// Updates an existing review by its unique identifier.
        /// </summary>
        /// <param name="reviewId">The unique review identifier to update.</param>
        /// <param name="dto">Payload containing updated review data.</param>
        /// <param name="cancellationToken">Token used to cancel the asynchronous request.</param>
        /// <returns><c>true</c> on success, or an error response on failure.</returns>
        /// <remarks>Restricted to users in the <c>Customer</c> role.</remarks>
        /// <response code="200">Review updated successfully.</response>
        /// <response code="400">Invalid identifier, payload, or validation error.</response>
        /// <response code="401">Missing or invalid authentication token.</response>
        /// <response code="403">Authenticated user lacks the <c>Customer</c> role or ownership.</response>
        /// <response code="404">Review was not found.</response>
        /// <response code="409">Update conflicts with current review state.</response>
        /// <response code="415">Unsupported request content type. Only application/json is accepted.</response>
        /// <response code="422">Update violates a review business rule.</response>
        /// <response code="500">Unexpected server or service failure.</response>
        [HttpPut("{reviewId:int}")]
        [Authorize(Roles = "Customer")]
        [Consumes("application/json")]
        [ProducesResponseType(typeof(bool), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ApiErrorResponse), StatusCodes.Status400BadRequest)]
        [ProducesResponseType(typeof(ApiErrorResponse), StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(typeof(ApiErrorResponse), StatusCodes.Status403Forbidden)]
        [ProducesResponseType(typeof(ApiErrorResponse), StatusCodes.Status404NotFound)]
        [ProducesResponseType(typeof(ApiErrorResponse), StatusCodes.Status409Conflict)]
        [ProducesResponseType(StatusCodes.Status415UnsupportedMediaType)]
        [ProducesResponseType(typeof(ApiErrorResponse), StatusCodes.Status422UnprocessableEntity)]
        [ProducesResponseType(typeof(ApiErrorResponse), StatusCodes.Status500InternalServerError)]
        public async Task<IActionResult> Update(int reviewId, [FromBody] UpdateReviewDto dto, CancellationToken cancellationToken = default)
        {
            _logger.LogInformation("API Request: Update review with ID: {ReviewId}", reviewId);
            var result = await _reviewService.UpdateAsync(reviewId, dto, cancellationToken);
            return this.ToActionResult(result, _localizer);
        }

        /// <summary>
        /// Deletes an existing review by its unique identifier.
        /// </summary>
        /// <param name="reviewId">The unique review identifier to delete.</param>
        /// <param name="cancellationToken">Token used to cancel the asynchronous request.</param>
        /// <returns><c>true</c> on success, or an error response on failure.</returns>
        /// <remarks>Restricted to users in the <c>Customer</c> or <c>Admin</c> role.</remarks>
        /// <response code="200">Review deleted successfully.</response>
        /// <response code="400">Invalid review identifier or validation error.</response>
        /// <response code="401">Missing or invalid authentication token.</response>
        /// <response code="403">Authenticated user lacks required <c>Customer</c> or <c>Admin</c> role.</response>
        /// <response code="404">Review was not found.</response>
        /// <response code="409">Deletion conflicts with current review state.</response>
        /// <response code="422">Deletion violates a review business rule.</response>
        /// <response code="500">Unexpected server or service failure.</response>
        [HttpDelete("{reviewId:int}")]
        [Authorize(Roles = "Customer,Admin")]
        [ProducesResponseType(typeof(bool), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ApiErrorResponse), StatusCodes.Status400BadRequest)]
        [ProducesResponseType(typeof(ApiErrorResponse), StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(typeof(ApiErrorResponse), StatusCodes.Status403Forbidden)]
        [ProducesResponseType(typeof(ApiErrorResponse), StatusCodes.Status404NotFound)]
        [ProducesResponseType(typeof(ApiErrorResponse), StatusCodes.Status409Conflict)]
        [ProducesResponseType(typeof(ApiErrorResponse), StatusCodes.Status422UnprocessableEntity)]
        [ProducesResponseType(typeof(ApiErrorResponse), StatusCodes.Status500InternalServerError)]
        public async Task<IActionResult> Delete(int reviewId, CancellationToken cancellationToken = default)
        {
            _logger.LogInformation("API Request: Delete review with ID: {ReviewId}", reviewId);
            var result = await _reviewService.DeleteAsync(reviewId, cancellationToken);
            return this.ToActionResult(result, _localizer);
        }
    }
}