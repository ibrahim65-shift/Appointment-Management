using AppointmentManagement.API.Common.Responses;
using AppointmentManagement.API.Extensions;
using AppointmentManagement.Business.Common.Localization.TimeSlots;
using AppointmentManagement.Business.Common.Pagination;
using AppointmentManagement.Business.DTOs.TimeSlots;
using AppointmentManagement.Business.Interfaces.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Localization;
using System.ComponentModel.DataAnnotations;

namespace AppointmentManagement.API.Controllers
{
    /// <summary>
    /// Exposes endpoints for querying, creating, updating, toggling availability, and deleting employee time slots.
    /// </summary>
    /// <remarks>
    /// Base route: <c>api/timeslots</c>.
    /// All endpoints require authentication (<c>[Authorize]</c>). Reading by ID, updating, and toggling
    /// availability require <c>Admin</c> or <c>Employee</c>; paging, creation, and deletion require <c>Admin</c>;
    /// and querying availability by employee and date is available to any authenticated user.
    /// Successful responses return data directly, while errors return localized <see cref="ApiErrorResponse"/>
    /// messages based on <c>Accept-Language</c> (<c>en</c> or <c>ar</c>).
    /// </remarks>
    [ApiController]
    [Route("api/timeslots")]
    [Authorize]
    [Produces("application/json")]
    public class TimeSlotsController : ControllerBase
    {
        private readonly ITimeSlotService _service;
        private readonly IStringLocalizer<TimeSlotMessages> _localizer;
        private readonly ILogger<TimeSlotsController> _logger;

        /// <summary>
        /// Initializes a new instance of <see cref="TimeSlotsController"/>.
        /// </summary>
        /// <param name="service">Service handling time slot scheduling and availability operations.</param>
        /// <param name="localizer">Localizer providing time-slot-specific response messages.</param>
        /// <param name="logger">Logger for recording incoming requests and diagnostics.</param>
        public TimeSlotsController(
            ITimeSlotService service,
            IStringLocalizer<TimeSlotMessages> localizer,
            ILogger<TimeSlotsController> logger)
        {
            _service = service;
            _localizer = localizer;
            _logger = logger;
        }

        // =====================
        // Read Operations
        // =====================

        /// <summary>
        /// Retrieves a time slot by its unique identifier.
        /// </summary>
        /// <param name="id">The unique time slot identifier.</param>
        /// <param name="cancellationToken">Token used to cancel the asynchronous request.</param>
        /// <returns>The <see cref="TimeSlotDto"/> on success, or an error response on failure.</returns>
        /// <remarks>Restricted to users in the <c>Admin</c> or <c>Employee</c> role.</remarks>
        /// <response code="200">Time slot retrieved successfully.</response>
        /// <response code="400">Invalid time slot identifier or validation error.</response>
        /// <response code="401">Missing or invalid authentication token.</response>
        /// <response code="403">Authenticated user lacks required <c>Admin</c> or <c>Employee</c> role.</response>
        /// <response code="404">Time slot was not found.</response>
        /// <response code="500">Unexpected server or service failure.</response>
        [HttpGet("{id:int}")]
        [Authorize(Roles = "Admin,Employee")]
        [ProducesResponseType(typeof(TimeSlotDto), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ApiErrorResponse), StatusCodes.Status400BadRequest)]
        [ProducesResponseType(typeof(ApiErrorResponse), StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(typeof(ApiErrorResponse), StatusCodes.Status403Forbidden)]
        [ProducesResponseType(typeof(ApiErrorResponse), StatusCodes.Status404NotFound)]
        [ProducesResponseType(typeof(ApiErrorResponse), StatusCodes.Status500InternalServerError)]
        public async Task<IActionResult> GetById(int id, CancellationToken cancellationToken = default)
        {
            var result = await _service.GetByIdAsync(id, cancellationToken);
            return this.ToActionResult(result, _localizer);
        }

        /// <summary>
        /// Retrieves a paginated list of time slots.
        /// </summary>
        /// <param name="pageNumber">1-based page number (default is <c>1</c>).</param>
        /// <param name="pageSize">Items per page between <c>1</c> and <c>100</c> (default is <c>20</c>).</param>
        /// <param name="cancellationToken">Token used to cancel the asynchronous request.</param>
        /// <returns>A <see cref="PagedResult{T}"/> of <see cref="TimeSlotDto"/> on success, or an error response on failure.</returns>
        /// <remarks>Restricted to users in the <c>Admin</c> role.</remarks>
        /// <response code="200">Paginated time slots retrieved successfully.</response>
        /// <response code="400">Pagination parameters are out of range or invalid.</response>
        /// <response code="401">Missing or invalid authentication token.</response>
        /// <response code="403">Authenticated user lacks the <c>Admin</c> role.</response>
        /// <response code="500">Unexpected server or service failure.</response>
        [HttpGet("paged")]
        [Authorize(Roles = "Admin")]
        [ProducesResponseType(typeof(PagedResult<TimeSlotDto>), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ApiErrorResponse), StatusCodes.Status400BadRequest)]
        [ProducesResponseType(typeof(ApiErrorResponse), StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(typeof(ApiErrorResponse), StatusCodes.Status403Forbidden)]
        [ProducesResponseType(typeof(ApiErrorResponse), StatusCodes.Status500InternalServerError)]
        public async Task<IActionResult> GetPage(
            [FromQuery, Range(1, int.MaxValue)] int pageNumber = 1,
            [FromQuery, Range(1, 100)] int pageSize = 20,
            CancellationToken cancellationToken = default)
        {
            var result = await _service.GetPageAsync(pageNumber, pageSize, cancellationToken);
            return this.ToActionResult(result, _localizer);
        }

        /// <summary>
        /// Retrieves time slots for a specific employee on a given date.
        /// </summary>
        /// <param name="employeeId">The unique employee identifier.</param>
        /// <param name="date">The target date (<c>YYYY-MM-DD</c>).</param>
        /// <param name="cancellationToken">Token used to cancel the asynchronous request.</param>
        /// <returns>The matching time slots on success, or an error response on failure.</returns>
        /// <response code="200">Time slots retrieved successfully.</response>
        /// <response code="400">Invalid employee identifier or date parameter.</response>
        /// <response code="401">Missing or invalid authentication token.</response>
        /// <response code="404">Employee or slots for the specified date were not found.</response>
        /// <response code="500">Unexpected server or service failure.</response>
        [HttpGet("employee/{employeeId:int}/by-date")]
        [ProducesResponseType(typeof(IEnumerable<TimeSlotDto>), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ApiErrorResponse), StatusCodes.Status400BadRequest)]
        [ProducesResponseType(typeof(ApiErrorResponse), StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(typeof(ApiErrorResponse), StatusCodes.Status404NotFound)]
        [ProducesResponseType(typeof(ApiErrorResponse), StatusCodes.Status500InternalServerError)]
        public async Task<IActionResult> GetByEmployeeAndDate(int employeeId, [FromQuery] DateOnly date, CancellationToken cancellationToken = default)
        {
            var result = await _service.GetByEmployeeAndDateAsync(employeeId, date, cancellationToken);
            return this.ToActionResult(result, _localizer);
        }

        // =====================
        // Write Operations
        // =====================

        /// <summary>
        /// Creates a new time slot.
        /// </summary>
        /// <param name="dto">Payload containing time slot scheduling data.</param>
        /// <param name="cancellationToken">Token used to cancel the asynchronous request.</param>
        /// <returns>The created <see cref="TimeSlotDto"/> on success, or an error response on failure.</returns>
        /// <remarks>Restricted to users in the <c>Admin</c> role.</remarks>
        /// <response code="201">Time slot created successfully.</response>
        /// <response code="400">Invalid request payload or validation failure.</response>
        /// <response code="401">Missing or invalid authentication token.</response>
        /// <response code="403">Authenticated user lacks the <c>Admin</c> role.</response>
        /// <response code="404">Referenced employee was not found.</response>
        /// <response code="409">Time slot overlaps or conflicts with an existing slot.</response>
        /// <response code="415">Unsupported request content type. Only application/json is accepted.</response>
        /// <response code="422">Request violates a scheduling business rule.</response>
        /// <response code="500">Unexpected server or service failure.</response>
        [HttpPost]
        [Authorize(Roles = "Admin")]
        [Consumes("application/json")]
        [ProducesResponseType(typeof(TimeSlotDto), StatusCodes.Status201Created)]
        [ProducesResponseType(typeof(ApiErrorResponse), StatusCodes.Status400BadRequest)]
        [ProducesResponseType(typeof(ApiErrorResponse), StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(typeof(ApiErrorResponse), StatusCodes.Status403Forbidden)]
        [ProducesResponseType(typeof(ApiErrorResponse), StatusCodes.Status404NotFound)]
        [ProducesResponseType(typeof(ApiErrorResponse), StatusCodes.Status409Conflict)]
        [ProducesResponseType(StatusCodes.Status415UnsupportedMediaType)]
        [ProducesResponseType(typeof(ApiErrorResponse), StatusCodes.Status422UnprocessableEntity)]
        [ProducesResponseType(typeof(ApiErrorResponse), StatusCodes.Status500InternalServerError)]
        public async Task<IActionResult> Create([FromBody] CreateTimeSlotDto dto, CancellationToken cancellationToken = default)
        {
            _logger.LogInformation("API Request: create new time slot for employee with ID: {EmployeeId}", dto?.EmployeeID);
            var result = await _service.CreateAsync(dto, cancellationToken);
            return this.ToActionResult(result, _localizer);
        }

        /// <summary>
        /// Updates an existing time slot by its identifier.
        /// </summary>
        /// <param name="timeSlotId">The unique time slot identifier to update.</param>
        /// <param name="dto">Payload containing updated time slot data.</param>
        /// <param name="cancellationToken">Token used to cancel the asynchronous request.</param>
        /// <returns><c>true</c> on success, or an error response on failure.</returns>
        /// <remarks>Restricted to users in the <c>Admin</c> or <c>Employee</c> role.</remarks>
        /// <response code="200">Time slot updated successfully.</response>
        /// <response code="400">Invalid identifier, payload, or validation error.</response>
        /// <response code="401">Missing or invalid authentication token.</response>
        /// <response code="403">Authenticated user lacks required <c>Admin</c> or <c>Employee</c> role.</response>
        /// <response code="404">Time slot was not found.</response>
        /// <response code="409">Update overlaps or conflicts with an existing time slot or appointment.</response>
        /// <response code="415">Unsupported request content type. Only application/json is accepted.</response>
        /// <response code="422">Update violates a scheduling business rule.</response>
        /// <response code="500">Unexpected server or service failure.</response>
        [HttpPut("{timeSlotId:int}")]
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
        public async Task<IActionResult> Update(int timeSlotId, [FromBody] UpdateTimeSlotDto dto, CancellationToken cancellationToken = default)
        {
            _logger.LogInformation("API Request: update time slot with ID: {TimeSlotId}", timeSlotId);
            var result = await _service.UpdateAsync(timeSlotId, dto, cancellationToken);
            return this.ToActionResult(result, _localizer);
        }

        /// <summary>
        /// Toggles the availability status of an existing time slot.
        /// </summary>
        /// <param name="timeSlotId">The unique time slot identifier.</param>
        /// <param name="cancellationToken">Token used to cancel the asynchronous request.</param>
        /// <returns><c>true</c> on success, or an error response on failure.</returns>
        /// <remarks>Restricted to users in the <c>Admin</c> or <c>Employee</c> role.</remarks>
        /// <response code="200">Time slot availability toggled successfully.</response>
        /// <response code="400">Invalid time slot identifier or validation error.</response>
        /// <response code="401">Missing or invalid authentication token.</response>
        /// <response code="403">Authenticated user lacks required <c>Admin</c> or <c>Employee</c> role.</response>
        /// <response code="404">Time slot was not found.</response>
        /// <response code="409">Availability toggle conflicts with booked appointments or slot state.</response>
        /// <response code="422">Availability toggle violates a business rule.</response>
        /// <response code="500">Unexpected server or service failure.</response>
        [HttpPatch("{timeSlotId:int}/toggle-availability")]
        [Authorize(Roles = "Admin,Employee")]
        [ProducesResponseType(typeof(bool), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ApiErrorResponse), StatusCodes.Status400BadRequest)]
        [ProducesResponseType(typeof(ApiErrorResponse), StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(typeof(ApiErrorResponse), StatusCodes.Status403Forbidden)]
        [ProducesResponseType(typeof(ApiErrorResponse), StatusCodes.Status404NotFound)]
        [ProducesResponseType(typeof(ApiErrorResponse), StatusCodes.Status409Conflict)]
        [ProducesResponseType(typeof(ApiErrorResponse), StatusCodes.Status422UnprocessableEntity)]
        [ProducesResponseType(typeof(ApiErrorResponse), StatusCodes.Status500InternalServerError)]
        public async Task<IActionResult> ToggleAvailability(int timeSlotId, CancellationToken cancellationToken = default)
        {
            _logger.LogInformation("API Request: toggle availability status for ID: {TimeSlotId}", timeSlotId);
            var result = await _service.ToggleAvailabilityAsync(timeSlotId, cancellationToken);
            return this.ToActionResult(result, _localizer);
        }

        /// <summary>
        /// Deletes a time slot by its unique identifier.
        /// </summary>
        /// <param name="timeSlotId">The unique time slot identifier to delete.</param>
        /// <param name="cancellationToken">Token used to cancel the asynchronous request.</param>
        /// <returns><c>true</c> on success, or an error response on failure.</returns>
        /// <remarks>Restricted to users in the <c>Admin</c> role.</remarks>
        /// <response code="200">Time slot deleted successfully.</response>
        /// <response code="400">Invalid time slot identifier or validation error.</response>
        /// <response code="401">Missing or invalid authentication token.</response>
        /// <response code="403">Authenticated user lacks the <c>Admin</c> role.</response>
        /// <response code="404">Time slot was not found.</response>
        /// <response code="409">Deletion conflicts with existing appointments or current state.</response>
        /// <response code="422">Deletion violates a business rule.</response>
        /// <response code="500">Unexpected server or service failure.</response>
        [HttpDelete("{timeSlotId:int}")]
        [Authorize(Roles = "Admin")]
        [ProducesResponseType(typeof(bool), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ApiErrorResponse), StatusCodes.Status400BadRequest)]
        [ProducesResponseType(typeof(ApiErrorResponse), StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(typeof(ApiErrorResponse), StatusCodes.Status403Forbidden)]
        [ProducesResponseType(typeof(ApiErrorResponse), StatusCodes.Status404NotFound)]
        [ProducesResponseType(typeof(ApiErrorResponse), StatusCodes.Status409Conflict)]
        [ProducesResponseType(typeof(ApiErrorResponse), StatusCodes.Status422UnprocessableEntity)]
        [ProducesResponseType(typeof(ApiErrorResponse), StatusCodes.Status500InternalServerError)]
        public async Task<IActionResult> Delete(int timeSlotId, CancellationToken cancellationToken = default)
        {
            _logger.LogInformation("API Request: delete time slot with ID: {TimeSlotId}", timeSlotId);
            var result = await _service.DeleteAsync(timeSlotId, cancellationToken);
            return this.ToActionResult(result, _localizer);
        }
    }
}