using AppointmentManagement.API.Common.Responses;
using AppointmentManagement.API.Extensions;
using AppointmentManagement.Business.Common.Localization.EmployeeServices;
using AppointmentManagement.Business.Common.Pagination;
using AppointmentManagement.Business.DTOs.EmployeeServices;
using AppointmentManagement.Business.Interfaces.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Localization;
using System.ComponentModel.DataAnnotations;

namespace AppointmentManagement.API.Controllers
{
    /// <summary>
    /// Exposes endpoints for querying employee-service assignments, paging records,
    /// assigning services to employees, and removing assignments.
    /// </summary>
    /// <remarks>
    /// Base route: <c>api/employee-services</c>.
    /// All endpoints require authentication (<c>[Authorize]</c>), while paged queries and assignment
    /// mutations require the <c>Admin</c> role. Successful responses return data directly, while errors
    /// return localized <see cref="ApiErrorResponse"/> messages based on <c>Accept-Language</c> (<c>en</c> or <c>ar</c>).
    /// </remarks>
    [ApiController]
    [Route("api/employee-services")]
    [Authorize]
    [Produces("application/json")]
    public class EmployeeServicesController : ControllerBase
    {
        private readonly IEmployeeServiceAssignmentService _service;
        private readonly IStringLocalizer<EmployeeServiceMessages> _localizer;
        private readonly ILogger<EmployeeServicesController> _logger;

        /// <summary>
        /// Initializes a new instance of <see cref="EmployeeServicesController"/>.
        /// </summary>
        /// <param name="service">Service handling employee-service assignment operations.</param>
        /// <param name="localizer">Localizer providing employee-service response messages.</param>
        /// <param name="logger">Logger for recording incoming requests and diagnostics.</param>
        public EmployeeServicesController(
            IEmployeeServiceAssignmentService service,
            IStringLocalizer<EmployeeServiceMessages> localizer,
            ILogger<EmployeeServicesController> logger)
        {
            _service = service;
            _localizer = localizer;
            _logger = logger;
        }

        // ================================
        // Read Endpoints
        // ================================

        /// <summary>
        /// Retrieves all services assigned to a specific employee.
        /// </summary>
        /// <param name="employeeId">The unique employee identifier.</param>
        /// <param name="cancellationToken">Token used to cancel the asynchronous request.</param>
        /// <returns>The assigned services collection on success, or an error response on failure.</returns>
        /// <response code="200">Assigned services retrieved successfully.</response>
        /// <response code="400">Invalid employee identifier or validation error.</response>
        /// <response code="401">Missing or invalid authentication token.</response>
        /// <response code="404">Employee was not found.</response>
        /// <response code="500">Unexpected server or service failure.</response>
        [HttpGet("employee/{employeeId:int}/services")]
        [ProducesResponseType(typeof(IEnumerable<EmployeeServiceDto>), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ApiErrorResponse), StatusCodes.Status400BadRequest)]
        [ProducesResponseType(typeof(ApiErrorResponse), StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(typeof(ApiErrorResponse), StatusCodes.Status404NotFound)]
        [ProducesResponseType(typeof(ApiErrorResponse), StatusCodes.Status500InternalServerError)]
        public async Task<IActionResult> GetServicesByEmployeeId(int employeeId, CancellationToken cancellationToken = default)
        {
            var result = await _service.GetServicesByEmployeeIdAsync(employeeId, cancellationToken);
            return this.ToActionResult(result, _localizer);
        }

        /// <summary>
        /// Retrieves all employees assigned to a specific service.
        /// </summary>
        /// <param name="serviceId">The unique service identifier.</param>
        /// <param name="cancellationToken">Token used to cancel the asynchronous request.</param>
        /// <returns>The assigned employees collection on success, or an error response on failure.</returns>
        /// <response code="200">Assigned employees retrieved successfully.</response>
        /// <response code="400">Invalid service identifier or validation error.</response>
        /// <response code="401">Missing or invalid authentication token.</response>
        /// <response code="404">Service was not found.</response>
        /// <response code="500">Unexpected server or service failure.</response>
        [HttpGet("service/{serviceId:int}/employees")]
        [ProducesResponseType(typeof(IEnumerable<EmployeeServiceDto>), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ApiErrorResponse), StatusCodes.Status400BadRequest)]
        [ProducesResponseType(typeof(ApiErrorResponse), StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(typeof(ApiErrorResponse), StatusCodes.Status404NotFound)]
        [ProducesResponseType(typeof(ApiErrorResponse), StatusCodes.Status500InternalServerError)]
        public async Task<IActionResult> GetEmployeesByServiceId(int serviceId, CancellationToken cancellationToken = default)
        {
            var result = await _service.GetEmployeesByServiceIdAsync(serviceId, cancellationToken);
            return this.ToActionResult(result, _localizer);
        }

        /// <summary>
        /// Retrieves a paginated list of employee-service assignments.
        /// </summary>
        /// <param name="pageNumber">1-based page number (default is <c>1</c>).</param>
        /// <param name="pageSize">Items per page between <c>1</c> and <c>100</c> (default is <c>20</c>).</param>
        /// <param name="cancellationToken">Token used to cancel the asynchronous request.</param>
        /// <returns>A <see cref="PagedResult{T}"/> of employee-service assignments on success, or an error response on failure.</returns>
        /// <remarks>Restricted to users in the <c>Admin</c> role.</remarks>
        /// <response code="200">Paginated employee-service assignments retrieved successfully.</response>
        /// <response code="400">Pagination parameters are out of range or invalid.</response>
        /// <response code="401">Missing or invalid authentication token.</response>
        /// <response code="403">Authenticated user lacks the <c>Admin</c> role.</response>
        /// <response code="500">Unexpected server or service failure.</response>
        [HttpGet("paged")]
        [Authorize(Roles = "Admin")]
        [ProducesResponseType(typeof(PagedResult<EmployeeServiceDetailsDto>), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ApiErrorResponse), StatusCodes.Status400BadRequest)]
        [ProducesResponseType(typeof(ApiErrorResponse), StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(typeof(ApiErrorResponse), StatusCodes.Status403Forbidden)]
        [ProducesResponseType(typeof(ApiErrorResponse), StatusCodes.Status500InternalServerError)]
        public async Task<IActionResult> GetPage(
           [FromQuery, Range(1, int.MaxValue)] int pageNumber = 1,
           [FromQuery, Range(1, 100)] int pageSize = 20,
           CancellationToken cancellationToken = default)
        {
            _logger.LogInformation("API Request: Fetching employee services page. PageNumber: {PageNumber}, PageSize: {PageSize}", pageNumber, pageSize);

            var result = await _service.GetPageAsync(pageNumber, pageSize, cancellationToken);
            return this.ToActionResult(result, _localizer);
        }

        // ================================
        // Write Endpoints
        // ================================

        /// <summary>
        /// Assigns a service to an employee.
        /// </summary>
        /// <param name="dto">Payload containing the employee and service identifiers to link.</param>
        /// <param name="cancellationToken">Token used to cancel the asynchronous request.</param>
        /// <returns>The created assignment or operation result on success, or an error response on failure.</returns>
        /// <remarks>Restricted to users in the <c>Admin</c> role.</remarks>
        /// <response code="201">Service assigned to employee successfully.</response>
        /// <response code="400">Invalid request payload or validation failure.</response>
        /// <response code="401">Missing or invalid authentication token.</response>
        /// <response code="403">Authenticated user lacks the <c>Admin</c> role.</response>
        /// <response code="404">Employee or service was not found.</response>
        /// <response code="409">Assignment already exists or conflicts with an existing record.</response>
        /// <response code="415">Unsupported request content type. Only application/json is accepted.</response>
        /// <response code="422">Request violates a business rule.</response>
        /// <response code="500">Unexpected server or service failure.</response>
        [HttpPost("assign")]
        [Authorize(Roles = "Admin")]
        [Consumes("application/json")]
        [ProducesResponseType(typeof(EmployeeServiceDto), StatusCodes.Status201Created)]
        [ProducesResponseType(typeof(ApiErrorResponse), StatusCodes.Status400BadRequest)]
        [ProducesResponseType(typeof(ApiErrorResponse), StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(typeof(ApiErrorResponse), StatusCodes.Status403Forbidden)]
        [ProducesResponseType(typeof(ApiErrorResponse), StatusCodes.Status404NotFound)]
        [ProducesResponseType(typeof(ApiErrorResponse), StatusCodes.Status409Conflict)]
        [ProducesResponseType(StatusCodes.Status415UnsupportedMediaType)]
        [ProducesResponseType(typeof(ApiErrorResponse), StatusCodes.Status422UnprocessableEntity)]
        [ProducesResponseType(typeof(ApiErrorResponse), StatusCodes.Status500InternalServerError)]
        public async Task<IActionResult> AssignServiceToEmployee([FromBody] AssignServiceToEmployeeDto dto, CancellationToken cancellationToken = default)
        {
            _logger.LogInformation("API Request: Assign Service ID: {ServiceId} to Employee ID: {EmployeeId}", dto?.ServiceID, dto?.EmployeeID);
            var result = await _service.AssignServiceToEmployeeAsync(dto, cancellationToken);
            return this.ToActionResult(result, _localizer);
        }

        /// <summary>
        /// Removes an assigned service from an employee.
        /// </summary>
        /// <param name="employeeId">The unique employee identifier.</param>
        /// <param name="serviceId">The unique service identifier.</param>
        /// <param name="cancellationToken">Token used to cancel the asynchronous request.</param>
        /// <returns><c>true</c> on success, or an error response on failure.</returns>
        /// <remarks>Restricted to users in the <c>Admin</c> role.</remarks>
        /// <response code="200">Service removed from employee successfully.</response>
        /// <response code="400">Invalid employee or service identifier.</response>
        /// <response code="401">Missing or invalid authentication token.</response>
        /// <response code="403">Authenticated user lacks the <c>Admin</c> role.</response>
        /// <response code="404">Assignment, employee, or service was not found.</response>
        /// <response code="409">Removal conflicts with dependent records or current state.</response>
        /// <response code="422">Removal violates a business rule.</response>
        /// <response code="500">Unexpected server or service failure.</response>
        [HttpDelete("employee/{employeeId:int}/service/{serviceId:int}")]
        [Authorize(Roles = "Admin")]
        [ProducesResponseType(typeof(bool), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ApiErrorResponse), StatusCodes.Status400BadRequest)]
        [ProducesResponseType(typeof(ApiErrorResponse), StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(typeof(ApiErrorResponse), StatusCodes.Status403Forbidden)]
        [ProducesResponseType(typeof(ApiErrorResponse), StatusCodes.Status404NotFound)]
        [ProducesResponseType(typeof(ApiErrorResponse), StatusCodes.Status409Conflict)]
        [ProducesResponseType(typeof(ApiErrorResponse), StatusCodes.Status422UnprocessableEntity)]
        [ProducesResponseType(typeof(ApiErrorResponse), StatusCodes.Status500InternalServerError)]
        public async Task<IActionResult> RemoveServiceFromEmployee(int employeeId, int serviceId, CancellationToken cancellationToken = default)
        {
            _logger.LogInformation("API Request: Remove Service ID: {ServiceId} from Employee ID: {EmployeeId}", serviceId, employeeId);
            var result = await _service.RemoveServiceFromEmployeeAsync(employeeId, serviceId, cancellationToken);
            return this.ToActionResult(result, _localizer);
        }
    }
}