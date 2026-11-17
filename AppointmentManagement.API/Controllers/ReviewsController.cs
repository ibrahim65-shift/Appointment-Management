using AppointmentManagement.API.Extensions;
using AppointmentManagement.Business.Common.Localization.Reviews; 
using AppointmentManagement.Business.DTOs.Reviews;
using AppointmentManagement.Business.Interfaces.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Localization;
using System.ComponentModel.DataAnnotations;

namespace AppointmentManagement.API.Controllers
{
    [ApiController]
    [Route("api/reviews")]
    [Authorize] 
    public class ReviewsController : ControllerBase
    {
        private readonly IReviewService _reviewService;
        private readonly IStringLocalizer<ReviewMessages> _localizer;
        private readonly ILogger<ReviewsController> _logger;

        public ReviewsController(
            IReviewService reviewService,
            IStringLocalizer<ReviewMessages> localizer,
            ILogger<ReviewsController> logger)
        {
            _reviewService = reviewService;
            _localizer = localizer;
            _logger = logger;
        }

        // ================================
        // Read Endpoints 
        // ================================

        [HttpGet("{id:int}")]
        [AllowAnonymous] 
        public async Task<IActionResult> GetById(int id, CancellationToken cancellationToken = default)
        {
            _logger.LogInformation("API Request: Get review by ID: {ReviewId}", id);
            var result = await _reviewService.GetByIdAsync(id, cancellationToken);
            return this.ToActionResult(result, _localizer);
        }

        [HttpGet("appointment/{appointmentId:int}")]
        [AllowAnonymous] 
        public async Task<IActionResult> GetByAppointmentId(int appointmentId, CancellationToken cancellationToken = default)
        {
            _logger.LogInformation("API Request: Get review by Appointment ID: {AppointmentId}", appointmentId);
            var result = await _reviewService.GetByAppointmentIdAsync(appointmentId, cancellationToken);
            return this.ToActionResult(result, _localizer);
        }

        [HttpGet("paged")]
        [AllowAnonymous]
        public async Task<IActionResult> GetPage(
            [FromQuery, Range(1, int.MaxValue)] int pageNumber = 1,
            [FromQuery, Range(1, 100)] int pageSize = 20,
            CancellationToken cancellationToken = default)
        {
            _logger.LogInformation("API Request: Get paged reviews. PageNumber: {PageNumber}, PageSize: {PageSize}", pageNumber, pageSize);
            var result = await _reviewService.GetPageAsync(pageNumber, pageSize, cancellationToken);
            return this.ToActionResult(result, _localizer);
        }

        // ================================
        // Write Endpoints 
        // ================================

        [HttpPost]
        [Authorize(Roles = "Customer")] 
        public async Task<IActionResult> Create([FromBody] CreateReviewDto dto, CancellationToken cancellationToken = default)
        {
            _logger.LogInformation("API Request: Create a new review for Appointment ID: {AppointmentId}", dto?.AppointmentID);
            var result = await _reviewService.CreateAsync(dto, cancellationToken);
            return this.ToActionResult(result, _localizer);
        }

        [HttpPut("{reviewId:int}")]
        [Authorize(Roles = "Customer")] 
        public async Task<IActionResult> Update(int reviewId, [FromBody] UpdateReviewDto dto, CancellationToken cancellationToken = default)
        {
            _logger.LogInformation("API Request: Update review with ID: {ReviewId}", reviewId);
            var result = await _reviewService.UpdateAsync(reviewId, dto, cancellationToken);
            return this.ToActionResult(result, _localizer);
        }

        [HttpDelete("{reviewId:int}")]
        [Authorize(Roles = "Customer,Admin")]
        public async Task<IActionResult> Delete(int reviewId, CancellationToken cancellationToken = default)
        {
            _logger.LogInformation("API Request: Delete review with ID: {ReviewId}", reviewId);
            var result = await _reviewService.DeleteAsync(reviewId, cancellationToken);
            return this.ToActionResult(result, _localizer);
        }
    }
}