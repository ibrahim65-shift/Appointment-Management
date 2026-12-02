using AppointmentManagement.API.Common.Responses;
using AppointmentManagement.API.Extensions;
using AppointmentManagement.Business.Common.Localization.People;
using AppointmentManagement.Business.Common.Pagination;
using AppointmentManagement.Business.DTOs.People;
using AppointmentManagement.Business.Interfaces.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.RateLimiting;
using Microsoft.Extensions.Localization;
using System.ComponentModel.DataAnnotations;

namespace AppointmentManagement.API.Controllers
{
    /// <summary>
    /// Exposes endpoints for managing person profiles, contact details, and OTP-verified email or mobile updates.
    /// </summary>
    /// <remarks>
    /// Base route: <c>api/people</c>.
    /// All endpoints require authentication (<c>[Authorize]</c>). Detailed lookups, pagination, and deletion
    /// require the <c>Admin</c> role; creation and updates require <c>Admin</c> or <c>Employee</c>;
    /// and contact change workflows enforce ownership/role authorization inside the service layer.
    /// Successful responses return data directly, while errors return localized <see cref="ApiErrorResponse"/>
    /// messages based on <c>Accept-Language</c> (<c>en</c> or <c>ar</c>).
    /// </remarks>
    [Route("api/[controller]")]
    [ApiController]
    [Authorize]
    [Produces("application/json")]
    public class PeopleController : ControllerBase
    {
        private readonly IPersonService _service;
        private readonly IStringLocalizer<PersonMessages> _localizer;
        private readonly ILogger<PeopleController> _logger;

        /// <summary>
        /// Initializes a new instance of <see cref="PeopleController"/>.
        /// </summary>
        /// <param name="service">Service handling person business operations and contact verification.</param>
        /// <param name="localizer">Localizer providing person-specific response messages.</param>
        /// <param name="logger">Logger for recording incoming requests and diagnostics.</param>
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

        /// <summary>
        /// Retrieves basic person information by identifier.
        /// </summary>
        /// <param name="id">The unique person identifier.</param>
        /// <param name="cancellationToken">Token used to cancel the asynchronous request.</param>
        /// <returns>The <see cref="PersonDto"/> on success, or an error response on failure.</returns>
        /// <response code="200">Person retrieved successfully.</response>
        /// <response code="400">Invalid person identifier or validation error.</response>
        /// <response code="401">Missing or invalid authentication token.</response>
        /// <response code="404">Person was not found.</response>
        /// <response code="500">Unexpected server or service failure.</response>
        [HttpGet("{id}")]
        [ProducesResponseType(typeof(PersonDto), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ApiErrorResponse), StatusCodes.Status400BadRequest)]
        [ProducesResponseType(typeof(ApiErrorResponse), StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(typeof(ApiErrorResponse), StatusCodes.Status404NotFound)]
        [ProducesResponseType(typeof(ApiErrorResponse), StatusCodes.Status500InternalServerError)]
        public async Task<IActionResult> GetPersonByIdAsync(int id, CancellationToken cancellationToken = default)
        {
            _logger.LogInformation("API Request: Getting Person Data Request Received For PersonId:{PersonId}", id);

            var result = await _service.GetPersonByIdAsync(id, cancellationToken);
            return this.ToActionResult(result, _localizer);
        }

        /// <summary>
        /// Retrieves extended details for a person by identifier.
        /// </summary>
        /// <param name="id">The unique person identifier.</param>
        /// <param name="cancellationToken">Token used to cancel the asynchronous request.</param>
        /// <returns>The <see cref="PersonDetailsDto"/> on success, or an error response on failure.</returns>
        /// <remarks>Restricted to users in the <c>Admin</c> role.</remarks>
        /// <response code="200">Person details retrieved successfully.</response>
        /// <response code="400">Invalid person identifier or validation error.</response>
        /// <response code="401">Missing or invalid authentication token.</response>
        /// <response code="403">Authenticated user lacks the <c>Admin</c> role.</response>
        /// <response code="404">Person was not found.</response>
        /// <response code="500">Unexpected server or service failure.</response>
        [HttpGet("{id}/details")]
        [Authorize(Roles = "Admin")]
        [ProducesResponseType(typeof(PersonDetailsDto), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ApiErrorResponse), StatusCodes.Status400BadRequest)]
        [ProducesResponseType(typeof(ApiErrorResponse), StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(typeof(ApiErrorResponse), StatusCodes.Status403Forbidden)]
        [ProducesResponseType(typeof(ApiErrorResponse), StatusCodes.Status404NotFound)]
        [ProducesResponseType(typeof(ApiErrorResponse), StatusCodes.Status500InternalServerError)]
        public async Task<IActionResult> GetPersonDetailsByIdAsync(int id, CancellationToken cancellationToken = default)
        {
            _logger.LogInformation("API Request: Getting Person Data Details Request Received For PersonId:{PersonId}", id);

            var result = await _service.GetPersonDetailsByIdAsync(id, cancellationToken);
            return this.ToActionResult(result, _localizer);
        }

        /// <summary>
        /// Retrieves extended details for a person by email address.
        /// </summary>
        /// <param name="email">The person's email address.</param>
        /// <param name="cancellationToken">Token used to cancel the asynchronous request.</param>
        /// <returns>The <see cref="PersonDetailsDto"/> on success, or an error response on failure.</returns>
        /// <remarks>Restricted to users in the <c>Admin</c> role.</remarks>
        /// <response code="200">Person details retrieved successfully.</response>
        /// <response code="400">Invalid email format or validation error.</response>
        /// <response code="401">Missing or invalid authentication token.</response>
        /// <response code="403">Authenticated user lacks the <c>Admin</c> role.</response>
        /// <response code="404">No person found with the specified email.</response>
        /// <response code="500">Unexpected server or service failure.</response>
        [HttpGet("{email}/details-by-email")]
        [Authorize(Roles = "Admin")]
        [ProducesResponseType(typeof(PersonDetailsDto), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ApiErrorResponse), StatusCodes.Status400BadRequest)]
        [ProducesResponseType(typeof(ApiErrorResponse), StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(typeof(ApiErrorResponse), StatusCodes.Status403Forbidden)]
        [ProducesResponseType(typeof(ApiErrorResponse), StatusCodes.Status404NotFound)]
        [ProducesResponseType(typeof(ApiErrorResponse), StatusCodes.Status500InternalServerError)]
        public async Task<IActionResult> GetPersonDetailsByEmailAsync(string email, CancellationToken cancellationToken = default)
        {
            _logger.LogInformation("API Request: Getting Person Data Details Request Received For Email:{Email}", email);

            var result = await _service.GetPersonDetailsByEmailAsync(email, cancellationToken);
            return this.ToActionResult(result, _localizer);
        }

        /// <summary>
        /// Retrieves extended details for a person by mobile phone number.
        /// </summary>
        /// <param name="mobilePhone">The person's mobile phone number.</param>
        /// <param name="cancellationToken">Token used to cancel the asynchronous request.</param>
        /// <returns>The <see cref="PersonDetailsDto"/> on success, or an error response on failure.</returns>
        /// <remarks>Restricted to users in the <c>Admin</c> role.</remarks>
        /// <response code="200">Person details retrieved successfully.</response>
        /// <response code="400">Invalid mobile phone format or validation error.</response>
        /// <response code="401">Missing or invalid authentication token.</response>
        /// <response code="403">Authenticated user lacks the <c>Admin</c> role.</response>
        /// <response code="404">No person found with the specified mobile phone.</response>
        /// <response code="500">Unexpected server or service failure.</response>
        [HttpGet("{mobilePhone}/details-by-mobilephone")]
        [Authorize(Roles = "Admin")]
        [ProducesResponseType(typeof(PersonDetailsDto), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ApiErrorResponse), StatusCodes.Status400BadRequest)]
        [ProducesResponseType(typeof(ApiErrorResponse), StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(typeof(ApiErrorResponse), StatusCodes.Status403Forbidden)]
        [ProducesResponseType(typeof(ApiErrorResponse), StatusCodes.Status404NotFound)]
        [ProducesResponseType(typeof(ApiErrorResponse), StatusCodes.Status500InternalServerError)]
        public async Task<IActionResult> GetPersonDetailsByMobilePhoneAsync(string mobilePhone, CancellationToken cancellationToken = default)
        {
            _logger.LogInformation("API Request: Getting Person Data Details Request Received For Mobile:{Mobile}", mobilePhone);

            var result = await _service.GetPersonDetailsByMobilePhoneAsync(mobilePhone, cancellationToken);
            return this.ToActionResult(result, _localizer);
        }

        /// <summary>
        /// Retrieves a paginated list of people.
        /// </summary>
        /// <param name="pageNumber">1-based page number.</param>
        /// <param name="pageSize">Items per page between <c>1</c> and <c>100</c>.</param>
        /// <param name="cancellationToken">Token used to cancel the asynchronous request.</param>
        /// <returns>A <see cref="PagedResult{T}"/> of <see cref="PersonDto"/> on success, or an error response on failure.</returns>
        /// <remarks>Restricted to users in the <c>Admin</c> role.</remarks>
        /// <response code="200">Paginated people retrieved successfully.</response>
        /// <response code="400">Pagination parameters are out of range or invalid.</response>
        /// <response code="401">Missing or invalid authentication token.</response>
        /// <response code="403">Authenticated user lacks the <c>Admin</c> role.</response>
        /// <response code="500">Unexpected server or service failure.</response>
        [HttpGet("paged")]
        [Authorize(Roles = "Admin")]
        [ProducesResponseType(typeof(PagedResult<PersonDto>), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ApiErrorResponse), StatusCodes.Status400BadRequest)]
        [ProducesResponseType(typeof(ApiErrorResponse), StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(typeof(ApiErrorResponse), StatusCodes.Status403Forbidden)]
        [ProducesResponseType(typeof(ApiErrorResponse), StatusCodes.Status500InternalServerError)]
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

        /// <summary>
        /// Creates a new person record.
        /// </summary>
        /// <param name="dto">Payload containing person creation data.</param>
        /// <param name="cancellationToken">Token used to cancel the asynchronous request.</param>
        /// <returns>The created <see cref="PersonDto"/> on success, or an error response on failure.</returns>
        /// <remarks>Restricted to users in the <c>Admin</c> or <c>Employee</c> role.</remarks>
        /// <response code="201">Person created successfully.</response>
        /// <response code="400">Invalid request payload or validation failure.</response>
        /// <response code="401">Missing or invalid authentication token.</response>
        /// <response code="403">Authenticated user lacks required <c>Admin</c> or <c>Employee</c> role.</response>
        /// <response code="409">Person conflicts with an existing unique field (such as email or mobile phone).</response>
        /// <response code="415">Unsupported request content type. Only application/json is accepted.</response>
        /// <response code="422">Request violates a business rule.</response>
        /// <response code="500">Unexpected server or service failure.</response>
        [HttpPost]
        [Authorize(Roles = "Admin,Employee")]
        [Consumes("application/json")]
        [ProducesResponseType(typeof(PersonDto), StatusCodes.Status201Created)]
        [ProducesResponseType(typeof(ApiErrorResponse), StatusCodes.Status400BadRequest)]
        [ProducesResponseType(typeof(ApiErrorResponse), StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(typeof(ApiErrorResponse), StatusCodes.Status403Forbidden)]
        [ProducesResponseType(typeof(ApiErrorResponse), StatusCodes.Status409Conflict)]
        [ProducesResponseType(StatusCodes.Status415UnsupportedMediaType)]
        [ProducesResponseType(typeof(ApiErrorResponse), StatusCodes.Status422UnprocessableEntity)]
        [ProducesResponseType(typeof(ApiErrorResponse), StatusCodes.Status500InternalServerError)]
        public async Task<IActionResult> CreatePersonAsync([FromBody] CreatePersonDto dto, CancellationToken cancellationToken = default)
        {
            _logger.LogInformation("API Request: Creating Person Request Received");

            var result = await _service.CreatePersonAsync(dto, cancellationToken);
            return this.ToActionResult(result, _localizer);
        }

        /// <summary>
        /// Updates an existing person record by identifier.
        /// </summary>
        /// <param name="id">The unique person identifier to update.</param>
        /// <param name="dto">Payload containing updated person data.</param>
        /// <param name="cancellationToken">Token used to cancel the asynchronous request.</param>
        /// <returns><c>true</c> on success, or an error response on failure.</returns>
        /// <remarks>Restricted to users in the <c>Admin</c> or <c>Employee</c> role.</remarks>
        /// <response code="200">Person updated successfully.</response>
        /// <response code="400">Invalid identifier, payload, or validation error.</response>
        /// <response code="401">Missing or invalid authentication token.</response>
        /// <response code="403">Authenticated user lacks required <c>Admin</c> or <c>Employee</c> role.</response>
        /// <response code="404">Person was not found.</response>
        /// <response code="409">Update conflicts with an existing record or unique constraint.</response>
        /// <response code="415">Unsupported request content type. Only application/json is accepted.</response>
        /// <response code="422">Update violates a business rule.</response>
        /// <response code="500">Unexpected server or service failure.</response>
        [HttpPut("{id}")]
        [Authorize(Roles = "Admin,Employee")]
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
        public async Task<IActionResult> UpdatePersonAsync(int id, [FromBody] UpdatePersonDto dto, CancellationToken cancellationToken = default)
        {
            _logger.LogInformation("API Request: Update Person Data Request Received For PersonId:{PersonId}", id);

            var result = await _service.UpdatePersonAsync(id, dto, cancellationToken);
            return this.ToActionResult(result, _localizer);
        }

        /// <summary>
        /// Deletes a person record by identifier.
        /// </summary>
        /// <param name="id">The unique person identifier to delete.</param>
        /// <param name="cancellationToken">Token used to cancel the asynchronous request.</param>
        /// <returns><c>true</c> on success, or an error response on failure.</returns>
        /// <remarks>Restricted to users in the <c>Admin</c> role.</remarks>
        /// <response code="200">Person deleted successfully.</response>
        /// <response code="400">Invalid person identifier or validation error.</response>
        /// <response code="401">Missing or invalid authentication token.</response>
        /// <response code="403">Authenticated user lacks the <c>Admin</c> role.</response>
        /// <response code="404">Person was not found.</response>
        /// <response code="409">Deletion conflicts with dependent records or current state.</response>
        /// <response code="422">Deletion violates a business rule.</response>
        /// <response code="500">Unexpected server or service failure.</response>
        [HttpDelete("{id}")]
        [Authorize(Roles = "Admin")]
        [ProducesResponseType(typeof(bool), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ApiErrorResponse), StatusCodes.Status400BadRequest)]
        [ProducesResponseType(typeof(ApiErrorResponse), StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(typeof(ApiErrorResponse), StatusCodes.Status403Forbidden)]
        [ProducesResponseType(typeof(ApiErrorResponse), StatusCodes.Status404NotFound)]
        [ProducesResponseType(typeof(ApiErrorResponse), StatusCodes.Status409Conflict)]
        [ProducesResponseType(typeof(ApiErrorResponse), StatusCodes.Status422UnprocessableEntity)]
        [ProducesResponseType(typeof(ApiErrorResponse), StatusCodes.Status500InternalServerError)]
        public async Task<IActionResult> DeletePersonAsync(int id, CancellationToken cancellationToken = default)
        {
            _logger.LogInformation("API Request: Delete Person Request Received For PersonId:{PersonId}", id);

            var result = await _service.DeletePersonAsync(id, cancellationToken);
            return this.ToActionResult(result, _localizer);
        }

        // ================================
        // Change Email Operations (Allowed for Owner, Admin, Employee)
        // ================================

        /// <summary>
        /// Initiates an email change request and dispatches a verification code.
        /// </summary>
        /// <param name="personId">The unique person identifier.</param>
        /// <param name="dto">Payload containing the requested new email address.</param>
        /// <param name="cancellationToken">Token used to cancel the asynchronous request.</param>
        /// <returns><c>true</c> on success, or an error response on failure.</returns>
        /// <remarks>Allowed for the account owner, <c>Admin</c>, or <c>Employee</c> as enforced by the service.</remarks>
        /// <response code="200">Email change verification initiated successfully.</response>
        /// <response code="400">Invalid identifier, email payload, or validation error.</response>
        /// <response code="401">Missing or invalid authentication token.</response>
        /// <response code="403">Authenticated user is not authorized to change this person's email.</response>
        /// <response code="404">Person was not found.</response>
        /// <response code="409">Email address is already in use or conflicts with current state.</response>
        /// <response code="415">Unsupported request content type. Only application/json is accepted.</response>
        /// <response code="422">Request violates a business rule.</response>
        /// <response code="429">Too many login attempts; rate limit exceeded.</response>
        /// <response code="500">Unexpected server or service failure.</response>
        [HttpPost("{personId}/request-email-change")]
        [Authorize]
        [EnableRateLimiting("AuthPolicy")]
        [Consumes("application/json")]
        [ProducesResponseType(typeof(bool), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ApiErrorResponse), StatusCodes.Status400BadRequest)]
        [ProducesResponseType(typeof(ApiErrorResponse), StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(typeof(ApiErrorResponse), StatusCodes.Status403Forbidden)]
        [ProducesResponseType(typeof(ApiErrorResponse), StatusCodes.Status404NotFound)]
        [ProducesResponseType(typeof(ApiErrorResponse), StatusCodes.Status409Conflict)]
        [ProducesResponseType(StatusCodes.Status415UnsupportedMediaType)]
        [ProducesResponseType(typeof(ApiErrorResponse), StatusCodes.Status422UnprocessableEntity)]
        [ProducesResponseType(typeof(ApiErrorResponse), StatusCodes.Status429TooManyRequests)]
        [ProducesResponseType(typeof(ApiErrorResponse), StatusCodes.Status500InternalServerError)]
        public async Task<IActionResult> RequestEmailChangeAsync(int personId, [FromBody] UpdateEmailDto dto, CancellationToken cancellationToken = default)
        {
            _logger.LogInformation("API Request: Email Change Request Received For PersonId: {PersonId}", personId);

            var result = await _service.RequestEmailChangeAsync(personId, dto, cancellationToken);
            return this.ToActionResult(result, _localizer);
        }

        /// <summary>
        /// Verifies the OTP code and confirms the email address change.
        /// </summary>
        /// <param name="personId">The unique person identifier.</param>
        /// <param name="dto">Payload containing the verification code.</param>
        /// <param name="cancellationToken">Token used to cancel the asynchronous request.</param>
        /// <returns><c>true</c> on success, or an error response on failure.</returns>
        /// <remarks>Allowed for the account owner, <c>Admin</c>, or <c>Employee</c> as enforced by the service.</remarks>
        /// <response code="200">Email address verified and updated successfully.</response>
        /// <response code="400">Invalid identifier, verification payload, or validation error.</response>
        /// <response code="401">Missing or invalid authentication token.</response>
        /// <response code="403">Authenticated user is not authorized to confirm this email change.</response>
        /// <response code="404">Person or pending verification request was not found.</response>
        /// <response code="409">Verification code is invalid, expired, or conflicts with current state.</response>
        /// <response code="415">Unsupported request content type. Only application/json is accepted.</response>
        /// <response code="422">Confirmation violates a business rule.</response>
        /// <response code="429">Too many login attempts; rate limit exceeded.</response>
        /// <response code="500">Unexpected server or service failure.</response>
        [HttpPut("{personId}/confirm-email-change")]
        [Authorize]
        [EnableRateLimiting("AuthPolicy")]
        [Consumes("application/json")]
        [ProducesResponseType(typeof(bool), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ApiErrorResponse), StatusCodes.Status400BadRequest)]
        [ProducesResponseType(typeof(ApiErrorResponse), StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(typeof(ApiErrorResponse), StatusCodes.Status403Forbidden)]
        [ProducesResponseType(typeof(ApiErrorResponse), StatusCodes.Status404NotFound)]
        [ProducesResponseType(typeof(ApiErrorResponse), StatusCodes.Status409Conflict)]
        [ProducesResponseType(StatusCodes.Status415UnsupportedMediaType)]
        [ProducesResponseType(typeof(ApiErrorResponse), StatusCodes.Status422UnprocessableEntity)]
        [ProducesResponseType(typeof(ApiErrorResponse), StatusCodes.Status429TooManyRequests)]
        [ProducesResponseType(typeof(ApiErrorResponse), StatusCodes.Status500InternalServerError)]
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

        /// <summary>
        /// Initiates a mobile phone change request and dispatches a verification code.
        /// </summary>
        /// <param name="personId">The unique person identifier.</param>
        /// <param name="dto">Payload containing the requested new mobile phone number.</param>
        /// <param name="cancellationToken">Token used to cancel the asynchronous request.</param>
        /// <returns><c>true</c> on success, or an error response on failure.</returns>
        /// <remarks>Allowed for the account owner, <c>Admin</c>, or <c>Employee</c> as enforced by the service.</remarks>
        /// <response code="200">Mobile phone change verification initiated successfully.</response>
        /// <response code="400">Invalid identifier, mobile payload, or validation error.</response>
        /// <response code="401">Missing or invalid authentication token.</response>
        /// <response code="403">Authenticated user is not authorized to change this person's mobile phone.</response>
        /// <response code="404">Person was not found.</response>
        /// <response code="409">Mobile phone is already in use or conflicts with current state.</response>
        /// <response code="415">Unsupported request content type. Only application/json is accepted.</response>
        /// <response code="422">Request violates a business rule.</response>
        /// <response code="429">Too many login attempts; rate limit exceeded.</response>
        /// <response code="500">Unexpected server or service failure.</response>
        [HttpPost("{personId}/request-mobile-change")]
        [Authorize]
        [EnableRateLimiting("AuthPolicy")]
        [Consumes("application/json")]
        [ProducesResponseType(typeof(bool), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ApiErrorResponse), StatusCodes.Status400BadRequest)]
        [ProducesResponseType(typeof(ApiErrorResponse), StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(typeof(ApiErrorResponse), StatusCodes.Status403Forbidden)]
        [ProducesResponseType(typeof(ApiErrorResponse), StatusCodes.Status404NotFound)]
        [ProducesResponseType(typeof(ApiErrorResponse), StatusCodes.Status409Conflict)]
        [ProducesResponseType(StatusCodes.Status415UnsupportedMediaType)]
        [ProducesResponseType(typeof(ApiErrorResponse), StatusCodes.Status422UnprocessableEntity)]
        [ProducesResponseType(typeof(ApiErrorResponse), StatusCodes.Status429TooManyRequests)]
        [ProducesResponseType(typeof(ApiErrorResponse), StatusCodes.Status500InternalServerError)]
        public async Task<IActionResult> RequestMobilePhoneChangeAsync(int personId, [FromBody] UpdateMobilePhoneDto dto, CancellationToken cancellationToken = default)
        {
            _logger.LogInformation("API Request: MobilePhone Change Request Received For PersonId: {PersonId}", personId);

            var result = await _service.RequestMobilePhoneChangeAsync(personId, dto, cancellationToken);
            return this.ToActionResult(result, _localizer);
        }

        /// <summary>
        /// Verifies the OTP code and confirms the mobile phone number change.
        /// </summary>
        /// <param name="personId">The unique person identifier.</param>
        /// <param name="dto">Payload containing the verification code.</param>
        /// <param name="cancellationToken">Token used to cancel the asynchronous request.</param>
        /// <returns><c>true</c> on success, or an error response on failure.</returns>
        /// <remarks>Allowed for the account owner, <c>Admin</c>, or <c>Employee</c> as enforced by the service.</remarks>
        /// <response code="200">Mobile phone verified and updated successfully.</response>
        /// <response code="400">Invalid identifier, verification payload, or validation error.</response>
        /// <response code="401">Missing or invalid authentication token.</response>
        /// <response code="403">Authenticated user is not authorized to confirm this mobile phone change.</response>
        /// <response code="404">Person or pending verification request was not found.</response>
        /// <response code="409">Verification code is invalid, expired, or conflicts with current state.</response>
        /// <response code="415">Unsupported request content type. Only application/json is accepted.</response>
        /// <response code="422">Confirmation violates a business rule.</response>
        /// <response code="429">Too many login attempts; rate limit exceeded.</response>
        /// <response code="500">Unexpected server or service failure.</response>
        [HttpPut("{personId}/confirm-mobile-change")]
        [Authorize]
        [EnableRateLimiting("AuthPolicy")]
        [Consumes("application/json")]
        [ProducesResponseType(typeof(bool), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ApiErrorResponse), StatusCodes.Status400BadRequest)]
        [ProducesResponseType(typeof(ApiErrorResponse), StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(typeof(ApiErrorResponse), StatusCodes.Status403Forbidden)]
        [ProducesResponseType(typeof(ApiErrorResponse), StatusCodes.Status404NotFound)]
        [ProducesResponseType(typeof(ApiErrorResponse), StatusCodes.Status409Conflict)]
        [ProducesResponseType(StatusCodes.Status415UnsupportedMediaType)]
        [ProducesResponseType(typeof(ApiErrorResponse), StatusCodes.Status422UnprocessableEntity)]
        [ProducesResponseType(typeof(ApiErrorResponse), StatusCodes.Status429TooManyRequests)]
        [ProducesResponseType(typeof(ApiErrorResponse), StatusCodes.Status500InternalServerError)]
        public async Task<IActionResult> VerifyAndConfirmMobilePhoneChangeAsync(int personId, [FromBody] VerifyOtpDto dto, CancellationToken cancellationToken = default)
        {
            _logger.LogInformation("API Request: Verify And Confirm MobilePhone Request Received For PersonId: {PersonId}", personId);

            var result = await _service.VerifyAndConfirmMobilePhoneChangeAsync(personId, dto.VerificationCode, cancellationToken);
            return this.ToActionResult(result, _localizer);
        }
    }
}