using AppointmentManagement.API.Extensions;
using AppointmentManagement.Business.Common.Localization.People;
using AppointmentManagement.Business.DTOs.People;
using AppointmentManagement.Business.Interfaces.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Localization;
using System.ComponentModel.DataAnnotations;

namespace AppointmentManagement.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize]
    public class PeopleController : ControllerBase
    {
        private readonly IPersonService _service;
        private readonly IStringLocalizer<PersonMessages> _localizer;
        private readonly ILogger<PeopleController> _logger;

        public PeopleController(
            IPersonService service,
            IStringLocalizer<PersonMessages> localizer,
            ILogger<PeopleController> logger)
        {
            _service = service;
            _localizer = localizer;
            _logger = logger;
        }

        // ================================
        // Read Operations
        // ================================
        [HttpGet("{id}")]
        public async Task<IActionResult> GetPersonByIdAsync(int id, CancellationToken cancellationToken = default)
        {
            _logger.LogInformation("API Request: Getting Person Data Request Received For PersonId:{PersonId}", id);

            var result = await _service.GetPersonByIdAsync(id, cancellationToken);
            return this.ToActionResult(result, _localizer);
        }

        [HttpGet("{id}/details")]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> GetPersonDetailsByIdAsync(int id, CancellationToken cancellationToken = default)
        {
            _logger.LogInformation("API Request: Getting Person Data Details Request Received For PersonId:{PersonId}", id);

            var result = await _service.GetPersonDetailsByIdAsync(id, cancellationToken);
            return this.ToActionResult(result, _localizer);
        }

        [HttpGet("{email}/details-by-email")]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> GetPersonDetailsByEmailAsync(string email, CancellationToken cancellationToken = default)
        {
            _logger.LogInformation("API Request: Getting Person Data Details Request Received For Email:{Email}", email);

            var result = await _service.GetPersonDetailsByEmailAsync(email, cancellationToken);
            return this.ToActionResult(result, _localizer);
        }

        [HttpGet("{mobilePhone}/details-by-mobilephone")]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> GetPersonDetailsByMobilePhoneAsync(string mobilePhone, CancellationToken cancellationToken = default)
        {
            _logger.LogInformation("API Request: Getting Person Data Details Request Received For Mobile:{Mobile}", mobilePhone);

            var result = await _service.GetPersonDetailsByMobilePhoneAsync(mobilePhone, cancellationToken);
            return this.ToActionResult(result, _localizer);
        }

        [HttpGet("paged")]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> GetPageAsync([FromQuery, Range(1, int.MaxValue)] int pageNumber,
            [FromQuery, Range(1, 100)] int pageSize, CancellationToken cancellationToken = default)
        {
            _logger.LogInformation("API Request: Getting People Paged Data Request Received");

            var result = await _service.GetPageAsync(pageNumber, pageSize, cancellationToken);
            return this.ToActionResult(result, _localizer);
        }

        // ================================
        // Write Operations
        // ================================

        [HttpPost]
        [Authorize(Roles = "Admin,Employee")]
        public async Task<IActionResult> CreatePersonAsync([FromBody] CreatePersonDto dto, CancellationToken cancellationToken = default)
        {
            _logger.LogInformation("API Request: Creating Person Request Received");

            var result = await _service.CreatePersonAsync(dto, cancellationToken);
            return this.ToActionResult(result, _localizer);
        }

        [HttpPut("{id}")]
        [Authorize(Roles = "Admin,Employee")]
        public async Task<IActionResult> UpdatePersonAsync(int id, [FromBody] UpdatePersonDto dto, CancellationToken cancellationToken = default)
        {
            _logger.LogInformation("API Request: Update Person Data Request Received For PersonId:{PersonId}", id);

            var result = await _service.UpdatePersonAsync(id, dto, cancellationToken);
            return this.ToActionResult(result, _localizer);
        }

        [HttpDelete("{id}")]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> DeletePersonAsync(int id, CancellationToken cancellationToken = default)
        {
            _logger.LogInformation("API Request: Delete Person Request Received For PersonId:{PersonId}", id);

            var result = await _service.DeletePersonAsync(id, cancellationToken);
            return this.ToActionResult(result, _localizer);
        }

        // ================================
        // Change Email Operations (Allowed for Owner, Admin, Employee)
        // ================================

        [HttpPost("{personId}/request-email-change")]
        [Authorize]
        public async Task<IActionResult> RequestEmailChangeAsync(int personId, [FromBody] UpdateEmailDto dto, CancellationToken cancellationToken = default)
        {
            _logger.LogInformation("API Request: Email Change Request Received For PersonId: {PersonId}", personId);

            var result = await _service.RequestEmailChangeAsync(personId, dto, cancellationToken);
            return this.ToActionResult(result, _localizer);
        }

        [HttpPut("{personId}/confirm-email-change")]
        [Authorize]
        public async Task<IActionResult> VerifyAndConfirmEmailChangeAsync(int personId, [FromBody] VerifyOtpDto dto,
            CancellationToken cancellationToken = default)
        {
            _logger.LogInformation("API Request: Verify And Confirm Email Request Received For PersonId: {PersonId}", personId);

            var result = await _service.VerifyAndConfirmEmailChangeAsync(personId, dto.VerificationCode, cancellationToken);
            return this.ToActionResult(result, _localizer);
        }

        // ================================
        // Change Mobile Phone Operations
        // ================================

        [HttpPost("{personId}/request-mobile-change")]
        [Authorize]
        public async Task<IActionResult> RequestMobilePhoneChangeAsync(int personId, [FromBody] UpdateMobilePhoneDto dto, CancellationToken cancellationToken = default)
        {
            _logger.LogInformation("API Request: MobilePhone Change Request Received For PersonId: {PersonId}", personId);

            var result = await _service.RequestMobilePhoneChangeAsync(personId, dto, cancellationToken);
            return this.ToActionResult(result, _localizer);
        }

        [HttpPut("{personId}/confirm-mobile-change")]
        [Authorize]
        public async Task<IActionResult> VerifyAndConfirmMobilePhoneChangeAsync(int personId, [FromBody] VerifyOtpDto dto, CancellationToken cancellationToken = default)
        {
            _logger.LogInformation("API Request: Verify And Confirm MobilePhone Request Received For PersonId: {PersonId}", personId);

            var result = await _service.VerifyAndConfirmMobilePhoneChangeAsync(personId, dto.VerificationCode, cancellationToken);
            return this.ToActionResult(result, _localizer);
        }
    }
}