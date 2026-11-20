using AppointmentManagement.API.Common.Responses;
using AppointmentManagement.API.Extensions;
using AppointmentManagement.Business.Common.Localization.Services;
using AppointmentManagement.Business.Common.Pagination;
using AppointmentManagement.Business.DTOs.Services;
using AppointmentManagement.Business.Interfaces.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Localization;
using System.ComponentModel.DataAnnotations;

namespace AppointmentManagement.API.Controllers
{
    /// <summary>
    /// Exposes endpoints for retrieving, creating, updating, toggling active state, and soft-deleting services.
    /// </summary>
    /// <remarks>
    /// Base route: <c>api/services</c>.
    /// All endpoints require authentication (<c>[Authorize]</c>), while detailed queries and all write
    /// operations require the <c>Admin</c> role. Successful responses return data directly, while errors
    /// return localized <see cref="ApiErrorResponse"/> messages based on <c>Accept-Language</c> (<c>en</c> or <c>ar</c>).
    /// </remarks>
    [ApiController]
    [Route("api/services")]
    [Authorize]
    [Produces("application/json")]
    public class ServicesController : ControllerBase
    {
        private readonly IServiceService _service;
        private readonly IStringLocalizer<ServiceMessages> _localizer;
        private readonly ILogger<ServicesController> _logger;

        /// <summary>
        /// Initializes a new instance of <see cref="ServicesController"/>.
        /// </summary>
        /// <param name="service">Service handling catalog service business operations.</param>
        /// <param name="localizer">Localizer providing service-specific response messages.</param>
        /// <param name="logger">Logger for recording incoming requests and diagnostics.</param>
        public ServicesController(
            IServiceService service,
            IStringLocalizer<ServiceMessages> localizer,
            ILogger<ServicesController> logger)
        {
            _service = service;
            _localizer = localizer;
            _logger = logger;
        }

        // ================================
        // Read Operations
        // ================================

        /// <summary>
        /// Retrieves a service by its unique identifier.
        /// </summary>
        /// <param name="id">The unique service identifier.</param>
        /// <param name="cancellationToken">Token used to cancel the asynchronous request.</param>
        /// <returns>The <see cref="ServiceDto"/> on success, or an error response on failure.</returns>
        /// <response code="200">Service retrieved successfully.</response>
        /// <response code="400">Invalid service identifier or validation error.</response>
        /// <response code="401">Missing or invalid authentication token.</response>
        /// <response code="404">Service was not found.</response>
        /// <response code="500">Unexpected server or service failure.</response>
        [HttpGet("{id:int}")]
        [ProducesResponseType(typeof(ServiceDto), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ApiErrorResponse), StatusCodes.Status400BadRequest)]
        [ProducesResponseType(typeof(ApiErrorResponse), StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(typeof(ApiErrorResponse), StatusCodes.Status404NotFound)]
        [ProducesResponseType(typeof(ApiErrorResponse), StatusCodes.Status500InternalServerError)]
        public async Task<IActionResult> GetById(int id, CancellationToken cancellationToken = default)
        {
            _logger.LogInformation("API Request: Get service by ID: {ServiceId}", id);
            var result = await _service.GetByIdAsync(id, cancellationToken);
            return this.ToActionResult(result, _localizer);
        }

        /// <summary>
        /// Retrieves a service by its name.
        /// </summary>
        /// <param name="serviceName">The name of the service.</param>
        /// <param name="cancellationToken">Token used to cancel the asynchronous request.</param>
        /// <returns>The <see cref="ServiceDto"/> on success, or an error response on failure.</returns>
        /// <response code="200">Service retrieved successfully.</response>
        /// <response code="400">Missing or invalid service name.</response>
        /// <response code="401">Missing or invalid authentication token.</response>
        /// <response code="404">No service found with the specified name.</response>
        /// <response code="500">Unexpected server or service failure.</response>
        [HttpGet("by-servicename")]
        [ProducesResponseType(typeof(ServiceDto), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ApiErrorResponse), StatusCodes.Status400BadRequest)]
        [ProducesResponseType(typeof(ApiErrorResponse), StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(typeof(ApiErrorResponse), StatusCodes.Status404NotFound)]
        [ProducesResponseType(typeof(ApiErrorResponse), StatusCodes.Status500InternalServerError)]
        public async Task<IActionResult> GetByServiceName([FromQuery] string serviceName, CancellationToken cancellationToken = default)
        {
            _logger.LogInformation("API Request: Get service by Name: {ServiceName}", serviceName);
            var result = await _service.GetByServiceNameAsync(serviceName, cancellationToken);
            return this.ToActionResult(result, _localizer);
        }

        /// <summary>
        /// Retrieves extended details for a service by its unique identifier.
        /// </summary>
        /// <param name="id">The unique service identifier.</param>
        /// <param name="cancellationToken">Token used to cancel the asynchronous request.</param>
        /// <returns>The <see cref="ServiceDetailsDto"/> on success, or an error response on failure.</returns>
        /// <remarks>Restricted to users in the <c>Admin</c> role.</remarks>
        /// <response code="200">Service details retrieved successfully.</response>
        /// <response code="400">Invalid service identifier or validation error.</response>
        /// <response code="401">Missing or invalid authentication token.</response>
        /// <response code="403">Authenticated user lacks the <c>Admin</c> role.</response>
        /// <response code="404">Service was not found.</response>
        /// <response code="500">Unexpected server or service failure.</response>
        [HttpGet("{id:int}/details")]
        [Authorize(Roles = "Admin")]
        [ProducesResponseType(typeof(ServiceDetailsDto), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ApiErrorResponse), StatusCodes.Status400BadRequest)]
        [ProducesResponseType(typeof(ApiErrorResponse), StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(typeof(ApiErrorResponse), StatusCodes.Status403Forbidden)]
        [ProducesResponseType(typeof(ApiErrorResponse), StatusCodes.Status404NotFound)]
        [ProducesResponseType(typeof(ApiErrorResponse), StatusCodes.Status500InternalServerError)]
        public async Task<IActionResult> GetDetailsById(int id, CancellationToken cancellationToken = default)
        {
            _logger.LogInformation("API Request: Get service details by ID: {ServiceId}", id);
            var result = await _service.GetDetailsByIdAsync(id, cancellationToken);
            return this.ToActionResult(result, _localizer);
        }

        /// <summary>
        /// Retrieves extended details for a service by its name.
        /// </summary>
        /// <param name="serviceName">The name of the service.</param>
        /// <param name="cancellationToken">Token used to cancel the asynchronous request.</param>
        /// <returns>The <see cref="ServiceDetailsDto"/> on success, or an error response on failure.</returns>
        /// <remarks>Restricted to users in the <c>Admin</c> role.</remarks>
        /// <response code="200">Service details retrieved successfully.</response>
        /// <response code="400">Missing or invalid service name.</response>
        /// <response code="401">Missing or invalid authentication token.</response>
        /// <response code="403">Authenticated user lacks the <c>Admin</c> role.</response>
        /// <response code="404">No service found with the specified name.</response>
        /// <response code="500">Unexpected server or service failure.</response>
        [HttpGet("details-by-servicename")]
        [Authorize(Roles = "Admin")]
        [ProducesResponseType(typeof(ServiceDetailsDto), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ApiErrorResponse), StatusCodes.Status400BadRequest)]
        [ProducesResponseType(typeof(ApiErrorResponse), StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(typeof(ApiErrorResponse), StatusCodes.Status403Forbidden)]
        [ProducesResponseType(typeof(ApiErrorResponse), StatusCodes.Status404NotFound)]
        [ProducesResponseType(typeof(ApiErrorResponse), StatusCodes.Status500InternalServerError)]
        public async Task<IActionResult> GetDetailsByServiceName([FromQuery] string serviceName, CancellationToken cancellationToken = default)
        {
            _logger.LogInformation("API Request: Get service details by Name: {ServiceName}", serviceName);
            var result = await _service.GetDetailsByServiceNameAsync(serviceName, cancellationToken);
            return this.ToActionResult(result, _localizer);
        }

        /// <summary>
        /// Retrieves a paginated list of services.
        /// </summary>
        /// <param name="pageNumber">1-based page number (default is <c>1</c>).</param>
        /// <param name="pageSize">Items per page between <c>1</c> and <c>100</c> (default is <c>20</c>).</param>
        /// <param name="cancellationToken">Token used to cancel the asynchronous request.</param>
        /// <returns>A <see cref="PagedResult{T}"/> of <see cref="ServiceDto"/> on success, or an error response on failure.</returns>
        /// <response code="200">Paginated services retrieved successfully.</response>
        /// <response code="400">Pagination parameters are out of range or invalid.</response>
        /// <response code="401">Missing or invalid authentication token.</response>
        /// <response code="500">Unexpected server or service failure.</response>
        [HttpGet("paged")]
        [ProducesResponseType(typeof(PagedResult<ServiceDto>), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ApiErrorResponse), StatusCodes.Status400BadRequest)]
        [ProducesResponseType(typeof(ApiErrorResponse), StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(typeof(ApiErrorResponse), StatusCodes.Status500InternalServerError)]
        public async Task<IActionResult> GetPage(
            [FromQuery, Range(1, int.MaxValue)] int pageNumber = 1,
            [FromQuery, Range(1, 100)] int pageSize = 20,
            CancellationToken cancellationToken = default)
        {
            _logger.LogInformation("API Request: Get paged services. PageNumber: {PageNumber}, PageSize: {PageSize}", pageNumber, pageSize);
            var result = await _service.GetPageAsync(pageNumber, pageSize, cancellationToken);
            return this.ToActionResult(result, _localizer);
        }

        // ================================
        // Write Operations
        // ================================

        /// <summary>
        /// Creates a new service.
        /// </summary>
        /// <param name="dto">Payload containing service creation details.</param>
        /// <param name="cancellationToken">Token used to cancel the asynchronous request.</param>
        /// <returns>The created <see cref="ServiceDto"/> on success, or an error response on failure.</returns>
        /// <remarks>Restricted to users in the <c>Admin</c> role.</remarks>
        /// <response code="201">Service created successfully.</response>
        /// <response code="400">Invalid request payload or validation failure.</response>
        /// <response code="401">Missing or invalid authentication token.</response>
        /// <response code="403">Authenticated user lacks the <c>Admin</c> role.</response>
        /// <response code="409">Service name already exists or conflicts with an existing record.</response>
        /// <response code="415">Unsupported request content type. Only application/json is accepted.</response>
        /// <response code="422">Request violates a service business rule.</response>
        /// <response code="500">Unexpected server or service failure.</response>
        [HttpPost]
        [Authorize(Roles = "Admin")]
        [Consumes("application/json")]
        [ProducesResponseType(typeof(ServiceDto), StatusCodes.Status201Created)]
        [ProducesResponseType(typeof(ApiErrorResponse), StatusCodes.Status400BadRequest)]
        [ProducesResponseType(typeof(ApiErrorResponse), StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(typeof(ApiErrorResponse), StatusCodes.Status403Forbidden)]
        [ProducesResponseType(typeof(ApiErrorResponse), StatusCodes.Status409Conflict)]
        [ProducesResponseType(StatusCodes.Status415UnsupportedMediaType)]
        [ProducesResponseType(typeof(ApiErrorResponse), StatusCodes.Status422UnprocessableEntity)]
        [ProducesResponseType(typeof(ApiErrorResponse), StatusCodes.Status500InternalServerError)]
        public async Task<IActionResult> Create([FromBody] CreateServiceDto dto, CancellationToken cancellationToken = default)
        {
            _logger.LogInformation("API Request: Create a new service with Name: {ServiceName}", dto?.ServiceName);
            var result = await _service.CreateAsync(dto, cancellationToken);
            return this.ToActionResult(result, _localizer);
        }

        /// <summary>
        /// Updates an existing service by its unique identifier.
        /// </summary>
        /// <param name="serviceId">The unique service identifier to update.</param>
        /// <param name="dto">Payload containing updated service data.</param>
        /// <param name="cancellationToken">Token used to cancel the asynchronous request.</param>
        /// <returns><c>true</c> on success, or an error response on failure.</returns>
        /// <remarks>Restricted to users in the <c>Admin</c> role.</remarks>
        /// <response code="200">Service updated successfully.</response>
        /// <response code="400">Invalid identifier, payload, or validation error.</response>
        /// <response code="401">Missing or invalid authentication token.</response>
        /// <response code="403">Authenticated user lacks the <c>Admin</c> role.</response>
        /// <response code="404">Service was not found.</response>
        /// <response code="409">Update conflicts with an existing service name or constraint.</response>
        /// <response code="415">Unsupported request content type. Only application/json is accepted.</response>
        /// <response code="422">Update violates a service business rule.</response>
        /// <response code="500">Unexpected server or service failure.</response>
        [HttpPut("{serviceId:int}")]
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
        public async Task<IActionResult> Update(int serviceId, [FromBody] UpdateServiceDto dto, CancellationToken cancellationToken = default)
        {
            _logger.LogInformation("API Request: Update service with ID: {ServiceId}", serviceId);
            var result = await _service.UpdateAsync(serviceId, dto, cancellationToken);
            return this.ToActionResult(result, _localizer);
        }

        /// <summary>
        /// Toggles the active status of an existing service.
        /// </summary>
        /// <param name="serviceId">The unique service identifier.</param>
        /// <param name="cancellationToken">Token used to cancel the asynchronous request.</param>
        /// <returns><c>true</c> on success, or an error response on failure.</returns>
        /// <remarks>Restricted to users in the <c>Admin</c> role.</remarks>
        /// <response code="200">Service active status toggled successfully.</response>
        /// <response code="400">Invalid service identifier or validation error.</response>
        /// <response code="401">Missing or invalid authentication token.</response>
        /// <response code="403">Authenticated user lacks the <c>Admin</c> role.</response>
        /// <response code="404">Service was not found.</response>
        /// <response code="409">Status toggle conflicts with current service state.</response>
        /// <response code="422">Status toggle violates a service business rule.</response>
        /// <response code="500">Unexpected server or service failure.</response>
        [HttpPatch("{serviceId:int}")]
        [Authorize(Roles = "Admin")]
        [ProducesResponseType(typeof(bool), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ApiErrorResponse), StatusCodes.Status400BadRequest)]
        [ProducesResponseType(typeof(ApiErrorResponse), StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(typeof(ApiErrorResponse), StatusCodes.Status403Forbidden)]
        [ProducesResponseType(typeof(ApiErrorResponse), StatusCodes.Status404NotFound)]
        [ProducesResponseType(typeof(ApiErrorResponse), StatusCodes.Status409Conflict)]
        [ProducesResponseType(typeof(ApiErrorResponse), StatusCodes.Status422UnprocessableEntity)]
        [ProducesResponseType(typeof(ApiErrorResponse), StatusCodes.Status500InternalServerError)]
        public async Task<IActionResult> ToggleActiveStatus(int serviceId, CancellationToken cancellationToken = default)
        {
            _logger.LogInformation("API Request: Toggle active status for service with ID: {ServiceId}", serviceId);
            var result = await _service.ToggleActiveStatusAsync(serviceId, cancellationToken);
            return this.ToActionResult(result, _localizer);
        }

        /// <summary>
        /// Soft-deletes an existing service by its unique identifier.
        /// </summary>
        /// <param name="serviceId">The unique service identifier to soft-delete.</param>
        /// <param name="cancellationToken">Token used to cancel the asynchronous request.</param>
        /// <returns><c>true</c> on success, or an error response on failure.</returns>
        /// <remarks>
        /// Restricted to users in the <c>Admin</c> role.
        /// Marks the service record as deleted without removing it from storage.
        /// </remarks>
        /// <response code="200">Service soft-deleted successfully.</response>
        /// <response code="400">Invalid service identifier or validation error.</response>
        /// <response code="401">Missing or invalid authentication token.</response>
        /// <response code="403">Authenticated user lacks the <c>Admin</c> role.</response>
        /// <response code="404">Service was not found.</response>
        /// <response code="409">Deletion conflicts with dependent records or current state.</response>
        /// <response code="422">Deletion violates a service business rule.</response>
        /// <response code="500">Unexpected server or service failure.</response>
        [HttpDelete("{serviceId:int}")]
        [Authorize(Roles = "Admin")]
        [ProducesResponseType(typeof(bool), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ApiErrorResponse), StatusCodes.Status400BadRequest)]
        [ProducesResponseType(typeof(ApiErrorResponse), StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(typeof(ApiErrorResponse), StatusCodes.Status403Forbidden)]
        [ProducesResponseType(typeof(ApiErrorResponse), StatusCodes.Status404NotFound)]
        [ProducesResponseType(typeof(ApiErrorResponse), StatusCodes.Status409Conflict)]
        [ProducesResponseType(typeof(ApiErrorResponse), StatusCodes.Status422UnprocessableEntity)]
        [ProducesResponseType(typeof(ApiErrorResponse), StatusCodes.Status500InternalServerError)]
        public async Task<IActionResult> Delete(int serviceId, CancellationToken cancellationToken = default)
        {
            _logger.LogInformation("API Request: Soft-delete service with ID: {ServiceId}", serviceId);
            var result = await _service.DeleteAsync(serviceId, cancellationToken);
            return this.ToActionResult(result, _localizer);
        }
    }
}