using AppointmentManagement.API.Extensions;
using AppointmentManagement.Business.Common.Localization.UserProfiles;
using AppointmentManagement.Business.DTOs.UserProfiles;
using AppointmentManagement.Business.Interfaces.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Localization;

namespace AppointmentManagement.API.Controllers
{
    [Route("api/users/{userId:int}/profile")]
    [ApiController]
    [Authorize]
    public class UserProfilesController : ControllerBase
    {
        private readonly IUserProfileService _profileService;
        private readonly ILogger<UserProfilesController> _logger;
        private readonly IStringLocalizer<UserProfileMessages> _localizer;

        public UserProfilesController(
            IUserProfileService profileService,
            ILogger<UserProfilesController> logger,
            IStringLocalizer<UserProfileMessages> localizer)
        {
            _profileService = profileService;
            _logger = logger;
            _localizer = localizer;
        }

        [HttpGet]
        public async Task<IActionResult> GetProfile([FromRoute] int userId, CancellationToken cancellationToken = default)
        {
            var result = await _profileService.GetProfileByUserIdAsync(userId, cancellationToken);
            return this.ToActionResult(result, _localizer);
        }

        [HttpPut]
        public async Task<IActionResult> UpsertProfile([FromRoute] int userId, [FromBody] UpdateUserProfileDto dto, CancellationToken cancellationToken = default)
        {
            var result = await _profileService.UpsertProfileAsync(userId, dto, cancellationToken);
            return this.ToActionResult(result, _localizer);
        }
    }
}