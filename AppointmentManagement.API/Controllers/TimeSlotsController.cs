using AppointmentManagement.API.Extensions;
using AppointmentManagement.Business.Common.Localization.TimeSlots;
using AppointmentManagement.Business.DTOs.TimeSlots;
using AppointmentManagement.Business.Interfaces.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Localization;
using System.ComponentModel.DataAnnotations;

namespace AppointmentManagement.API.Controllers
{
    [ApiController]
    [Route("api/timeslots")]
    [Authorize]
    public class TimeSlotsController : ControllerBase
    {
        private readonly ITimeSlotService _service;
        private readonly IStringLocalizer<TimeSlotMessages> _localizer;
        private readonly ILogger<TimeSlotsController> _logger;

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

        [HttpGet("{id:int}")]
        [Authorize(Roles = "Admin,Employee")]
        public async Task<IActionResult> GetById(int id, CancellationToken cancellationToken = default)
        {
            var result = await _service.GetByIdAsync(id, cancellationToken);
            return this.ToActionResult(result, _localizer);
        }

        [HttpGet("paged")]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> GetPage(
            [FromQuery, Range(1, int.MaxValue)] int pageNumber = 1,
            [FromQuery, Range(1, 100)] int pageSize = 20,
            CancellationToken cancellationToken = default)
        {
            var result = await _service.GetPageAsync(pageNumber, pageSize, cancellationToken);
            return this.ToActionResult(result, _localizer);
        }

        [HttpGet("employee/{employeeId:int}/by-date")]
        public async Task<IActionResult> GetByEmployeeAndDate(int employeeId, [FromQuery] DateOnly date, CancellationToken cancellationToken = default)
        {
            var result = await _service.GetByEmployeeAndDateAsync(employeeId, date, cancellationToken);
            return this.ToActionResult(result, _localizer);
        }

        // =====================
        // Write Operations
        // =====================

        [HttpPost]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> Create([FromBody] CreateTimeSlotDto dto, CancellationToken cancellationToken = default)
        {
            _logger.LogInformation("API Request: create new time slot for employee with ID: {EmployeeId}", dto.EmployeeID);
            var result = await _service.CreateAsync(dto, cancellationToken);
            return this.ToActionResult(result, _localizer);
        }

        [HttpPut("{timeSlotId:int}")]
        [Authorize(Roles = "Admin,Employee")]
        public async Task<IActionResult> Update(int timeSlotId, [FromBody] UpdateTimeSlotDto dto, CancellationToken cancellationToken = default)
        {
            _logger.LogInformation("API Request: update time slot with ID: {TimeSlotId}", timeSlotId);
            var result = await _service.UpdateAsync(timeSlotId, dto, cancellationToken);
            return this.ToActionResult(result, _localizer);
        }

        [HttpPatch("{timeSlotId:int}/toggle-availability")]
        [Authorize(Roles = "Admin,Employee")]
        public async Task<IActionResult> ToggleAvailability(int timeSlotId, CancellationToken cancellationToken = default)
        {
            _logger.LogInformation("API Request: toggle availability status for ID: {TimeSlotId}", timeSlotId);
            var result = await _service.ToggleAvailabilityAsync(timeSlotId, cancellationToken);
            return this.ToActionResult(result, _localizer);
        }

        [HttpDelete("{timeSlotId:int}")]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> Delete(int timeSlotId, CancellationToken cancellationToken = default)
        {
            _logger.LogInformation("API Request: delete time slot with ID: {TimeSlotId}", timeSlotId);
            var result = await _service.DeleteAsync(timeSlotId, cancellationToken);
            return this.ToActionResult(result, _localizer);
        }
    }
}