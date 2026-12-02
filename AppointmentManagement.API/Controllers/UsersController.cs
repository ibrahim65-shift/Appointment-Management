using AppointmentManagement.API.Common.Responses;
using AppointmentManagement.API.Extensions;
using AppointmentManagement.Business.Common.Localization.Users;
using AppointmentManagement.Business.Common.Pagination;
using AppointmentManagement.Business.DTOs.Users;
using AppointmentManagement.Business.Interfaces.Services;
using AppointmentManagement.Domain.Enums;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.RateLimiting;
using Microsoft.Extensions.Localization;
using System.ComponentModel.DataAnnotations;

namespace AppointmentManagement.API.Controllers
{
    /// <summary>
    /// Exposes endpoints for user queries, account creation, role and status management, and password flows.
    /// </summary>
    /// <remarks>
    /// Base route: <c>api/users</c>.
    /// Password recovery (<c>forget-password</c>) and password reset (<c>reset-password</c>) allow anonymous
    /// access, user creation requires <c>Admin</c> or <c>Employee</c>, and administrative user inspection,
    /// paging, role updates, and status toggling require <c>Admin</c>.
    /// Successful responses return data directly, while errors return localized <see cref="ApiErrorResponse"/>
    /// messages based on <c>Accept-Language</c> (<c>en</c> or <c>ar</c>).
    /// </remarks>
    [Route("api/[controller]")]
    [ApiController]
    [Authorize]
    [Produces("application/json")]
    public class UsersController : ControllerBase
    {
        private readonly IUserService _service;
        private readonly ILogger<UsersController> _logger;
        private readonly IStringLocalizer<UserMessages> _localizer;

        /// <summary>
        /// Initializes a new instance of <see cref="UsersController"/>.
        /// </summary>
        /// <param name="service">Service handling user management and password operations.</param>
        /// <param name="logger">Logger for recording incoming requests and warnings.</param>
        /// <param name="localizer">Localizer providing user-specific response messages.</param>
        public UsersController(IUserService service, ILogger<UsersController> logger, IStringLocalizer<UserMessages> localizer)
        {
            _service = service;
            _logger = logger;
            _localizer = localizer;
        }

        //========================
        // Read Operations
        //========================

        /// <summary>
        /// Retrieves basic user information by identifier.
        /// </summary>
        /// <param name="id">The unique user identifier.</param>
        /// <param name="cancellationToken">Token used to cancel the asynchronous request.</param>
        /// <returns>The <see cref="UserDto"/> on success, or an error response on failure.</returns>
        /// <response code="200">User retrieved successfully.</response>
        /// <response code="400">Invalid user identifier or validation error.</response>
        /// <response code="404">User was not found.</response>
        /// <response code="500">Unexpected server or service failure.</response>
        [HttpGet("{id:int}")]
        [ProducesResponseType(typeof(UserDto), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ApiErrorResponse), StatusCodes.Status400BadRequest)]
        [ProducesResponseType(typeof(ApiErrorResponse), StatusCodes.Status404NotFound)]
        [ProducesResponseType(typeof(ApiErrorResponse), StatusCodes.Status500InternalServerError)]
        public async Task<IActionResult> GetUserByIdAsync(int id, CancellationToken cancellationToken = default)
        {
            var result = await _service.GetUserByIdAsync(id, cancellationToken);
            return this.ToActionResult(result, _localizer);
        }

        /// <summary>
        /// Retrieves basic user information by username.
        /// </summary>
        /// <param name="userName">The unique username.</param>
        /// <param name="cancellationToken">Token used to cancel the asynchronous request.</param>
        /// <returns>The <see cref="UserDto"/> on success, or an error response on failure.</returns>
        /// <response code="200">User retrieved successfully.</response>
        /// <response code="400">Invalid or missing username.</response>
        /// <response code="404">No user found with the specified username.</response>
        /// <response code="500">Unexpected server or service failure.</response>
        [HttpGet("username/{userName}")]
        [ProducesResponseType(typeof(UserDto), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ApiErrorResponse), StatusCodes.Status400BadRequest)]
        [ProducesResponseType(typeof(ApiErrorResponse), StatusCodes.Status404NotFound)]
        [ProducesResponseType(typeof(ApiErrorResponse), StatusCodes.Status500InternalServerError)]
        public async Task<IActionResult> GetUserByUserNameAsync(string userName, CancellationToken cancellationToken = default)
        {
            var result = await _service.GetUserByUserNameAsync(userName, cancellationToken);
            return this.ToActionResult(result, _localizer);
        }

        /// <summary>
        /// Retrieves extended user details by identifier.
        /// </summary>
        /// <param name="id">The unique user identifier.</param>
        /// <param name="cancellationToken">Token used to cancel the asynchronous request.</param>
        /// <returns>The <see cref="UserDetailsDto"/> on success, or an error response on failure.</returns>
        /// <remarks>Restricted to users in the <c>Admin</c> role.</remarks>
        /// <response code="200">User details retrieved successfully.</response>
        /// <response code="400">Invalid user identifier or validation error.</response>
        /// <response code="401">Missing or invalid authentication token.</response>
        /// <response code="403">Authenticated user lacks the <c>Admin</c> role.</response>
        /// <response code="404">User was not found.</response>
        /// <response code="500">Unexpected server or service failure.</response>
        [HttpGet("details-Id/{id:int}")]
        [Authorize(Roles = "Admin")]
        [ProducesResponseType(typeof(UserDetailsDto), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ApiErrorResponse), StatusCodes.Status400BadRequest)]
        [ProducesResponseType(typeof(ApiErrorResponse), StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(typeof(ApiErrorResponse), StatusCodes.Status403Forbidden)]
        [ProducesResponseType(typeof(ApiErrorResponse), StatusCodes.Status404NotFound)]
        [ProducesResponseType(typeof(ApiErrorResponse), StatusCodes.Status500InternalServerError)]
        public async Task<IActionResult> GetUserDetailsByIdAsync(int id, CancellationToken cancellationToken = default)
        {
            var result = await _service.GetUserDetailsByIdAsync(id, cancellationToken);
            return this.ToActionResult(result, _localizer);
        }

        /// <summary>
        /// Retrieves extended user details by username.
        /// </summary>
        /// <param name="userName">The unique username.</param>
        /// <param name="cancellationToken">Token used to cancel the asynchronous request.</param>
        /// <returns>The <see cref="UserDetailsDto"/> on success, or an error response on failure.</returns>
        /// <remarks>Restricted to users in the <c>Admin</c> role.</remarks>
        /// <response code="200">User details retrieved successfully.</response>
        /// <response code="400">Invalid or missing username.</response>
        /// <response code="401">Missing or invalid authentication token.</response>
        /// <response code="403">Authenticated user lacks the <c>Admin</c> role.</response>
        /// <response code="404">No user found with the specified username.</response>
        /// <response code="500">Unexpected server or service failure.</response>
        [HttpGet("details-username/{userName}")]
        [Authorize(Roles = "Admin")]
        [ProducesResponseType(typeof(UserDetailsDto), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ApiErrorResponse), StatusCodes.Status400BadRequest)]
        [ProducesResponseType(typeof(ApiErrorResponse), StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(typeof(ApiErrorResponse), StatusCodes.Status403Forbidden)]
        [ProducesResponseType(typeof(ApiErrorResponse), StatusCodes.Status404NotFound)]
        [ProducesResponseType(typeof(ApiErrorResponse), StatusCodes.Status500InternalServerError)]
        public async Task<IActionResult> GetUserDetailsByUserNameAsync(string userName, CancellationToken cancellationToken = default)
        {
            var result = await _service.GetUserDetailsByUserNameAsync(userName, cancellationToken);
            return this.ToActionResult(result, _localizer);
        }

        /// <summary>
        /// Retrieves a paginated list of users.
        /// </summary>
        /// <param name="pageNumber">1-based page number (default is <c>1</c>).</param>
        /// <param name="pageSize">Items per page between <c>1</c> and <c>100</c> (default is <c>20</c>).</param>
        /// <param name="cancellationToken">Token used to cancel the asynchronous request.</param>
        /// <returns>A <see cref="PagedResult{T}"/> of <see cref="UserDto"/> on success, or an error response on failure.</returns>
        /// <remarks>Restricted to users in the <c>Admin</c> role.</remarks>
        /// <response code="200">Paginated users retrieved successfully.</response>
        /// <response code="400">Pagination parameters are out of range or invalid.</response>
        /// <response code="401">Missing or invalid authentication token.</response>
        /// <response code="403">Authenticated user lacks the <c>Admin</c> role.</response>
        /// <response code="500">Unexpected server or service failure.</response>
        [HttpGet("paged")]
        [Authorize(Roles = "Admin")]
        [ProducesResponseType(typeof(PagedResult<UserDto>), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ApiErrorResponse), StatusCodes.Status400BadRequest)]
        [ProducesResponseType(typeof(ApiErrorResponse), StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(typeof(ApiErrorResponse), StatusCodes.Status403Forbidden)]
        [ProducesResponseType(typeof(ApiErrorResponse), StatusCodes.Status500InternalServerError)]
        public async Task<IActionResult> GetPageAsync([FromQuery, Range(1, int.MaxValue)] int pageNumber = 1,
            [FromQuery, Range(1, 100)] int pageSize = 20, CancellationToken cancellationToken = default)
        {
            var result = await _service.GetPageAsync(pageNumber, pageSize, cancellationToken);
            return this.ToActionResult(result, _localizer);
        }

        //========================
        // Write Operations
        //========================

        /// <summary>
        /// Creates a new user account.
        /// </summary>
        /// <param name="dto">Payload containing user creation details.</param>
        /// <param name="cancellationToken">Token used to cancel the asynchronous request.</param>
        /// <returns>The created <see cref="UserDto"/> on success, or an error response on failure.</returns>
        /// <remarks>Restricted to users in the <c>Admin</c> or <c>Employee</c> role.</remarks>
        /// <response code="201">User account created successfully.</response>
        /// <response code="400">Invalid request payload or validation failure.</response>
        /// <response code="401">Missing or invalid authentication token.</response>
        /// <response code="403">Authenticated user lacks required <c>Admin</c> or <c>Employee</c> role.</response>
        /// <response code="404">Referenced person or role was not found.</response>
        /// <response code="409">Username or person already has an account or conflicts with an existing record.</response>
        /// <response code="415">Unsupported request content type. Only application/json is accepted.</response>
        /// <response code="422">Request violates a user business rule.</response>
        /// <response code="500">Unexpected server or service failure.</response>
        [HttpPost("")]
        [Authorize(Roles = "Admin,Employee")]
        [Consumes("application/json")]
        [ProducesResponseType(typeof(UserDto), StatusCodes.Status201Created)]
        [ProducesResponseType(typeof(ApiErrorResponse), StatusCodes.Status400BadRequest)]
        [ProducesResponseType(typeof(ApiErrorResponse), StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(typeof(ApiErrorResponse), StatusCodes.Status403Forbidden)]
        [ProducesResponseType(typeof(ApiErrorResponse), StatusCodes.Status404NotFound)]
        [ProducesResponseType(typeof(ApiErrorResponse), StatusCodes.Status409Conflict)]
        [ProducesResponseType(StatusCodes.Status415UnsupportedMediaType)]
        [ProducesResponseType(typeof(ApiErrorResponse), StatusCodes.Status422UnprocessableEntity)]
        [ProducesResponseType(typeof(ApiErrorResponse), StatusCodes.Status500InternalServerError)]
        public async Task<IActionResult> CreateUserAsync([FromBody] CreateUserDto dto, CancellationToken cancellationToken = default)
        {
            _logger.LogInformation("API Request: Attempting to create user with username: {UserName} for PersonId: {PersonId}", dto?.UserName, dto?.PersonId);

            var result = await _service.CreateUserAsync(dto, cancellationToken);

            if (!result.Success)
                _logger.LogWarning("API Warning: Failed to create user. Error: {Errors}", result.Errors);

            return this.ToActionResult(result, _localizer);
        }

        /// <summary>
        /// Updates the assigned role of an existing user.
        /// </summary>
        /// <param name="targetUserId">The unique identifier of the target user.</param>
        /// <param name="newRoleId">The identifier of the new role to assign.</param>
        /// <param name="cancellationToken">Token used to cancel the asynchronous request.</param>
        /// <returns><c>true</c> on success, or an error response on failure.</returns>
        /// <remarks>Restricted to users in the <c>Admin</c> role.</remarks>
        /// <response code="200">User role updated successfully.</response>
        /// <response code="400">Invalid user or role identifier, or validation error.</response>
        /// <response code="401">Missing or invalid authentication token.</response>
        /// <response code="403">Authenticated user lacks the <c>Admin</c> role.</response>
        /// <response code="404">Target user or role was not found.</response>
        /// <response code="409">Role update conflicts with current user state.</response>
        /// <response code="422">Role update violates a business rule.</response>
        /// <response code="500">Unexpected server or service failure.</response>
        [HttpPut("{targetUserId:int}/role/{newRoleId:int}")]
        [Authorize(Roles = "Admin")]
        [ProducesResponseType(typeof(bool), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ApiErrorResponse), StatusCodes.Status400BadRequest)]
        [ProducesResponseType(typeof(ApiErrorResponse), StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(typeof(ApiErrorResponse), StatusCodes.Status403Forbidden)]
        [ProducesResponseType(typeof(ApiErrorResponse), StatusCodes.Status404NotFound)]
        [ProducesResponseType(typeof(ApiErrorResponse), StatusCodes.Status409Conflict)]
        [ProducesResponseType(typeof(ApiErrorResponse), StatusCodes.Status422UnprocessableEntity)]
        [ProducesResponseType(typeof(ApiErrorResponse), StatusCodes.Status500InternalServerError)]
        public async Task<IActionResult> UpdateUserRoleAsync([FromRoute] int targetUserId, [FromRoute] int newRoleId, CancellationToken cancellationToken = default)
        {
            _logger.LogInformation("API Request: Attempting to update role for UserId: {TargetUserId} to RoleId: {NewRoleId}", targetUserId, newRoleId);

            var result = await _service.UpdateUserRoleAsync(targetUserId, newRoleId, cancellationToken);

            if (!result.Success)
                _logger.LogWarning("API Warning: Failed to update role for UserId: {TargetUserId}. Error: {Errors}", targetUserId, result.Errors);

            return this.ToActionResult(result, _localizer);
        }

        /// <summary>
        /// Toggles the active status of an existing user account.
        /// </summary>
        /// <param name="targetUserId">The unique identifier of the target user.</param>
        /// <param name="cancellationToken">Token used to cancel the asynchronous request.</param>
        /// <returns><c>true</c> on success, or an error response on failure.</returns>
        /// <remarks>Restricted to users in the <c>Admin</c> role.</remarks>
        /// <response code="200">User active status toggled successfully.</response>
        /// <response code="400">Invalid user identifier or validation error.</response>
        /// <response code="401">Missing or invalid authentication token.</response>
        /// <response code="403">Authenticated user lacks the <c>Admin</c> role.</response>
        /// <response code="404">Target user was not found.</response>
        /// <response code="409">Status toggle conflicts with current user state.</response>
        /// <response code="422">Status toggle violates a business rule.</response>
        /// <response code="500">Unexpected server or service failure.</response>
        [HttpPatch("{targetUserId:int}/toggle-status")]
        [Authorize(Roles = "Admin")]
        [ProducesResponseType(typeof(bool), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ApiErrorResponse), StatusCodes.Status400BadRequest)]
        [ProducesResponseType(typeof(ApiErrorResponse), StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(typeof(ApiErrorResponse), StatusCodes.Status403Forbidden)]
        [ProducesResponseType(typeof(ApiErrorResponse), StatusCodes.Status404NotFound)]
        [ProducesResponseType(typeof(ApiErrorResponse), StatusCodes.Status409Conflict)]
        [ProducesResponseType(typeof(ApiErrorResponse), StatusCodes.Status422UnprocessableEntity)]
        [ProducesResponseType(typeof(ApiErrorResponse), StatusCodes.Status500InternalServerError)]
        public async Task<IActionResult> ToggleUserActiveStatusAsync([FromRoute] int targetUserId, CancellationToken cancellationToken = default)
        {
            _logger.LogInformation("API Request: Attempting to toggle active status for UserId: {TargetUserId}", targetUserId);

            var result = await _service.ToggleUserActiveStatusAsync(targetUserId, cancellationToken);

            if (!result.Success)
                _logger.LogWarning("API Warning: Failed to toggle status for UserId: {TargetUserId}. Error: {Errors}", targetUserId, result.Errors);

            return this.ToActionResult(result, _localizer);
        }

        /// <summary>
        /// Changes the password for the authenticated user account.
        /// </summary>
        /// <param name="dto">Payload containing current and new password details.</param>
        /// <param name="cancellationToken">Token used to cancel the asynchronous request.</param>
        /// <returns><c>true</c> on success, or an error response on failure.</returns>
        /// <response code="200">Password changed successfully.</response>
        /// <response code="400">Invalid request payload or validation failure.</response>
        /// <response code="401">Missing/invalid authentication token or incorrect current password.</response>
        /// <response code="415">Unsupported request content type. Only application/json is accepted.</response>
        /// <response code="422">New password violates password policy or business rule.</response>
        /// <response code="429">Too many login attempts; rate limit exceeded.</response>
        /// <response code="500">Unexpected server or service failure.</response>
        [HttpPost("change-password")]
        [EnableRateLimiting("AuthPolicy")]
        [Consumes("application/json")]
        [ProducesResponseType(typeof(bool), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ApiErrorResponse), StatusCodes.Status400BadRequest)]
        [ProducesResponseType(typeof(ApiErrorResponse), StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(StatusCodes.Status415UnsupportedMediaType)]
        [ProducesResponseType(typeof(ApiErrorResponse), StatusCodes.Status422UnprocessableEntity)]
        [ProducesResponseType(typeof(ApiErrorResponse), StatusCodes.Status429TooManyRequests)]
        [ProducesResponseType(typeof(ApiErrorResponse), StatusCodes.Status500InternalServerError)]
        public async Task<IActionResult> ChangePasswordAsync([FromBody] ChangePasswordDto dto, CancellationToken cancellationToken = default)
        {
            _logger.LogInformation("API Request: User attempting to change password.");

            var result = await _service.ChangePasswordAsync(dto, cancellationToken);

            if (!result.Success)
                _logger.LogWarning("API Warning: Password change failed. Error: {Errors}", result.Errors);

            return this.ToActionResult(result, _localizer);
        }

        /// <summary>
        /// Initiates a password recovery flow for a user identifier.
        /// </summary>
        /// <param name="identifier">The user's recovery identifier (such as email, username, or mobile).</param>
        /// <param name="recoveryType">The recovery delivery channel or mechanism.</param>
        /// <param name="cancellationToken">Token used to cancel the asynchronous request.</param>
        /// <returns><c>true</c> on success, or an error response on failure.</returns>
        /// <remarks>Allows anonymous access (<c>[AllowAnonymous]</c>).</remarks>
        /// <response code="200">Password recovery request processed successfully.</response>
        /// <response code="400">Invalid or missing recovery identifier or recovery type.</response>
        /// <response code="404">No matching account was found.</response>
        /// <response code="422">Recovery request violates a business rule.</response>
        /// <response code="429">Too many login attempts; rate limit exceeded.</response>
        /// <response code="500">Unexpected server or service failure.</response>
        [HttpPost("forget-password")]
        [EnableRateLimiting("AuthPolicy")]
        [AllowAnonymous]
        [ProducesResponseType(typeof(bool), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ApiErrorResponse), StatusCodes.Status400BadRequest)]
        [ProducesResponseType(typeof(ApiErrorResponse), StatusCodes.Status404NotFound)]
        [ProducesResponseType(typeof(ApiErrorResponse), StatusCodes.Status422UnprocessableEntity)]
        [ProducesResponseType(typeof(ApiErrorResponse), StatusCodes.Status429TooManyRequests)]
        [ProducesResponseType(typeof(ApiErrorResponse), StatusCodes.Status500InternalServerError)]
        public async Task<IActionResult> ForgetPasswordAsync([FromQuery] string identifier, [FromQuery] enRecoveryType recoveryType, CancellationToken cancellationToken = default)
        {
            _logger.LogInformation("API Request: Password recovery requested for identifier: {Identifier} using type: {RecoveryType}", identifier, recoveryType);

            var result = await _service.ForgetPasswordAsync(identifier, recoveryType, cancellationToken);
            return this.ToActionResult(result, _localizer);
        }

        /// <summary>
        /// Resets a user's password using a valid recovery/verification code.
        /// </summary>
        /// <param name="dto">Payload containing the identifier, reset code, and new password.</param>
        /// <param name="cancellationToken">Token used to cancel the asynchronous request.</param>
        /// <returns><c>true</c> on success, or an error response on failure.</returns>
        /// <remarks>Allows anonymous access (<c>[AllowAnonymous]</c>).</remarks>
        /// <response code="200">Password reset completed successfully.</response>
        /// <response code="400">Invalid request payload or validation failure.</response>
        /// <response code="404">Account or reset request was not found.</response>
        /// <response code="409">Reset code is invalid, expired, or conflicts with current state.</response>
        /// <response code="415">Unsupported request content type. Only application/json is accepted.</response>
        /// <response code="422">New password or reset request violates a business rule.</response>
        /// <response code="429">Too many login attempts; rate limit exceeded.</response>
        /// <response code="500">Unexpected server or service failure.</response>
        [HttpPost("reset-password")]
        [EnableRateLimiting("AuthPolicy")]
        [AllowAnonymous]
        [Consumes("application/json")]
        [ProducesResponseType(typeof(bool), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ApiErrorResponse), StatusCodes.Status400BadRequest)]
        [ProducesResponseType(typeof(ApiErrorResponse), StatusCodes.Status404NotFound)]
        [ProducesResponseType(typeof(ApiErrorResponse), StatusCodes.Status409Conflict)]
        [ProducesResponseType(StatusCodes.Status415UnsupportedMediaType)]
        [ProducesResponseType(typeof(ApiErrorResponse), StatusCodes.Status422UnprocessableEntity)]
        [ProducesResponseType(typeof(ApiErrorResponse), StatusCodes.Status429TooManyRequests)]
        [ProducesResponseType(typeof(ApiErrorResponse), StatusCodes.Status500InternalServerError)]
        public async Task<IActionResult> ResetPasswordAsync([FromBody] ResetPasswordDto dto, CancellationToken cancellationToken = default)
        {
            _logger.LogInformation("API Request: Password reset attempt for identifier: {Identifier}", dto?.Identifier);

            var result = await _service.ResetPasswordAsync(dto, cancellationToken);

            if (!result.Success)
                _logger.LogWarning("API Warning: Password reset failed for identifier: {Identifier}. Error: {Errors}", dto?.Identifier, result.Errors);

            return this.ToActionResult(result, _localizer);
        }
    }
}