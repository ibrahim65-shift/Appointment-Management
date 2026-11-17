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
    [ApiController]
    [Route("api/appointments")]
    [Authorize]
    public class AppointmentsController : ControllerBase
    {
        private readonly IAppointmentService _service;
        private readonly IStringLocalizer<AppointmentMessages> _localizer;
        private readonly ILogger<AppointmentsController> _logger;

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

        [HttpGet("{id:int}")]
        public async Task<IActionResult> GetById(int id, CancellationToken cancellationToken = default)
        {
            _logger.LogInformation("API Request: Get appointment by ID: {AppointmentId}", id);
            var result = await _service.GetByIdAsync(id, cancellationToken);
            return this.ToActionResult(result, _localizer);
        }

        [HttpGet("{id:int}/details")]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> GetDetailsById(int id, CancellationToken cancellationToken = default)
        {
            _logger.LogInformation("API Request: Get appointment details by ID: {AppointmentId}", id);
            var result = await _service.GetDetailsByIdAsync(id, cancellationToken);
            return this.ToActionResult(result, _localizer);
        }

        [HttpGet("paged")]
        public async Task<IActionResult> GetPage(
            [FromQuery, Range(1, int.MaxValue)] int pageNumber = 1,
            [FromQuery, Range(1, 100)] int pageSize = 20,
            CancellationToken cancellationToken = default)
        {
            _logger.LogInformation("API Request: Get paged appointments. PageNumber: {PageNumber}, PageSize: {PageSize}", pageNumber, pageSize);
            var result = await _service.GetPageAsync(pageNumber, pageSize, cancellationToken);
            return this.ToActionResult(result, _localizer);
        }

        [HttpGet("details/paged")]
        [Authorize(Roles = "Admin")] 
        public async Task<IActionResult> GetPageDetails(
            [FromQuery, Range(1, int.MaxValue)] int pageNumber = 1,
            [FromQuery, Range(1, 100)] int pageSize = 20,
            CancellationToken cancellationToken = default)
        {
            _logger.LogInformation("API Request: Get paged appointment details. PageNumber: {PageNumber}, PageSize: {PageSize}", pageNumber, pageSize);
            var result = await _service.GetPageDetailsAsync(pageNumber, pageSize, cancellationToken);
            return this.ToActionResult(result, _localizer);
        }

        // ================================
        // Write Endpoints
        // ================================

        [HttpPost]
        public async Task<IActionResult> Create([FromBody] CreateAppointmentDto dto, CancellationToken cancellationToken = default)
        {
            _logger.LogInformation("API Request: Create a new appointment for Employee ID: {EmployeeId}, Service ID: {ServiceId}", dto?.EmployeeID, dto?.ServiceID);
            var result = await _service.CreateAsync(dto, cancellationToken);
            return this.ToActionResult(result, _localizer);
        }

        [HttpPut("{appointmentId:int}")]
        public async Task<IActionResult> Update(int appointmentId, [FromBody] UpdateAppointmentDto dto, CancellationToken cancellationToken = default)
        {
            _logger.LogInformation("API Request: Update appointment with ID: {AppointmentId}", appointmentId);
            var result = await _service.UpdateAsync(appointmentId, dto, cancellationToken);
            return this.ToActionResult(result, _localizer);
        }

        [HttpPatch("{appointmentId:int}/status")]
        public async Task<IActionResult> UpdateStatus(int appointmentId, [FromBody] UpdateAppointmentStatusDto dto, CancellationToken cancellationToken = default)
        {
            _logger.LogInformation("API Request: Update appointment status for ID: {AppointmentId} to StatusID: {StatusId}", appointmentId, dto?.AppointmentStatusID);
            var result = await _service.UpdateStatusAsync(appointmentId, dto, cancellationToken);
            return this.ToActionResult(result, _localizer);
        }

        [HttpDelete("{appointmentId:int}")]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> Delete(int appointmentId, CancellationToken cancellationToken = default)
        {
            _logger.LogInformation("API Request: Soft-delete appointment with ID: {AppointmentId}", appointmentId);
            var result = await _service.DeleteAsync(appointmentId, cancellationToken);
            return this.ToActionResult(result, _localizer);
        }
    }
}