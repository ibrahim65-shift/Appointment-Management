using AppointmentManagement.API.Extensions;
using AppointmentManagement.Business.Common.Localization.Payments;
using AppointmentManagement.Business.DTOs.Payments;
using AppointmentManagement.Business.Interfaces.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Localization;
using System.ComponentModel.DataAnnotations;

namespace AppointmentManagement.API.Controllers
{
    [ApiController]
    [Route("api/payments")]
    [Authorize]
    public class PaymentsController : ControllerBase
    {
        private readonly IPaymentService _paymentService;
        private readonly IStringLocalizer<PaymentMessages> _localizer;
        private readonly ILogger<PaymentsController> _logger;

        public PaymentsController(
            IPaymentService paymentService,
            IStringLocalizer<PaymentMessages> localizer,
            ILogger<PaymentsController> logger)
        {
            _paymentService = paymentService;
            _localizer = localizer;
            _logger = logger;
        }

        // ================================
        // Read Endpoints
        // ================================

        [HttpGet("{id:int}")]
        public async Task<IActionResult> GetById(int id, CancellationToken cancellationToken = default)
        {
            _logger.LogInformation("API Request: Get payment by ID: {PaymentId}", id);
            var result = await _paymentService.GetByIdAsync(id, cancellationToken);
            return this.ToActionResult(result, _localizer);
        }

        [HttpGet("appointment/{appointmentId:int}")]
        public async Task<IActionResult> GetByAppointmentId(int appointmentId, CancellationToken cancellationToken = default)
        {
            _logger.LogInformation("API Request: Get payment by Appointment ID: {AppointmentId}", appointmentId);
            var result = await _paymentService.GetByAppointmentIdAsync(appointmentId, cancellationToken);
            return this.ToActionResult(result, _localizer);
        }

        [HttpGet("{id:int}/details")]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> GetDetailsById(int id, CancellationToken cancellationToken = default)
        {
            _logger.LogInformation("API Request: Get payment details by ID: {PaymentId}", id);
            var result = await _paymentService.GetDetailsByIdAsync(id, cancellationToken);
            return this.ToActionResult(result, _localizer);
        }

        [HttpGet("appointment/{appointmentId:int}/details")]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> GetDetailsByAppointmentId(int appointmentId, CancellationToken cancellationToken = default)
        {
            _logger.LogInformation("API Request: Get payment details by Appointment ID: {AppointmentId}", appointmentId);
            var result = await _paymentService.GetDetailsByAppointmentIdAsync(appointmentId, cancellationToken);
            return this.ToActionResult(result, _localizer);
        }

        [HttpGet("paged")]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> GetPage(
            [FromQuery, Range(1, int.MaxValue)] int pageNumber = 1,
            [FromQuery, Range(1, 100)] int pageSize = 20,
            CancellationToken cancellationToken = default)
        {
            _logger.LogInformation("API Request: Get paged payments. PageNumber: {PageNumber}, PageSize: {PageSize}", pageNumber, pageSize);
            var result = await _paymentService.GetPageAsync(pageNumber, pageSize, cancellationToken);
            return this.ToActionResult(result, _localizer);
        }

        // ================================
        // Write Endpoints
        // ================================

        [HttpPost]
        public async Task<IActionResult> Create([FromBody] CreatePaymentDto dto, CancellationToken cancellationToken = default)
        {
            _logger.LogInformation("API Request: Create a new payment for Appointment ID: {AppointmentId}", dto.AppointmentID);
            var result = await _paymentService.CreateAsync(dto, cancellationToken);
            return this.ToActionResult(result, _localizer);
        }

        [HttpPut("{paymentId:int}")]
        [Authorize(Roles = "Admin")] 
        public async Task<IActionResult> Update(int paymentId, [FromBody] UpdatePaymentDto dto, CancellationToken cancellationToken = default)
        {
            _logger.LogInformation("API Request: Update payment with ID: {PaymentId}", paymentId);
            var result = await _paymentService.UpdateAsync(paymentId, dto, cancellationToken);
            return this.ToActionResult(result, _localizer);
        }

        [HttpPatch("{paymentId:int}/status")]
        [Authorize(Roles = "Admin,Employee")] 
        public async Task<IActionResult> UpdateStatus(int paymentId, [FromBody] UpdatePaymentStatusDto dto, CancellationToken cancellationToken = default)
        {
            _logger.LogInformation("API Request: Update payment status for ID: {PaymentId}", paymentId);
            var result = await _paymentService.UpdateStatusAsync(paymentId, dto, cancellationToken);
            return this.ToActionResult(result, _localizer);
        }
    }
}