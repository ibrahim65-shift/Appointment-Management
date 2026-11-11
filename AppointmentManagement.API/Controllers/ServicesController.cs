using AppointmentManagement.API.Extensions;
using AppointmentManagement.Business.Common.Localization.Services;
using AppointmentManagement.Business.Common.Pagination;
using AppointmentManagement.Business.DTOs.Services;
using AppointmentManagement.Business.Interfaces.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Localization;
using System.ComponentModel.DataAnnotations;

namespace AppointmentManagement.API.Controllers
{
    [ApiController]
    [Route("api/services")]
    [Authorize]
    public class ServicesController : ControllerBase
    {
        private readonly IServiceService _service;
        private readonly IStringLocalizer<ServiceMessages> _localizer;
        private readonly ILogger<ServicesController> _logger;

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

        [HttpGet("{id:int}")]
        public async Task<IActionResult> GetById(int id, CancellationToken cancellationToken = default)
        {
            _logger.LogInformation("API Request: Get service by ID: {ServiceId}", id);
            var result = await _service.GetByIdAsync(id, cancellationToken);
            return this.ToActionResult(result, _localizer);
        }

        [HttpGet("by-servicename")]
        public async Task<IActionResult> GetByServiceName([FromQuery] string serviceName, CancellationToken cancellationToken = default)
        {
            _logger.LogInformation("API Request: Get service by Name: {ServiceName}", serviceName);
            var result = await _service.GetByServiceNameAsync(serviceName, cancellationToken);
            return this.ToActionResult(result, _localizer);
        }

        [HttpGet("{id:int}/details")]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> GetDetailsById(int id, CancellationToken cancellationToken = default)
        {
            _logger.LogInformation("API Request: Get service details by ID: {ServiceId}", id);
            var result = await _service.GetDetailsByIdAsync(id, cancellationToken);
            return this.ToActionResult(result, _localizer);
        }

        [HttpGet("details-by-servicename")]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> GetDetailsByServiceName([FromQuery] string serviceName, CancellationToken cancellationToken = default)
        {
            _logger.LogInformation("API Request: Get service details by Name: {ServiceName}", serviceName);
            var result = await _service.GetDetailsByServiceNameAsync(serviceName, cancellationToken);
            return this.ToActionResult(result, _localizer);
        }

        [HttpGet("paged")]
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

        [HttpPost]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> Create([FromBody] CreateServiceDto dto, CancellationToken cancellationToken = default)
        {
            _logger.LogInformation("API Request: Create a new service with Name: {ServiceName}", dto?.ServiceName);
            var result = await _service.CreateAsync(dto, cancellationToken);
            return this.ToActionResult(result, _localizer);
        }

        [HttpPut("{serviceId:int}")]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> Update(int serviceId, [FromBody] UpdateServiceDto dto, CancellationToken cancellationToken = default)
        {
            _logger.LogInformation("API Request: Update service with ID: {ServiceId}", serviceId);
            var result = await _service.UpdateAsync(serviceId, dto, cancellationToken);
            return this.ToActionResult(result, _localizer);
        }

        [HttpPatch("{serviceId:int}")]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> ToggleActiveStatus(int serviceId, CancellationToken cancellationToken = default)
        {
            _logger.LogInformation("API Request: Toggle active status for service with ID: {ServiceId}", serviceId);
            var result = await _service.ToggleActiveStatusAsync(serviceId, cancellationToken);
            return this.ToActionResult(result, _localizer);
        }

        [HttpDelete("{serviceId:int}")]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> Delete(int serviceId, CancellationToken cancellationToken = default)
        {
            _logger.LogInformation("API Request: Soft-delete service with ID: {ServiceId}", serviceId);
            var result = await _service.DeleteAsync(serviceId, cancellationToken);
            return this.ToActionResult(result, _localizer);
        }
    }
}