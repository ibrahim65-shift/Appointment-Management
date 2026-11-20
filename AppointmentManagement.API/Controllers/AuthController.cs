using AppointmentManagement.API.Common.Responses;
using AppointmentManagement.API.Extensions;
using AppointmentManagement.Business.Common.Localization.Auth;
using AppointmentManagement.Business.DTOs.Auth;
using AppointmentManagement.Business.Interfaces.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.RateLimiting;
using Microsoft.Extensions.Localization;

namespace AppointmentManagement.API.Controllers
{
    /// <summary>
    /// Exposes endpoints for user authentication, session termination, and token renewal.
    /// </summary>
    /// <remarks>
    /// Base route: <c>api/auth</c>.
    /// Login and token refresh endpoints allow anonymous access and are protected by the <c>AuthPolicy</c>
    /// rate limiter, while logout requires a valid authenticated session.
    /// Successful responses return the resulting data directly, while service errors return localized
    /// <see cref="ApiErrorResponse"/> messages based on the <c>Accept-Language</c> header (<c>en</c> or <c>ar</c>).
    /// </remarks>
    [Route("api/[controller]")]
    [ApiController]
    [Produces("application/json")]
    public class AuthController : ControllerBase
    {
        private readonly IAuthService _authService;
        private readonly IStringLocalizer<AuthMessages> _localizer;
        private readonly ILogger<AuthController> _logger;

        /// <summary>
        /// Initializes a new instance of <see cref="AuthController"/>.
        /// </summary>
        /// <param name="service">Service handling authentication and token operations.</param>
        /// <param name="localizer">Localizer providing authentication-specific response messages.</param>
        /// <param name="logger">Logger for recording authentication requests and diagnostics.</param>
        public AuthController(
            IAuthService service,
            IStringLocalizer<AuthMessages> localizer,
            ILogger<AuthController> logger)
        {
            _authService = service;
            _localizer = localizer;
            _logger = logger;
        }

        /// <summary>
        /// Authenticates user credentials and issues access and refresh tokens.
        /// </summary>
        /// <param name="dto">Payload containing user login credentials.</param>
        /// <param name="cancellation">Token used to cancel the asynchronous request.</param>
        /// <returns>The authentication token payload on success, or an error response on failure.</returns>
        /// <remarks>
        /// Allows anonymous access (<c>[AllowAnonymous]</c>) and enforces the <c>AuthPolicy</c> rate limit.
        /// </remarks>
        /// <response code="200">Authentication succeeded and tokens were issued.</response>
        /// <response code="400">Invalid request payload or validation failure.</response>
        /// <response code="401">Invalid credentials or authentication failed.</response>
        /// <response code="415">Unsupported request content type. Only application/json is accepted.</response>
        /// <response code="429">Too many login attempts; rate limit exceeded.</response>
        /// <response code="500">Unexpected server or service failure.</response>
        [HttpPost("login")]
        [AllowAnonymous]
        [EnableRateLimiting("AuthPolicy")]
        [Consumes("application/json")]
        [ProducesResponseType(typeof(AuthResponseDto), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ApiErrorResponse), StatusCodes.Status400BadRequest)]
        [ProducesResponseType(typeof(ApiErrorResponse), StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(StatusCodes.Status415UnsupportedMediaType)]
        [ProducesResponseType(typeof(ApiErrorResponse), StatusCodes.Status429TooManyRequests)]
        [ProducesResponseType(typeof(ApiErrorResponse), StatusCodes.Status500InternalServerError)]
        public async Task<IActionResult> LoginAsync([FromBody] LoginRequestDto dto, CancellationToken cancellation = default)
        {
            _logger.LogInformation("API Request: Login attempt received for user: {UserName}", dto?.UserName);

            var result = await _authService.LoginAsync(dto, cancellation);
            return this.ToActionResult(result, _localizer);
        }

        /// <summary>
        /// Logs out the current session and revokes the provided refresh token if applicable.
        /// </summary>
        /// <param name="dto">Payload containing logout and token revocation details.</param>
        /// <param name="cancellation">Token used to cancel the asynchronous request.</param>
        /// <returns><c>true</c> on success, or an error response on failure.</returns>
        /// <remarks>Requires a valid authenticated user (<c>[Authorize]</c>).</remarks>
        /// <response code="200">Logout completed successfully.</response>
        /// <response code="400">Invalid request payload or validation failure.</response>
        /// <response code="401">Missing or invalid authentication token.</response>
        /// <response code="415">Unsupported request content type. Only application/json is accepted.</response>
        /// <response code="500">Unexpected server or service failure.</response>
        [HttpPost("logout")]
        [Authorize]
        [Consumes("application/json")]
        [ProducesResponseType(typeof(bool), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ApiErrorResponse), StatusCodes.Status400BadRequest)]
        [ProducesResponseType(typeof(ApiErrorResponse), StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(StatusCodes.Status415UnsupportedMediaType)]
        [ProducesResponseType(typeof(ApiErrorResponse), StatusCodes.Status500InternalServerError)]
        public async Task<IActionResult> LogoutAsync([FromBody] LogoutRequestDto dto, CancellationToken cancellation = default)
        {
            _logger.LogInformation("API Request: Logout request received.");

            var result = await _authService.LogoutAsync(dto, cancellation);
            return this.ToActionResult(result, _localizer);
        }

        /// <summary>
        /// Issues a new access token using a valid refresh token.
        /// </summary>
        /// <param name="dto">Payload containing the refresh token.</param>
        /// <param name="cancellation">Token used to cancel the asynchronous request.</param>
        /// <returns>The refreshed token payload on success, or an error response on failure.</returns>
        /// <remarks>
        /// Allows anonymous access (<c>[AllowAnonymous]</c>) and enforces the <c>AuthPolicy</c> rate limit.
        /// </remarks>
        /// <response code="200">Token refreshed successfully.</response>
        /// <response code="400">Invalid request payload or validation failure.</response>
        /// <response code="401">Refresh token is invalid, expired, or revoked.</response>
        /// <response code="415">Unsupported request content type. Only application/json is accepted.</response>
        /// <response code="429">Too many token refresh attempts; rate limit exceeded.</response>
        /// <response code="500">Unexpected server or service failure.</response>
        [HttpPost("refresh")]
        [AllowAnonymous]
        [EnableRateLimiting("AuthPolicy")]
        [Consumes("application/json")]
        [ProducesResponseType(typeof(AuthResponseDto), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ApiErrorResponse), StatusCodes.Status400BadRequest)]
        [ProducesResponseType(typeof(ApiErrorResponse), StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(StatusCodes.Status415UnsupportedMediaType)]
        [ProducesResponseType(typeof(ApiErrorResponse), StatusCodes.Status429TooManyRequests)]
        [ProducesResponseType(typeof(ApiErrorResponse), StatusCodes.Status500InternalServerError)]
        public async Task<IActionResult> RefreshTokenAsync([FromBody] RefreshTokenRequestDto dto, CancellationToken cancellation = default)
        {
            _logger.LogInformation("API Request: Refresh token request received.");

            var result = await _authService.RefreshTokenAsync(dto, cancellation);
            return this.ToActionResult(result, _localizer);
        }
    }
}