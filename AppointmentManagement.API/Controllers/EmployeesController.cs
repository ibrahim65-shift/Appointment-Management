using AppointmentManagement.API.Extensions;
using AppointmentManagement.Business.Common.Localization.Employees;
using AppointmentManagement.Business.DTOs.Employees;
using AppointmentManagement.Business.Interfaces.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Localization;
using Microsoft.Extensions.Logging;
using System.ComponentModel.DataAnnotations;

namespace AppointmentManagement.API.Controllers
{
    [Route("api/employees")]
    [ApiController]
    [Authorize]
    public class EmployeesController : ControllerBase
    {
        private readonly IEmployeeService _service;
        private readonly IStringLocalizer<EmployeeMessages> _localizer;
        private readonly ILogger<EmployeesController> _logger; 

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

        [HttpGet("{id:int}")]
        public async Task<IActionResult> GetByIdAsync(int id, CancellationToken cancellationToken = default)
        {
            _logger.LogInformation("API Request: Fetching employee with ID: {EmployeeId}", id);

            var result = await _service.GetByIdAsync(id, cancellationToken);
            return this.ToActionResult(result, _localizer);
        }

        [HttpGet("{id:int}/details")]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> GetDetailsByIdAsync(int id, CancellationToken cancellationToken = default)
        {
            _logger.LogInformation("API Request: Admin fetching details for employee ID: {EmployeeId}", id);

            var result = await _service.GetDetailsByIdAsync(id, cancellationToken);
            return this.ToActionResult(result, _localizer);
        }

        [HttpGet("paged")]
        [Authorize(Roles = "Admin")]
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

        [HttpPost]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> CreateAsync([FromBody] CreateEmployeeDto dto, CancellationToken cancellationToken = default)
        {
            _logger.LogInformation("API Request: Creating new employee for PersonId: {PersonId}", dto.PersonId);

            var result = await _service.CreateAsync(dto, cancellationToken);
            return this.ToActionResult(result, _localizer);
        }

        [HttpPut("{employeeId:int}")]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> UpdateAsync(int employeeId, [FromBody] UpdateEmployeeDto dto, CancellationToken cancellationToken = default)
        {
            _logger.LogInformation("API Request: Updating employee with ID: {EmployeeId}", employeeId);

            var result = await _service.UpdateAsync(employeeId, dto, cancellationToken);
            return this.ToActionResult(result, _localizer);
        }

        [HttpDelete("{employeeId:int}")]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> DeleteAsync(int employeeId, CancellationToken cancellationToken = default)
        {
            _logger.LogWarning("API Request: Soft-deleting employee with ID: {EmployeeId}", employeeId); 

            var result = await _service.DeleteAsync(employeeId, cancellationToken);
            return this.ToActionResult(result, _localizer);
        }
    }
}