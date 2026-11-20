using AppointmentManagement.API.Common.Responses;
using AppointmentManagement.API.Extensions;
using AppointmentManagement.Business.Common.Localization.Employees;
using AppointmentManagement.Business.Common.Pagination;
using AppointmentManagement.Business.DTOs.Employees;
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
    /// Exposes endpoints for retrieving, creating, updating, and soft-deleting employees.
    /// </summary>
    /// <remarks>
    /// Base route: <c>api/employees</c>.
    /// All endpoints require authentication (<c>[Authorize]</c>), while detailed views, pagination,
    /// and write operations require the <c>Admin</c> role.
    /// Successful responses return the requested data directly, while service errors return localized
    /// <see cref="ApiErrorResponse"/> messages based on the <c>Accept-Language</c> header (<c>en</c> or <c>ar</c>).
    /// </remarks>
    [Route("api/employees")]
    [ApiController]
    [Authorize]
    [Produces("application/json")]
    public class EmployeesController : ControllerBase
    {
        private readonly IEmployeeService _service;
        private readonly IStringLocalizer<EmployeeMessages> _localizer;
        private readonly ILogger<EmployeesController> _logger;

        /// <summary>
        /// Initializes a new instance of <see cref="EmployeesController"/>.
        /// </summary>
        /// <param name="service">Service handling employee business operations.</param>
        /// <param name="localizer">Localizer providing employee-specific response messages.</param>
        /// <param name="logger">Logger for recording incoming requests and diagnostics.</param>
        public EmployeesController(
            IEmployeeService service,
            IStringLocalizer<EmployeeMessages> localizer,
            ILogger<EmployeesController> logger)
        {
            _service = service;
            _localizer = localizer;
            _logger = logger;
        }

        // ================================
        // Read Operations
        // ================================

        /// <summary>
        /// Retrieves basic employee information by identifier.
        /// </summary>
        /// <param name="id">The unique employee identifier.</param>
        /// <param name="cancellationToken">Token used to cancel the asynchronous request.</param>
        /// <returns>The <see cref="EmployeeDto"/> on success, or an error response on failure.</returns>
        /// <response code="200">Employee retrieved successfully.</response>
        /// <response code="400">Invalid identifier or validation error.</response>
        /// <response code="401">Missing or invalid authentication token.</response>
        /// <response code="404">Employee was not found.</response>
        /// <response code="500">Unexpected server or service failure.</response>
        [HttpGet("{id:int}")]
        [ProducesResponseType(typeof(EmployeeDto), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ApiErrorResponse), StatusCodes.Status400BadRequest)]
        [ProducesResponseType(typeof(ApiErrorResponse), StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(typeof(ApiErrorResponse), StatusCodes.Status404NotFound)]
        [ProducesResponseType(typeof(ApiErrorResponse), StatusCodes.Status500InternalServerError)]
        public async Task<IActionResult> GetByIdAsync(int id, CancellationToken cancellationToken = default)
        {
            _logger.LogInformation("API Request: Fetching employee with ID: {EmployeeId}", id);

            var result = await _service.GetByIdAsync(id, cancellationToken);
            return this.ToActionResult(result, _localizer);
        }

        /// <summary>
        /// Retrieves extended details for an employee by identifier.
        /// </summary>
        /// <param name="id">The unique employee identifier.</param>
        /// <param name="cancellationToken">Token used to cancel the asynchronous request.</param>
        /// <returns>The <see cref="EmployeeDetailsDto"/> on success, or an error response on failure.</returns>
        /// <remarks>Restricted to users in the <c>Admin</c> role.</remarks>
        /// <response code="200">Employee details retrieved successfully.</response>
        /// <response code="400">Invalid identifier or validation error.</response>
        /// <response code="401">Missing or invalid authentication token.</response>
        /// <response code="403">Authenticated user lacks the <c>Admin</c> role.</response>
        /// <response code="404">Employee was not found.</response>
        /// <response code="500">Unexpected server or service failure.</response>
        [HttpGet("{id:int}/details")]
        [Authorize(Roles = "Admin")]
        [ProducesResponseType(typeof(EmployeeDetailsDto), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ApiErrorResponse), StatusCodes.Status400BadRequest)]
        [ProducesResponseType(typeof(ApiErrorResponse), StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(typeof(ApiErrorResponse), StatusCodes.Status403Forbidden)]
        [ProducesResponseType(typeof(ApiErrorResponse), StatusCodes.Status404NotFound)]
        [ProducesResponseType(typeof(ApiErrorResponse), StatusCodes.Status500InternalServerError)]
        public async Task<IActionResult> GetDetailsByIdAsync(int id, CancellationToken cancellationToken = default)
        {
            _logger.LogInformation("API Request: Admin fetching details for employee ID: {EmployeeId}", id);

            var result = await _service.GetDetailsByIdAsync(id, cancellationToken);
            return this.ToActionResult(result, _localizer);
        }

        /// <summary>
        /// Retrieves a paginated list of employees.
        /// </summary>
        /// <param name="pageNumber">1-based page number (default is <c>1</c>).</param>
        /// <param name="pageSize">Items per page between <c>1</c> and <c>100</c> (default is <c>20</c>).</param>
        /// <param name="cancellationToken">Token used to cancel the asynchronous request.</param>
        /// <returns>A <see cref="PagedResult{T}"/> of <see cref="EmployeeDto"/> on success, or an error response on failure.</returns>
        /// <remarks>Restricted to users in the <c>Admin</c> role.</remarks>
        /// <response code="200">Paginated employees retrieved successfully.</response>
        /// <response code="400">Pagination parameters are out of range or invalid.</response>
        /// <response code="401">Missing or invalid authentication token.</response>
        /// <response code="403">Authenticated user lacks the <c>Admin</c> role.</response>
        /// <response code="500">Unexpected server or service failure.</response>
        [HttpGet("paged")]
        [Authorize(Roles = "Admin")]
        [ProducesResponseType(typeof(PagedResult<EmployeeDto>), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ApiErrorResponse), StatusCodes.Status400BadRequest)]
        [ProducesResponseType(typeof(ApiErrorResponse), StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(typeof(ApiErrorResponse), StatusCodes.Status403Forbidden)]
        [ProducesResponseType(typeof(ApiErrorResponse), StatusCodes.Status500InternalServerError)]
        public async Task<IActionResult> GetPageAsync(
            [FromQuery, Range(1, int.MaxValue)] int pageNumber = 1,
            [FromQuery, Range(1, 100)] int pageSize = 20,
            CancellationToken cancellationToken = default)
        {
            _logger.LogInformation("API Request: Fetching employees page. PageNumber: {PageNumber}, PageSize: {PageSize}", pageNumber, pageSize);

            var result = await _service.GetPageAsync(pageNumber, pageSize, cancellationToken);
            return this.ToActionResult(result, _localizer);
        }

        // ================================
        // Write Operations
        // ================================

        /// <summary>
        /// Creates a new employee record.
        /// </summary>
        /// <param name="dto">Payload containing employee creation details.</param>
        /// <param name="cancellationToken">Token used to cancel the asynchronous request.</param>
        /// <returns>The created <see cref="EmployeeDto"/> on success, or an error response on failure.</returns>
        /// <remarks>Restricted to users in the <c>Admin</c> role.</remarks>
        /// <response code="201">Employee created successfully.</response>
        /// <response code="400">Invalid request payload or validation failure.</response>
        /// <response code="401">Missing or invalid authentication token.</response>
        /// <response code="403">Authenticated user lacks the <c>Admin</c> role.</response>
        /// <response code="404">Referenced person or related resource was not found.</response>
        /// <response code="409">Employee record conflicts with an existing person or constraint.</response>
        /// <response code="415">Unsupported request content type. Only application/json is accepted.</response>
        /// <response code="422">Request violates an employee business rule.</response>
        /// <response code="500">Unexpected server or service failure.</response>
        [HttpPost]
        [Authorize(Roles = "Admin")]
        [Consumes("application/json")]
        [ProducesResponseType(typeof(EmployeeDto), StatusCodes.Status201Created)]
        [ProducesResponseType(typeof(ApiErrorResponse), StatusCodes.Status400BadRequest)]
        [ProducesResponseType(typeof(ApiErrorResponse), StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(typeof(ApiErrorResponse), StatusCodes.Status403Forbidden)]
        [ProducesResponseType(typeof(ApiErrorResponse), StatusCodes.Status404NotFound)]
        [ProducesResponseType(typeof(ApiErrorResponse), StatusCodes.Status409Conflict)]
        [ProducesResponseType(StatusCodes.Status415UnsupportedMediaType)]
        [ProducesResponseType(typeof(ApiErrorResponse), StatusCodes.Status422UnprocessableEntity)]
        [ProducesResponseType(typeof(ApiErrorResponse), StatusCodes.Status500InternalServerError)]
        public async Task<IActionResult> CreateAsync([FromBody] CreateEmployeeDto dto, CancellationToken cancellationToken = default)
        {
            _logger.LogInformation("API Request: Creating new employee for PersonId: {PersonId}", dto.PersonId);

            var result = await _service.CreateAsync(dto, cancellationToken);
            return this.ToActionResult(result, _localizer);
        }

        /// <summary>
        /// Updates an existing employee by identifier.
        /// </summary>
        /// <param name="employeeId">The unique employee identifier to update.</param>
        /// <param name="dto">Payload containing updated employee information.</param>
        /// <param name="cancellationToken">Token used to cancel the asynchronous request.</param>
        /// <returns><c>true</c> on success, or an error response on failure.</returns>
        /// <remarks>Restricted to users in the <c>Admin</c> role.</remarks>
        /// <response code="200">Employee updated successfully.</response>
        /// <response code="400">Invalid identifier, payload, or validation error.</response>
        /// <response code="401">Missing or invalid authentication token.</response>
        /// <response code="403">Authenticated user lacks the <c>Admin</c> role.</response>
        /// <response code="404">Employee or a referenced resource was not found.</response>
        /// <response code="409">Update conflicts with an existing record or constraint.</response>
        /// <response code="415">Unsupported request content type. Only application/json is accepted.</response>
        /// <response code="422">Update violates an employee business rule.</response>
        /// <response code="500">Unexpected server or service failure.</response>
        [HttpPut("{employeeId:int}")]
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
        public async Task<IActionResult> UpdateAsync(int employeeId, [FromBody] UpdateEmployeeDto dto, CancellationToken cancellationToken = default)
        {
            _logger.LogInformation("API Request: Updating employee with ID: {EmployeeId}", employeeId);

            var result = await _service.UpdateAsync(employeeId, dto, cancellationToken);
            return this.ToActionResult(result, _localizer);
        }

        /// <summary>
        /// Soft-deletes an existing employee by identifier.
        /// </summary>
        /// <param name="employeeId">The unique employee identifier to soft-delete.</param>
        /// <param name="cancellationToken">Token used to cancel the asynchronous request.</param>
        /// <returns><c>true</c> on success, or an error response on failure.</returns>
        /// <remarks>
        /// Restricted to users in the <c>Admin</c> role.
        /// Marks the employee record as deleted without removing it from storage.
        /// </remarks>
        /// <response code="200">Employee soft-deleted successfully.</response>
        /// <response code="400">Invalid identifier or validation error.</response>
        /// <response code="401">Missing or invalid authentication token.</response>
        /// <response code="403">Authenticated user lacks the <c>Admin</c> role.</response>
        /// <response code="404">Employee was not found.</response>
        /// <response code="500">Unexpected server or service failure.</response>
        [HttpDelete("{employeeId:int}")]
        [Authorize(Roles = "Admin")]
        [ProducesResponseType(typeof(bool), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ApiErrorResponse), StatusCodes.Status400BadRequest)]
        [ProducesResponseType(typeof(ApiErrorResponse), StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(typeof(ApiErrorResponse), StatusCodes.Status403Forbidden)]
        [ProducesResponseType(typeof(ApiErrorResponse), StatusCodes.Status404NotFound)]
        [ProducesResponseType(typeof(ApiErrorResponse), StatusCodes.Status500InternalServerError)]
        public async Task<IActionResult> DeleteAsync(int employeeId, CancellationToken cancellationToken = default)
        {
            _logger.LogWarning("API Request: Soft-deleting employee with ID: {EmployeeId}", employeeId);

            var result = await _service.DeleteAsync(employeeId, cancellationToken);
            return this.ToActionResult(result, _localizer);
        }
    }
}