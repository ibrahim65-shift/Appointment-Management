using AppointmentManagement.API.Extensions;
using AppointmentManagement.Business.Common.Localization.EmployeeServices;
using AppointmentManagement.Business.DTOs.EmployeeServices;
using AppointmentManagement.Business.Interfaces.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Localization;
using System.ComponentModel.DataAnnotations;

namespace AppointmentManagement.API.Controllers
{
    [ApiController]
    [Route("api/employee-services")]
    [Authorize]
    public class EmployeeServicesController : ControllerBase
    {
        private readonly IEmployeeServiceAssignmentService _service;
        private readonly IStringLocalizer<EmployeeServiceMessages> _localizer;
        private readonly ILogger<EmployeeServicesController> _logger;

        public EmployeeServicesController(
            IEmployeeServiceAssignmentService service,
            IStringLocalizer<EmployeeServiceMessages> localizer,
            ILogger<EmployeeServicesController> logger)
        {
            _service = service;
            _localizer = localizer;
            _logger = logger;
        }

        [HttpGet("employee/{employeeId:int}/services")]
        public async Task<IActionResult> GetServicesByEmployeeId(int employeeId, CancellationToken cancellationToken = default)
        {
            var result = await _service.GetServicesByEmployeeIdAsync(employeeId, cancellationToken);
            return this.ToActionResult(result, _localizer);
        }

        [HttpGet("service/{serviceId:int}/employees")]
        public async Task<IActionResult> GetEmployeesByServiceId(int serviceId, CancellationToken cancellationToken = default)
        {
            var result = await _service.GetEmployeesByServiceIdAsync(serviceId, cancellationToken);
            return this.ToActionResult(result, _localizer);
        }

        [HttpGet("paged")]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> GetPage(
           [FromQuery, Range(1, int.MaxValue)] int pageNumber = 1,
           [FromQuery, Range(1, 100)] int pageSize = 20,
           CancellationToken cancellationToken = default)
        {
            _logger.LogInformation("API Request: Fetching employee services page. PageNumber: {PageNumber}, PageSize: {PageSize}", pageNumber, pageSize);

            var result = await _service.GetPageAsync(pageNumber, pageSize, cancellationToken);
            return this.ToActionResult(result, _localizer);
        }

        [HttpPost("assign")]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> AssignServiceToEmployee([FromBody] AssignServiceToEmployeeDto dto, CancellationToken cancellationToken = default)
        {
            _logger.LogInformation("API Request: Assign Service ID: {ServiceId} to Employee ID: {EmployeeId}", dto.ServiceID, dto.EmployeeID);
            var result = await _service.AssignServiceToEmployeeAsync(dto, cancellationToken);
            return this.ToActionResult(result, _localizer);
        }

        [HttpDelete("employee/{employeeId:int}/service/{serviceId:int}")]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> RemoveServiceFromEmployee(int employeeId, int serviceId, CancellationToken cancellationToken = default)
        {
            _logger.LogInformation("API Request: Remove Service ID: {ServiceId} from Employee ID: {EmployeeId}", serviceId, employeeId);
            var result = await _service.RemoveServiceFromEmployeeAsync(employeeId, serviceId, cancellationToken);
            return this.ToActionResult(result, _localizer);
        }
    }
}