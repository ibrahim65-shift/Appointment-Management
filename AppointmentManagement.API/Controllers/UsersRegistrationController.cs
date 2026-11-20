using AppointmentManagement.API.Common.Responses;
using AppointmentManagement.API.Extensions;
using AppointmentManagement.Business.Common.Localization.UsersRegistration;
using AppointmentManagement.Business.DTOs.Registration;
using AppointmentManagement.Business.Interfaces.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Localization;

namespace AppointmentManagement.API.Controllers
{
    /// <summary>
    /// Exposes an endpoint for registering new user accounts.
    /// </summary>
    /// <remarks>
    /// Base route: <c>api/usersregistration</c>.
    /// Allows anonymous access (<c>[AllowAnonymous]</c>) for self-registration. Successful responses return
    /// registration result data directly, while errors return localized <see cref="ApiErrorResponse"/>
    /// messages based on <c>Accept-Language</c> (<c>en</c> or <c>ar</c>).
    /// </remarks>
    [Route("api/[controller]")]
    [ApiController]
    [Produces("application/json")]
    public class UsersRegistrationController : ControllerBase
    {
        private readonly IUserRegistrationService _service;
        private readonly IStringLocalizer<UsersRegistrationMessages> _localizer;

        /// <summary>
        /// Initializes a new instance of <see cref="UsersRegistrationController"/>.
        /// </summary>
        /// <param name="service">Service handling new user registration workflows.</param>
        /// <param name="localizer">Localizer providing registration-specific response messages.</param>
        public UsersRegistrationController(IUserRegistrationService service,
            IStringLocalizer<UsersRegistrationMessages> localizer)
        {
            _service = service;
            _localizer = localizer;
        }

        /// <summary>
        /// Registers a new user account.
        /// </summary>
        /// <param name="dto">Payload containing new user registration details.</param>
        /// <param name="cancellationToken">Token used to cancel the asynchronous request.</param>
        /// <returns>The created user registration data on success, or an error response on failure.</returns>
        /// <remarks>Allows anonymous access (<c>[AllowAnonymous]</c>).</remarks>
        /// <response code="201">User registered successfully.</response>
        /// <response code="400">Invalid request payload or validation failure.</response>
        /// <response code="409">Username, email, or account already exists or conflicts with existing data.</response>
        /// <response code="415">Unsupported request content type. Only application/json is accepted.</response>
        /// <response code="422">Registration request violates a business rule.</response>
        /// <response code="500">Unexpected server or service failure.</response>
        [HttpPost]
        [AllowAnonymous]
        [Consumes("application/json")]
        [ProducesResponseType(typeof(RegisterUserDto), StatusCodes.Status201Created)]
        [ProducesResponseType(typeof(ApiErrorResponse), StatusCodes.Status400BadRequest)]
        [ProducesResponseType(typeof(ApiErrorResponse), StatusCodes.Status409Conflict)]
        [ProducesResponseType(StatusCodes.Status415UnsupportedMediaType)]
        [ProducesResponseType(typeof(ApiErrorResponse), StatusCodes.Status422UnprocessableEntity)]
        [ProducesResponseType(typeof(ApiErrorResponse), StatusCodes.Status500InternalServerError)]
        public async Task<IActionResult> RegisterNewUserAsync([FromBody] RegisterUserDto dto, CancellationToken cancellationToken = default)
        {
            var result = await _service.RegisterNewUserAsync(dto, cancellationToken);
            return this.ToActionResult(result, _localizer);
        }
    }
}