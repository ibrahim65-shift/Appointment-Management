using AppointmentManagement.API.Common.Responses;
using AppointmentManagement.API.Extensions;
using AppointmentManagement.Business.Common.Localization.Lookups;
using AppointmentManagement.Business.DTOs.Lookups;
using AppointmentManagement.Business.Interfaces.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Localization;

namespace AppointmentManagement.API.Controllers
{
    /// <summary>
    /// Exposes lookup endpoints for payment methods, payment statuses, appointment statuses, and system roles.
    /// </summary>
    /// <remarks>
    /// Base route: <c>api/lookups</c>.
    /// Payment methods, payment statuses, and appointment statuses allow anonymous access, while roles
    /// require the <c>Admin</c> role. Successful responses return lookup items directly, while errors return
    /// localized <see cref="ApiErrorResponse"/> messages based on <c>Accept-Language</c> (<c>en</c> or <c>ar</c>).
    /// </remarks>
    [Route("api/[controller]")]
    [ApiController]
    [Produces("application/json")]
    public class LookupsController : ControllerBase
    {
        private readonly ILookupService _service;
        private readonly IStringLocalizer<LookupMessages> _localizer;

        /// <summary>
        /// Initializes a new instance of <see cref="LookupsController"/>.
        /// </summary>
        /// <param name="service">Service providing lookup data.</param>
        /// <param name="localizer">Localizer providing lookup-specific response messages.</param>
        public LookupsController(ILookupService service, IStringLocalizer<LookupMessages> localizer)
        {
            _service = service;
            _localizer = localizer;
        }

        /// <summary>
        /// Retrieves available payment methods.
        /// </summary>
        /// <param name="cancellationToken">Token used to cancel the asynchronous request.</param>
        /// <returns>The list of payment methods on success, or an error response on failure.</returns>
        /// <remarks>Allows anonymous access (<c>[AllowAnonymous]</c>).</remarks>
        /// <response code="200">Payment methods retrieved successfully.</response>
        /// <response code="500">Unexpected server or service failure.</response>
        [HttpGet("payment-methods")]
        [AllowAnonymous]
        [ProducesResponseType(typeof(IEnumerable<PaymentMethodDto>), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ApiErrorResponse), StatusCodes.Status500InternalServerError)]
        public async Task<IActionResult> GetPaymentMethodsAsync(CancellationToken cancellationToken = default)
        {
            var result = await _service.GetPaymentMethodsAsync(cancellationToken);
            return this.ToActionResult(result, _localizer);
        }

        /// <summary>
        /// Retrieves available payment statuses.
        /// </summary>
        /// <param name="cancellationToken">Token used to cancel the asynchronous request.</param>
        /// <returns>The list of payment statuses on success, or an error response on failure.</returns>
        /// <remarks>Allows anonymous access (<c>[AllowAnonymous]</c>).</remarks>
        /// <response code="200">Payment statuses retrieved successfully.</response>
        /// <response code="500">Unexpected server or service failure.</response>
        [HttpGet("payment-statuses")]
        [AllowAnonymous]
        [ProducesResponseType(typeof(IEnumerable<PaymentStatusDto>), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ApiErrorResponse), StatusCodes.Status500InternalServerError)]
        public async Task<IActionResult> GetPaymentStatusesAsync(CancellationToken cancellationToken = default)
        {
            var result = await _service.GetPaymentStatusesAsync(cancellationToken);
            return this.ToActionResult(result, _localizer);
        }

        /// <summary>
        /// Retrieves available system roles.
        /// </summary>
        /// <param name="cancellationToken">Token used to cancel the asynchronous request.</param>
        /// <returns>The list of roles on success, or an error response on failure.</returns>
        /// <remarks>Restricted to users in the <c>Admin</c> role.</remarks>
        /// <response code="200">Roles retrieved successfully.</response>
        /// <response code="401">Missing or invalid authentication token.</response>
        /// <response code="403">Authenticated user lacks the <c>Admin</c> role.</response>
        /// <response code="500">Unexpected server or service failure.</response>
        [HttpGet("roles")]
        [Authorize(Roles = "Admin")]
        [ProducesResponseType(typeof(IEnumerable<RoleDto>), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ApiErrorResponse), StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(typeof(ApiErrorResponse), StatusCodes.Status403Forbidden)]
        [ProducesResponseType(typeof(ApiErrorResponse), StatusCodes.Status500InternalServerError)]
        public async Task<IActionResult> GetRolesAsync(CancellationToken cancellationToken = default)
        {
            var result = await _service.GetRolesAsync(cancellationToken);
            return this.ToActionResult(result, _localizer);
        }

        /// <summary>
        /// Retrieves available appointment statuses.
        /// </summary>
        /// <param name="cancellationToken">Token used to cancel the asynchronous request.</param>
        /// <returns>The list of appointment statuses on success, or an error response on failure.</returns>
        /// <remarks>Allows anonymous access (<c>[AllowAnonymous]</c>).</remarks>
        /// <response code="200">Appointment statuses retrieved successfully.</response>
        /// <response code="500">Unexpected server or service failure.</response>
        [HttpGet("appointment-statuses")]
        [AllowAnonymous]
        [ProducesResponseType(typeof(IEnumerable<AppointmentStatusDto>), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ApiErrorResponse), StatusCodes.Status500InternalServerError)]
        public async Task<IActionResult> GetAppointmentStatusesAsync(CancellationToken cancellationToken = default)
        {
            var result = await _service.GetAppointmentStatusesAsync(cancellationToken);
            return this.ToActionResult(result, _localizer);
        }
    }
}