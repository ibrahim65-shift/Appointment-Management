using AppointmentManagement.API.Extensions;
using AppointmentManagement.Business.Common.Localization.Lookups;
using AppointmentManagement.Business.Interfaces.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Localization;

namespace AppointmentManagement.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class LookupsController : ControllerBase
    {
        private readonly ILookupService _service;
        private readonly IStringLocalizer<LookupMessages> _localizer;

        public LookupsController(ILookupService service, IStringLocalizer<LookupMessages> localizer)
        {
            _service = service;
            _localizer = localizer;
        }

        [HttpGet("payment-methods")]
        [AllowAnonymous]
        public async Task<IActionResult> GetPaymentMethodsAsync(CancellationToken cancellationToken = default)
        {
            var result = await _service.GetPaymentMethodsAsync(cancellationToken);
            return this.ToActionResult(result, _localizer);
        }

        [HttpGet("payment-statuses")]
        [AllowAnonymous]
        public async Task<IActionResult> GetPaymentStatusesAsync(CancellationToken cancellationToken = default)
        {
            var result = await _service.GetPaymentStatusesAsync(cancellationToken);
            return this.ToActionResult(result, _localizer);
        }

        [HttpGet("roles")]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> GetRolesAsync(CancellationToken cancellationToken = default)
        {
            var result = await _service.GetRolesAsync(cancellationToken);
            return this.ToActionResult(result, _localizer);
        }

        [HttpGet("appointment-statuses")]
        [AllowAnonymous]
        public async Task<IActionResult> GetAppointmentStatusesAsync(CancellationToken cancellationToken = default)
        {
            var result = await _service.GetAppointmentStatusesAsync(cancellationToken);
            return this.ToActionResult(result, _localizer);
        }
    }
}