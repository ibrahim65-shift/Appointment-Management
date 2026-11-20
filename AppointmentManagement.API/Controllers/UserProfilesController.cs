using AppointmentManagement.API.Common.Responses;
using AppointmentManagement.API.Extensions;
using AppointmentManagement.Business.Common.Localization.UserProfiles;
using AppointmentManagement.Business.DTOs.UserProfiles;
using AppointmentManagement.Business.Interfaces.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Localization;

namespace AppointmentManagement.API.Controllers
{
    /// <summary>
    /// Exposes endpoints for retrieving and creating or updating a user's profile.
    /// </summary>
    /// <remarks>
    /// Base route: <c>api/users/{userId:int}/profile</c>.
    /// All endpoints require authentication (<c>[Authorize]</c>), with ownership or role rules enforced
    /// as configured by the service layer. Successful responses return profile data directly, while errors
    /// return localized <see cref="ApiErrorResponse"/> messages based on <c>Accept-Language</c> (<c>en</c> or <c>ar</c>).
    /// </remarks>
    [Route("api/users/{userId:int}/profile")]
    [ApiController]
    [Authorize]
    [Produces("application/json")]
    public class UserProfilesController : ControllerBase
    {
        private readonly IUserProfileService _profileService;
        private readonly ILogger<UserProfilesController> _logger;
        private readonly IStringLocalizer<UserProfileMessages> _localizer;

        /// <summary>
        /// Initializes a new instance of <see cref="UserProfilesController"/>.
        /// </summary>
        /// <param name="profileService">Service handling user profile retrieval and upsert operations.</param>
        /// <param name="logger">Logger for recording incoming requests and diagnostics.</param>
        /// <param name="localizer">Localizer providing user-profile-specific response messages.</param>
        public UserProfilesController(
            IUserProfileService profileService,
            ILogger<UserProfilesController> logger,
            IStringLocalizer<UserProfileMessages> localizer)
        {
            _profileService = profileService;
            _logger = logger;
            _localizer = localizer;
        }

        /// <summary>
        /// Retrieves the profile for a specified user.
        /// </summary>
        /// <param name="userId">The unique user identifier.</param>
        /// <param name="cancellationToken">Token used to cancel the asynchronous request.</param>
        /// <returns>The <see cref="UserProfileDto"/> on success, or an error response on failure.</returns>
        /// <response code="200">User profile retrieved successfully.</response>
        /// <response code="400">Invalid user identifier or validation error.</response>
        /// <response code="401">Missing or invalid authentication token.</response>
        /// <response code="403">Authenticated user is not authorized to view this profile.</response>
        /// <response code="404">User or profile was not found.</response>
        /// <response code="500">Unexpected server or service failure.</response>
        [HttpGet]
        [ProducesResponseType(typeof(UserProfileDto), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ApiErrorResponse), StatusCodes.Status400BadRequest)]
        [ProducesResponseType(typeof(ApiErrorResponse), StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(typeof(ApiErrorResponse), StatusCodes.Status403Forbidden)]
        [ProducesResponseType(typeof(ApiErrorResponse), StatusCodes.Status404NotFound)]
        [ProducesResponseType(typeof(ApiErrorResponse), StatusCodes.Status500InternalServerError)]
        public async Task<IActionResult> GetProfile([FromRoute] int userId, CancellationToken cancellationToken = default)
        {
            var result = await _profileService.GetProfileByUserIdAsync(userId, cancellationToken);
            return this.ToActionResult(result, _localizer);
        }

        /// <summary>
        /// Creates or updates the profile for a specified user.
        /// </summary>
        /// <param name="userId">The unique user identifier.</param>
        /// <param name="dto">Payload containing profile data to create or update.</param>
        /// <param name="cancellationToken">Token used to cancel the asynchronous request.</param>
        /// <returns>The saved <see cref="UserProfileDto"/> or operation result on success, or an error response on failure.</returns>
        /// <response code="200">User profile saved successfully.</response>
        /// <response code="400">Invalid user identifier, payload, or validation error.</response>
        /// <response code="401">Missing or invalid authentication token.</response>
        /// <response code="403">Authenticated user is not authorized to modify this profile.</response>
        /// <response code="404">Target user was not found.</response>
        /// <response code="409">Profile update conflicts with existing data or state.</response>
        /// <response code="415">Unsupported request content type. Only application/json is accepted.</response>
        /// <response code="422">Request violates a profile business rule.</response>
        /// <response code="500">Unexpected server or service failure.</response>
        [HttpPut]
        [Consumes("application/json")]
        [ProducesResponseType(typeof(UserProfileDto), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ApiErrorResponse), StatusCodes.Status400BadRequest)]
        [ProducesResponseType(typeof(ApiErrorResponse), StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(typeof(ApiErrorResponse), StatusCodes.Status403Forbidden)]
        [ProducesResponseType(typeof(ApiErrorResponse), StatusCodes.Status404NotFound)]
        [ProducesResponseType(typeof(ApiErrorResponse), StatusCodes.Status409Conflict)]
        [ProducesResponseType(StatusCodes.Status415UnsupportedMediaType)]
        [ProducesResponseType(typeof(ApiErrorResponse), StatusCodes.Status422UnprocessableEntity)]
        [ProducesResponseType(typeof(ApiErrorResponse), StatusCodes.Status500InternalServerError)]
        public async Task<IActionResult> UpsertProfile([FromRoute] int userId, [FromBody] UpdateUserProfileDto dto, CancellationToken cancellationToken = default)
        {
            var result = await _profileService.UpsertProfileAsync(userId, dto, cancellationToken);
            return this.ToActionResult(result, _localizer);
        }
    }
}