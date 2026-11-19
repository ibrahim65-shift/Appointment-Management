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
    [Route("api/[controller]")]
    [ApiController]
    public class AuthController : ControllerBase
    {
        private readonly IAuthService _authService;
        private readonly IStringLocalizer<AuthMessages> _localizer;
        private readonly ILogger<AuthController> _logger;

        public AuthController(
            IAuthService service,
            IStringLocalizer<AuthMessages> localizer,
            ILogger<AuthController> logger)
        {
            _authService = service;
            _localizer = localizer;
            _logger = logger;
        }

        [HttpPost("login")]
        [AllowAnonymous]
        [EnableRateLimiting("AuthPolicy")]
        public async Task<IActionResult> LoginAsync([FromBody] LoginRequestDto dto, CancellationToken cancellation = default)
        {
            _logger.LogInformation("API Request: Login attempt received for user: {UserName}", dto?.UserName);

            var result = await _authService.LoginAsync(dto, cancellation);
            return this.ToActionResult(result, _localizer);
        }

        [HttpPost("logout")]
        [Authorize]
        public async Task<IActionResult> LogoutAsync([FromBody] LogoutRequestDto dto, CancellationToken cancellation = default)
        {
            _logger.LogInformation("API Request: Logout request received.");

            var result = await _authService.LogoutAsync(dto, cancellation);
            return this.ToActionResult(result, _localizer);
        }

        [HttpPost("refresh")]
        [AllowAnonymous]
        [EnableRateLimiting("AuthPolicy")]
        public async Task<IActionResult> RefreshTokenAsync([FromBody] RefreshTokenRequestDto dto, CancellationToken cancellation = default)
        {
            _logger.LogInformation("API Request: Refresh token request received.");

            var result = await _authService.RefreshTokenAsync(dto, cancellation);
            return this.ToActionResult(result, _localizer);
        }
    }
}