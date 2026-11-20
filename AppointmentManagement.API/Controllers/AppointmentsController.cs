using AppointmentManagement.API.Common.Responses;
using AppointmentManagement.API.Extensions;
using AppointmentManagement.Business.Common.Localization.Appointments;
using AppointmentManagement.Business.Common.Pagination;
using AppointmentManagement.Business.DTOs.Appointments;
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
    /// Exposes endpoints for retrieving, creating, updating, changing status, and soft-deleting appointments.
    /// </summary>
    /// <remarks>
    /// Base route: <c>api/appointments</c>.
    /// All endpoints require authentication, while administrative endpoints require the <c>Admin</c> role.
    /// Successful responses return the requested data directly.
    /// Service errors return localized <see cref="ApiErrorResponse"/> messages based on
    /// the <c>Accept-Language</c> header (<c>en</c> or <c>ar</c>).
    /// </remarks>
    [ApiController]
    [Route("api/appointments")]
    [Authorize]
    [Produces("application/json")]
    public class AppointmentsController : ControllerBase
    {
        private readonly IAppointmentService _service;
        private readonly IStringLocalizer<AppointmentMessages> _localizer;
        private readonly ILogger<AppointmentsController> _logger;

        /// <summary>
        /// Initializes a new instance of <see cref="AppointmentsController"/>.
        /// </summary>
        /// <param name="appointmentService">Service handling appointment business operations.</param>
        /// <param name="localizer">Localizer providing appointment-specific response messages.</param>
        /// <param name="logger">Logger for recording incoming requests and diagnostics.</param>
        public AppointmentsController(
            IAppointmentService appointmentService,
            IStringLocalizer<AppointmentMessages> localizer,
            ILogger<AppointmentsController> logger)
        {
            _service = appointmentService;
            _localizer = localizer;
            _logger = logger;
        }

        // ================================
        // Read Endpoints
        // ================================

        /// <summary>
        /// Retrieves an appointment by its identifier.
        /// </summary>
        /// <param name="id">The unique appointment identifier.</param>
        /// <param name="cancellationToken">Token used to cancel the asynchronous request.</param>
        /// <returns>The <see cref="AppointmentDto"/> on success, or an error response on failure.</returns>
        /// <response code="200">Appointment retrieved successfully.</response>
        /// <response code="400">Invalid identifier or validation error.</response>
        /// <response code="401">Missing or invalid authentication token.</response>
        /// <response code="404">Appointment was not found.</response>
        /// <response code="500">Unexpected server or service failure.</response>
        [HttpGet("{id:int}")]
        [ProducesResponseType(typeof(AppointmentDto), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ApiErrorResponse), StatusCodes.Status400BadRequest)]
        [ProducesResponseType(typeof(ApiErrorResponse), StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(typeof(ApiErrorResponse), StatusCodes.Status404NotFound)]
        [ProducesResponseType(typeof(ApiErrorResponse), StatusCodes.Status500InternalServerError)]
        public async Task<IActionResult> GetById(int id,CancellationToken cancellationToken = default)
        {
            _logger.LogInformation("API Request: Get appointment by ID: {AppointmentId}", id);

            var result = await _service.GetByIdAsync(id, cancellationToken);
            return this.ToActionResult(result, _localizer);
        }

        /// <summary>
        /// Retrieves extended details for an appointment by its identifier.
        /// </summary>
        /// <param name="id">The unique appointment identifier.</param>
        /// <param name="cancellationToken">Token used to cancel the asynchronous request.</param>
        /// <returns>The <see cref="AppointmentDetailsDto"/> on success, or an error response on failure.</returns>
        /// <remarks>Restricted to users in the <c>Admin</c> role.</remarks>
        /// <response code="200">Appointment details retrieved successfully.</response>
        /// <response code="400">Invalid identifier or validation error.</response>
        /// <response code="401">Missing or invalid authentication token.</response>
        /// <response code="403">Authenticated user lacks the <c>Admin</c> role.</response>
        /// <response code="404">Appointment was not found.</response>
        /// <response code="500">Unexpected server or service failure.</response>
        [HttpGet("{id:int}/details")]
        [Authorize(Roles = "Admin")]
        [ProducesResponseType(typeof(AppointmentDetailsDto), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ApiErrorResponse), StatusCodes.Status400BadRequest)]
        [ProducesResponseType(typeof(ApiErrorResponse), StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(typeof(ApiErrorResponse), StatusCodes.Status403Forbidden)]
        [ProducesResponseType(typeof(ApiErrorResponse), StatusCodes.Status404NotFound)]
        [ProducesResponseType(typeof(ApiErrorResponse), StatusCodes.Status500InternalServerError)]
        public async Task<IActionResult> GetDetailsById(int id,CancellationToken cancellationToken = default)
        {
            _logger.LogInformation("API Request: Get appointment details by ID: {AppointmentId}", id);

            var result = await _service.GetDetailsByIdAsync(id, cancellationToken);
            return this.ToActionResult(result, _localizer);
        }

        /// <summary>
        /// Retrieves a paginated list of appointments.
        /// </summary>
        /// <param name="pageNumber">1-based page number (default is <c>1</c>).</param>
        /// <param name="pageSize">Items per page between <c>1</c> and <c>100</c> (default is <c>20</c>).</param>
        /// <param name="cancellationToken">Token used to cancel the asynchronous request.</param>
        /// <returns>A <see cref="PagedResult{T}"/> of <see cref="AppointmentDto"/> on success, or an error response on failure.</returns>
        /// <response code="200">Paginated appointments retrieved successfully.</response>
        /// <response code="400">Pagination parameters are out of range or invalid.</response>
        /// <response code="401">Missing or invalid authentication token.</response>
        /// <response code="500">Unexpected server or service failure.</response>
        [HttpGet("paged")]
        [ProducesResponseType(typeof(PagedResult<AppointmentDto>), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ApiErrorResponse), StatusCodes.Status400BadRequest)]
        [ProducesResponseType(typeof(ApiErrorResponse), StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(typeof(ApiErrorResponse), StatusCodes.Status500InternalServerError)]
        public async Task<IActionResult> GetPage([FromQuery, Range(1, int.MaxValue)] int pageNumber = 1,
            [FromQuery, Range(1, 100)] int pageSize = 20,CancellationToken cancellationToken = default)
        {
            _logger.LogInformation("API Request: Get paged appointments. PageNumber: {PageNumber}, PageSize: {PageSize}",
                pageNumber, pageSize);

            var result = await _service.GetPageAsync(pageNumber, pageSize, cancellationToken);
            return this.ToActionResult(result, _localizer);
        }

        /// <summary>
        /// Retrieves a paginated list of extended appointment details.
        /// </summary>
        /// <param name="pageNumber">1-based page number (default is <c>1</c>).</param>
        /// <param name="pageSize">Items per page between <c>1</c> and <c>100</c> (default is <c>20</c>).</param>
        /// <param name="cancellationToken">Token used to cancel the asynchronous request.</param>
        /// <returns>A <see cref="PagedResult{T}"/> of <see cref="AppointmentDetailsDto"/> on success, or an error response on failure.</returns>
        /// <remarks>Restricted to users in the <c>Admin</c> role.</remarks>
        /// <response code="200">Paginated appointment details retrieved successfully.</response>
        /// <response code="400">Pagination parameters are out of range or invalid.</response>
        /// <response code="401">Missing or invalid authentication token.</response>
        /// <response code="403">Authenticated user lacks the <c>Admin</c> role.</response>
        /// <response code="500">Unexpected server or service failure.</response>
        [HttpGet("details/paged")]
        [Authorize(Roles = "Admin")]
        [ProducesResponseType(typeof(PagedResult<AppointmentDetailsDto>), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ApiErrorResponse), StatusCodes.Status400BadRequest)]
        [ProducesResponseType(typeof(ApiErrorResponse), StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(typeof(ApiErrorResponse), StatusCodes.Status403Forbidden)]
        [ProducesResponseType(typeof(ApiErrorResponse), StatusCodes.Status500InternalServerError)]
        public async Task<IActionResult> GetPageDetails([FromQuery, Range(1, int.MaxValue)] int pageNumber = 1,
            [FromQuery, Range(1, 100)] int pageSize = 20,CancellationToken cancellationToken = default)
        {
            _logger.LogInformation("API Request: Get paged appointment details. PageNumber: {PageNumber}, PageSize: {PageSize}",
                pageNumber, pageSize);

            var result = await _service.GetPageDetailsAsync(pageNumber, pageSize, cancellationToken);
            return this.ToActionResult(result, _localizer);
        }

        // ================================
        // Write Endpoints
        // ================================

        /// <summary>
        /// Creates a new appointment.
        /// </summary>
        /// <param name="dto">Payload containing data required to create an appointment.</param>
        /// <param name="cancellationToken">Token used to cancel the asynchronous request.</param>
        /// <returns>The created <see cref="AppointmentDto"/> on success, or an error response on failure.</returns>
        /// <response code="201">Appointment created successfully.</response>
        /// <response code="400">Invalid request payload or validation failure.</response>
        /// <response code="401">Missing or invalid authentication token.</response>
        /// <response code="404">A referenced resource (such as employee or service) was not found.</response>
        /// <response code="409">Scheduling conflict with an existing appointment.</response>
        /// <response code="415">Unsupported request content type. Only application/json is accepted.</response>
        /// <response code="422">Request violates an appointment business rule.</response>
        /// <response code="500">Unexpected server or service failure.</response>
        [HttpPost]
        [Consumes("application/json")]
        [ProducesResponseType(typeof(AppointmentDto), StatusCodes.Status201Created)]
        [ProducesResponseType(typeof(ApiErrorResponse), StatusCodes.Status400BadRequest)]
        [ProducesResponseType(typeof(ApiErrorResponse), StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(typeof(ApiErrorResponse), StatusCodes.Status404NotFound)]
        [ProducesResponseType(typeof(ApiErrorResponse), StatusCodes.Status409Conflict)]
        [ProducesResponseType(StatusCodes.Status415UnsupportedMediaType)]
        [ProducesResponseType(typeof(ApiErrorResponse), StatusCodes.Status422UnprocessableEntity)]
        [ProducesResponseType(typeof(ApiErrorResponse), StatusCodes.Status500InternalServerError)]
        public async Task<IActionResult> Create([FromBody] CreateAppointmentDto dto,CancellationToken cancellationToken = default)
        {
            _logger.LogInformation("API Request: Create a new appointment for Employee ID: {EmployeeId}, Service ID: {ServiceId}",
                dto?.EmployeeID, dto?.ServiceID);

            var result = await _service.CreateAsync(dto, cancellationToken);
            return this.ToActionResult(result, _localizer);
        }

        /// <summary>
        /// Updates an existing appointment by its identifier.
        /// </summary>
        /// <param name="appointmentId">The unique appointment identifier to update.</param>
        /// <param name="dto">Payload containing updated appointment data.</param>
        /// <param name="cancellationToken">Token used to cancel the asynchronous request.</param>
        /// <returns><c>true</c> on success, or an error response on failure.</returns>
        /// <response code="200">Appointment updated successfully.</response>
        /// <response code="400">Invalid identifier, payload, or validation error.</response>
        /// <response code="401">Missing or invalid authentication token.</response>
        /// <response code="404">Appointment or a referenced resource was not found.</response>
        /// <response code="409">Update conflicts with an existing schedule.</response>
        /// <response code="415">Unsupported request content type. Only application/json is accepted.</response>
        /// <response code="422">Update violates an appointment business rule.</response>
        /// <response code="500">Unexpected server or service failure.</response>
        [HttpPut("{appointmentId:int}")]
        [Consumes("application/json")]
        [ProducesResponseType(typeof(bool), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ApiErrorResponse), StatusCodes.Status400BadRequest)]
        [ProducesResponseType(typeof(ApiErrorResponse), StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(typeof(ApiErrorResponse), StatusCodes.Status404NotFound)]
        [ProducesResponseType(typeof(ApiErrorResponse), StatusCodes.Status409Conflict)]
        [ProducesResponseType(StatusCodes.Status415UnsupportedMediaType)]
        [ProducesResponseType(typeof(ApiErrorResponse), StatusCodes.Status422UnprocessableEntity)]
        [ProducesResponseType(typeof(ApiErrorResponse), StatusCodes.Status500InternalServerError)]
        public async Task<IActionResult> Update(int appointmentId,[FromBody] UpdateAppointmentDto dto,
            CancellationToken cancellationToken = default)
        {
            _logger.LogInformation("API Request: Update appointment with ID: {AppointmentId}", appointmentId);

            var result = await _service.UpdateAsync(appointmentId, dto, cancellationToken);
            return this.ToActionResult(result, _localizer);
        }

        /// <summary>
        /// Updates the status of an existing appointment.
        /// </summary>
        /// <param name="appointmentId">The unique appointment identifier whose status is updated.</param>
        /// <param name="dto">Payload containing the target appointment status.</param>
        /// <param name="cancellationToken">Token used to cancel the asynchronous request.</param>
        /// <returns><c>true</c> on success, or an error response on failure.</returns>
        /// <response code="200">Appointment status updated successfully.</response>
        /// <response code="400">Invalid identifier, payload, or validation error.</response>
        /// <response code="401">Missing or invalid authentication token.</response>
        /// <response code="404">Appointment or target status was not found.</response>
        /// <response code="409">Status transition conflicts with current appointment state.</response>
        /// <response code="415">Unsupported request content type. Only application/json is accepted.</response>
        /// <response code="422">Status transition violates a business rule.</response>
        /// <response code="500">Unexpected server or service failure.</response>
        [HttpPatch("{appointmentId:int}/status")]
        [Consumes("application/json")]
        [ProducesResponseType(typeof(bool), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ApiErrorResponse), StatusCodes.Status400BadRequest)]
        [ProducesResponseType(typeof(ApiErrorResponse), StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(typeof(ApiErrorResponse), StatusCodes.Status404NotFound)]
        [ProducesResponseType(typeof(ApiErrorResponse), StatusCodes.Status409Conflict)]
        [ProducesResponseType(StatusCodes.Status415UnsupportedMediaType)]
        [ProducesResponseType(typeof(ApiErrorResponse), StatusCodes.Status422UnprocessableEntity)]
        [ProducesResponseType(typeof(ApiErrorResponse), StatusCodes.Status500InternalServerError)]
        public async Task<IActionResult> UpdateStatus(int appointmentId,[FromBody] UpdateAppointmentStatusDto dto,
            CancellationToken cancellationToken = default)
        {
            _logger.LogInformation("API Request: Update appointment status for ID: {AppointmentId} to StatusID: {StatusId}",
                appointmentId, dto?.AppointmentStatusID);

            var result = await _service.UpdateStatusAsync(appointmentId, dto, cancellationToken);
            return this.ToActionResult(result, _localizer);
        }

        /// <summary>
        /// Soft-deletes an existing appointment by its identifier.
        /// </summary>
        /// <param name="appointmentId">The unique appointment identifier to soft-delete.</param>
        /// <param name="cancellationToken">Token used to cancel the asynchronous request.</param>
        /// <returns><c>true</c> on success, or an error response on failure.</returns>
        /// <remarks>
        /// Restricted to users in the <c>Admin</c> role.
        /// Marks the record as deleted without removing it from storage.
        /// </remarks>
        /// <response code="200">Appointment soft-deleted successfully.</response>
        /// <response code="400">Invalid identifier or validation error.</response>
        /// <response code="401">Missing or invalid authentication token.</response>
        /// <response code="403">Authenticated user lacks the <c>Admin</c> role.</response>
        /// <response code="404">Appointment was not found.</response>
        /// <response code="500">Unexpected server or service failure.</response>
        [HttpDelete("{appointmentId:int}")]
        [Authorize(Roles = "Admin")]
        [ProducesResponseType(typeof(bool), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ApiErrorResponse), StatusCodes.Status400BadRequest)]
        [ProducesResponseType(typeof(ApiErrorResponse), StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(typeof(ApiErrorResponse), StatusCodes.Status403Forbidden)]
        [ProducesResponseType(typeof(ApiErrorResponse), StatusCodes.Status404NotFound)]
        [ProducesResponseType(typeof(ApiErrorResponse), StatusCodes.Status500InternalServerError)]
        public async Task<IActionResult> Delete(int appointmentId,CancellationToken cancellationToken = default)
        {
            _logger.LogInformation("API Request: Soft-delete appointment with ID: {AppointmentId}", appointmentId);

            var result = await _service.DeleteAsync(appointmentId, cancellationToken);
            return this.ToActionResult(result, _localizer);
        }
    }
}