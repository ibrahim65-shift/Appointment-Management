using AppointmentManagement.API.Extensions;
using AppointmentManagement.Business.Common.Localization.UsersRegistration;
using AppointmentManagement.Business.DTOs.Registration;
using AppointmentManagement.Business.Interfaces.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Localization;

namespace AppointmentManagement.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class UsersRegistrationController : ControllerBase
    {
        private readonly IUserRegistrationService _service;
        private readonly IStringLocalizer<UsersRegistrationMessages> _localizer;

        public UsersRegistrationController(IUserRegistrationService service,
            IStringLocalizer<UsersRegistrationMessages> localizer)
        {
            _service = service;
            _localizer = localizer;
        }

        [HttpPost]
        [AllowAnonymous]
        public async Task<IActionResult> RegisterNewUserAsync([FromBody]RegisterUserDto dto, CancellationToken cancellationToken = default)
        {
            var result = await _service.RegisterNewUserAsync(dto, cancellationToken);
            return this.ToActionResult(result, _localizer);
        }
    }
}
