using AppointmentManagement.API.Common.Responses;
using AppointmentManagement.API.Extensions;
using AppointmentManagement.Business.Common.Localization.Payments;
using AppointmentManagement.Business.Common.Pagination;
using AppointmentManagement.Business.DTOs.Payments;
using AppointmentManagement.Business.Interfaces.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Localization;
using Microsoft.Extensions.Logging;
using System.ComponentModel.DataAnnotations;

namespace AppointmentManagement.API.Controllers
{
    /// <summary>
    /// Exposes endpoints for retrieving, creating, updating, and managing status of payments.
    /// </summary>
    /// <remarks>
    /// Base route: <c>api/payments</c>.
    /// All endpoints require authentication (<c>[Authorize]</c>), while detailed views, paged queries,
    /// and full updates require the <c>Admin</c> role, and status updates allow <c>Admin</c> or <c>Employee</c>.
    /// Successful responses return data directly, while errors return localized <see cref="ApiErrorResponse"/>
    /// messages based on <c>Accept-Language</c> (<c>en</c> or <c>ar</c>).
    /// </remarks>
    [ApiController]
    [Route("api/payments")]
    [Authorize]
    [Produces("application/json")]
    public class PaymentsController : ControllerBase
    {
        private readonly IPaymentService _paymentService;
        private readonly IStringLocalizer<PaymentMessages> _localizer;
        private readonly ILogger<PaymentsController> _logger;

        /// <summary>
        /// Initializes a new instance of <see cref="PaymentsController"/>.
        /// </summary>
        /// <param name="paymentService">Service handling payment business operations.</param>
        /// <param name="localizer">Localizer providing payment-specific response messages.</param>
        /// <param name="logger">Logger for recording incoming requests and diagnostics.</param>
        public PaymentsController(
            IPaymentService paymentService,
            IStringLocalizer<PaymentMessages> localizer,
            ILogger<PaymentsController> logger)
        {
            _paymentService = paymentService;
            _localizer = localizer;
            _logger = logger;
        }

        // ================================
        // Read Endpoints
        // ================================

        /// <summary>
        /// Retrieves a payment record by its identifier.
        /// </summary>
        /// <param name="id">The unique payment identifier.</param>
        /// <param name="cancellationToken">Token used to cancel the asynchronous request.</param>
        /// <returns>The <see cref="PaymentDto"/> on success, or an error response on failure.</returns>
        /// <response code="200">Payment retrieved successfully.</response>
        /// <response code="400">Invalid identifier or validation error.</response>
        /// <response code="401">Missing or invalid authentication token.</response>
        /// <response code="404">Payment was not found.</response>
        /// <response code="500">Unexpected server or service failure.</response>
        [HttpGet("{id:int}")]
        [ProducesResponseType(typeof(PaymentDto), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ApiErrorResponse), StatusCodes.Status400BadRequest)]
        [ProducesResponseType(typeof(ApiErrorResponse), StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(typeof(ApiErrorResponse), StatusCodes.Status404NotFound)]
        [ProducesResponseType(typeof(ApiErrorResponse), StatusCodes.Status500InternalServerError)]
        public async Task<IActionResult> GetById(int id, CancellationToken cancellationToken = default)
        {
            _logger.LogInformation("API Request: Get payment by ID: {PaymentId}", id);
            var result = await _paymentService.GetByIdAsync(id, cancellationToken);
            return this.ToActionResult(result, _localizer);
        }

        /// <summary>
        /// Retrieves the payment record associated with a specific appointment.
        /// </summary>
        /// <param name="appointmentId">The unique appointment identifier.</param>
        /// <param name="cancellationToken">Token used to cancel the asynchronous request.</param>
        /// <returns>The <see cref="PaymentDto"/> on success, or an error response on failure.</returns>
        /// <response code="200">Payment retrieved successfully.</response>
        /// <response code="400">Invalid appointment identifier or validation error.</response>
        /// <response code="401">Missing or invalid authentication token.</response>
        /// <response code="404">Payment for the specified appointment was not found.</response>
        /// <response code="500">Unexpected server or service failure.</response>
        [HttpGet("appointment/{appointmentId:int}")]
        [ProducesResponseType(typeof(PaymentDto), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ApiErrorResponse), StatusCodes.Status400BadRequest)]
        [ProducesResponseType(typeof(ApiErrorResponse), StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(typeof(ApiErrorResponse), StatusCodes.Status404NotFound)]
        [ProducesResponseType(typeof(ApiErrorResponse), StatusCodes.Status500InternalServerError)]
        public async Task<IActionResult> GetByAppointmentId(int appointmentId, CancellationToken cancellationToken = default)
        {
            _logger.LogInformation("API Request: Get payment by Appointment ID: {AppointmentId}", appointmentId);
            var result = await _paymentService.GetByAppointmentIdAsync(appointmentId, cancellationToken);
            return this.ToActionResult(result, _localizer);
        }

        /// <summary>
        /// Retrieves extended details for a payment by its identifier.
        /// </summary>
        /// <param name="id">The unique payment identifier.</param>
        /// <param name="cancellationToken">Token used to cancel the asynchronous request.</param>
        /// <returns>The <see cref="PaymentDetailsDto"/> on success, or an error response on failure.</returns>
        /// <remarks>Restricted to users in the <c>Admin</c> role.</remarks>
        /// <response code="200">Payment details retrieved successfully.</response>
        /// <response code="400">Invalid identifier or validation error.</response>
        /// <response code="401">Missing or invalid authentication token.</response>
        /// <response code="403">Authenticated user lacks the <c>Admin</c> role.</response>
        /// <response code="404">Payment was not found.</response>
        /// <response code="500">Unexpected server or service failure.</response>
        [HttpGet("{id:int}/details")]
        [Authorize(Roles = "Admin")]
        [ProducesResponseType(typeof(PaymentDetailsDto), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ApiErrorResponse), StatusCodes.Status400BadRequest)]
        [ProducesResponseType(typeof(ApiErrorResponse), StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(typeof(ApiErrorResponse), StatusCodes.Status403Forbidden)]
        [ProducesResponseType(typeof(ApiErrorResponse), StatusCodes.Status404NotFound)]
        [ProducesResponseType(typeof(ApiErrorResponse), StatusCodes.Status500InternalServerError)]
        public async Task<IActionResult> GetDetailsById(int id, CancellationToken cancellationToken = default)
        {
            _logger.LogInformation("API Request: Get payment details by ID: {PaymentId}", id);
            var result = await _paymentService.GetDetailsByIdAsync(id, cancellationToken);
            return this.ToActionResult(result, _localizer);
        }

        /// <summary>
        /// Retrieves extended payment details associated with a specific appointment.
        /// </summary>
        /// <param name="appointmentId">The unique appointment identifier.</param>
        /// <param name="cancellationToken">Token used to cancel the asynchronous request.</param>
        /// <returns>The <see cref="PaymentDetailsDto"/> on success, or an error response on failure.</returns>
        /// <remarks>Restricted to users in the <c>Admin</c> role.</remarks>
        /// <response code="200">Payment details retrieved successfully.</response>
        /// <response code="400">Invalid appointment identifier or validation error.</response>
        /// <response code="401">Missing or invalid authentication token.</response>
        /// <response code="403">Authenticated user lacks the <c>Admin</c> role.</response>
        /// <response code="404">Payment details for the specified appointment were not found.</response>
        /// <response code="500">Unexpected server or service failure.</response>
        [HttpGet("appointment/{appointmentId:int}/details")]
        [Authorize(Roles = "Admin")]
        [ProducesResponseType(typeof(PaymentDetailsDto), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ApiErrorResponse), StatusCodes.Status400BadRequest)]
        [ProducesResponseType(typeof(ApiErrorResponse), StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(typeof(ApiErrorResponse), StatusCodes.Status403Forbidden)]
        [ProducesResponseType(typeof(ApiErrorResponse), StatusCodes.Status404NotFound)]
        [ProducesResponseType(typeof(ApiErrorResponse), StatusCodes.Status500InternalServerError)]
        public async Task<IActionResult> GetDetailsByAppointmentId(int appointmentId, CancellationToken cancellationToken = default)
        {
            _logger.LogInformation("API Request: Get payment details by Appointment ID: {AppointmentId}", appointmentId);
            var result = await _paymentService.GetDetailsByAppointmentIdAsync(appointmentId, cancellationToken);
            return this.ToActionResult(result, _localizer);
        }

        /// <summary>
        /// Retrieves a paginated list of payments.
        /// </summary>
        /// <param name="pageNumber">1-based page number (default is <c>1</c>).</param>
        /// <param name="pageSize">Items per page between <c>1</c> and <c>100</c> (default is <c>20</c>).</param>
        /// <param name="cancellationToken">Token used to cancel the asynchronous request.</param>
        /// <returns>A <see cref="PagedResult{T}"/> of <see cref="PaymentDto"/> on success, or an error response on failure.</returns>
        /// <remarks>Restricted to users in the <c>Admin</c> role.</remarks>
        /// <response code="200">Paginated payments retrieved successfully.</response>
        /// <response code="400">Pagination parameters are out of range or invalid.</response>
        /// <response code="401">Missing or invalid authentication token.</response>
        /// <response code="403">Authenticated user lacks the <c>Admin</c> role.</response>
        /// <response code="500">Unexpected server or service failure.</response>
        [HttpGet("paged")]
        [Authorize(Roles = "Admin")]
        [ProducesResponseType(typeof(PagedResult<PaymentDto>), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ApiErrorResponse), StatusCodes.Status400BadRequest)]
        [ProducesResponseType(typeof(ApiErrorResponse), StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(typeof(ApiErrorResponse), StatusCodes.Status403Forbidden)]
        [ProducesResponseType(typeof(ApiErrorResponse), StatusCodes.Status500InternalServerError)]
        public async Task<IActionResult> GetPage(
            [FromQuery, Range(1, int.MaxValue)] int pageNumber = 1,
            [FromQuery, Range(1, 100)] int pageSize = 20,
            CancellationToken cancellationToken = default)
        {
            _logger.LogInformation("API Request: Get paged payments. PageNumber: {PageNumber}, PageSize: {PageSize}", pageNumber, pageSize);
            var result = await _paymentService.GetPageAsync(pageNumber, pageSize, cancellationToken);
            return this.ToActionResult(result, _localizer);
        }

        // ================================
        // Write Endpoints
        // ================================

        /// <summary>
        /// Creates a new payment record.
        /// </summary>
        /// <param name="dto">Payload containing payment creation data.</param>
        /// <param name="cancellationToken">Token used to cancel the asynchronous request.</param>
        /// <returns>The created <see cref="PaymentDto"/> on success, or an error response on failure.</returns>
        /// <response code="201">Payment created successfully.</response>
        /// <response code="400">Invalid request payload or validation failure.</response>
        /// <response code="401">Missing or invalid authentication token.</response>
        /// <response code="404">Referenced appointment or lookup resource was not found.</response>
        /// <response code="409">Payment conflicts with an existing record or constraint.</response>
        /// <response code="415">Unsupported request content type. Only application/json is accepted.</response>
        /// <response code="422">Request violates a payment business rule.</response>
        /// <response code="500">Unexpected server or service failure.</response>
        [HttpPost]
        [Consumes("application/json")]
        [ProducesResponseType(typeof(PaymentDto), StatusCodes.Status201Created)]
        [ProducesResponseType(typeof(ApiErrorResponse), StatusCodes.Status400BadRequest)]
        [ProducesResponseType(typeof(ApiErrorResponse), StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(typeof(ApiErrorResponse), StatusCodes.Status404NotFound)]
        [ProducesResponseType(typeof(ApiErrorResponse), StatusCodes.Status409Conflict)]
        [ProducesResponseType(StatusCodes.Status415UnsupportedMediaType)]
        [ProducesResponseType(typeof(ApiErrorResponse), StatusCodes.Status422UnprocessableEntity)]
        [ProducesResponseType(typeof(ApiErrorResponse), StatusCodes.Status500InternalServerError)]
        public async Task<IActionResult> Create([FromBody] CreatePaymentDto dto, CancellationToken cancellationToken = default)
        {
            _logger.LogInformation("API Request: Create a new payment for Appointment ID: {AppointmentId}", dto?.AppointmentID);
            var result = await _paymentService.CreateAsync(dto, cancellationToken);
            return this.ToActionResult(result, _localizer);
        }

        /// <summary>
        /// Updates an existing payment record by its identifier.
        /// </summary>
        /// <param name="paymentId">The unique payment identifier to update.</param>
        /// <param name="dto">Payload containing updated payment data.</param>
        /// <param name="cancellationToken">Token used to cancel the asynchronous request.</param>
        /// <returns><c>true</c> on success, or an error response on failure.</returns>
        /// <remarks>Restricted to users in the <c>Admin</c> role.</remarks>
        /// <response code="200">Payment updated successfully.</response>
        /// <response code="400">Invalid identifier, payload, or validation error.</response>
        /// <response code="401">Missing or invalid authentication token.</response>
        /// <response code="403">Authenticated user lacks the <c>Admin</c> role.</response>
        /// <response code="404">Payment or a referenced resource was not found.</response>
        /// <response code="409">Update conflicts with an existing record or state.</response>
        /// <response code="415">Unsupported request content type. Only application/json is accepted.</response>
        /// <response code="422">Update violates a payment business rule.</response>
        /// <response code="500">Unexpected server or service failure.</response>
        [HttpPut("{paymentId:int}")]
        [Authorize(Roles = "Admin")]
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
        public async Task<IActionResult> Update(int paymentId, [FromBody] UpdatePaymentDto dto, CancellationToken cancellationToken = default)
        {
            _logger.LogInformation("API Request: Update payment with ID: {PaymentId}", paymentId);
            var result = await _paymentService.UpdateAsync(paymentId, dto, cancellationToken);
            return this.ToActionResult(result, _localizer);
        }

        /// <summary>
        /// Updates the status of an existing payment record.
        /// </summary>
        /// <param name="paymentId">The unique payment identifier whose status is updated.</param>
        /// <param name="dto">Payload containing the target payment status.</param>
        /// <param name="cancellationToken">Token used to cancel the asynchronous request.</param>
        /// <returns><c>true</c> on success, or an error response on failure.</returns>
        /// <remarks>Restricted to users in the <c>Admin</c> or <c>Employee</c> role.</remarks>
        /// <response code="200">Payment status updated successfully.</response>
        /// <response code="400">Invalid identifier, payload, or validation error.</response>
        /// <response code="401">Missing or invalid authentication token.</response>
        /// <response code="403">Authenticated user lacks required <c>Admin</c> or <c>Employee</c> role.</response>
        /// <response code="404">Payment or target status was not found.</response>
        /// <response code="409">Status transition conflicts with current payment state.</response>
        /// <response code="415">Unsupported request content type. Only application/json is accepted.</response>
        /// <response code="422">Status transition violates a payment business rule.</response>
        /// <response code="500">Unexpected server or service failure.</response>
        [HttpPatch("{paymentId:int}/status")]
        [Authorize(Roles = "Admin,Employee")]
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
        public async Task<IActionResult> UpdateStatus(int paymentId, [FromBody] UpdatePaymentStatusDto dto, CancellationToken cancellationToken = default)
        {
            _logger.LogInformation("API Request: Update payment status for ID: {PaymentId}", paymentId);
            var result = await _paymentService.UpdateStatusAsync(paymentId, dto, cancellationToken);
            return this.ToActionResult(result, _localizer);
        }
    }
}