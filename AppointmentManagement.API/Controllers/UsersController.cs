using AppointmentManagement.API.Extensions;
using AppointmentManagement.Business.Common.Localization.Users;
using AppointmentManagement.Business.DTOs.Users;
using AppointmentManagement.Business.Interfaces.Services;
using AppointmentManagement.Domain.Enums;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Localization;
using System.ComponentModel.DataAnnotations;

namespace AppointmentManagement.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class UsersController : ControllerBase
    {
        private readonly IUserService _service;
        private readonly ILogger<UsersController> _logger;
        private readonly IStringLocalizer<UserMessages> _localizer;

        public UsersController(IUserService service, ILogger<UsersController> logger, IStringLocalizer<UserMessages> localizer)
        {
            _service = service;
            _logger = logger;
            _localizer = localizer;
        }

        //========================
        // Read Operations
        //========================

        [HttpGet("{id:int}")]
        public async Task<IActionResult> GetUserByIdAsync(int id, CancellationToken cancellationToken = default)
        {
            var result = await _service.GetUserByIdAsync(id, cancellationToken);
            return this.ToActionResult(result, _localizer);
        }

        [HttpGet("username/{userName}")]
        public async Task<IActionResult> GetUserByUserNameAsync(string userName, CancellationToken cancellationToken = default)
        {
            var result = await _service.GetUserByUserNameAsync(userName, cancellationToken);
            return this.ToActionResult(result, _localizer);
        }

        [HttpGet("details-Id/{id:int}")]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> GetUserDetailsByIdAsync(int id, CancellationToken cancellationToken = default)
        {
            var result = await _service.GetUserDetailsByIdAsync(id, cancellationToken);
            return this.ToActionResult(result, _localizer);
        }

        [HttpGet("details-username/{userName}")]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> GetUserDetailsByUserNameAsync(string userName, CancellationToken cancellationToken = default)
        {
            var result = await _service.GetUserDetailsByUserNameAsync(userName, cancellationToken);
            return this.ToActionResult(result, _localizer);
        }

        [HttpGet("paged")]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> GetPageAsync([FromQuery, Range(1, int.MaxValue)] int pageNumber = 1,
            [FromQuery, Range(1, 100)] int pageSize = 20, CancellationToken cancellationToken = default)
        {
            var result = await _service.GetPageAsync(pageNumber, pageSize, cancellationToken);
            return this.ToActionResult(result, _localizer);
        }

        //========================
        // Write Operations
        //========================

        [HttpPost("")]
        [Authorize(Roles = "Admin,Employee")]
        public async Task<IActionResult> CreateUserAsync([FromBody] CreateUserDto dto, CancellationToken cancellationToken = default)
        {
            _logger.LogInformation("API Request: Attempting to create user with username: {UserName} for PersonId: {PersonId}", dto?.UserName, dto?.PersonId);

            var result = await _service.CreateUserAsync(dto, cancellationToken);

            if (!result.Success)
                _logger.LogWarning("API Warning: Failed to create user. Error: {Errors}", result.Errors);

            return this.ToActionResult(result, _localizer);
        }

        [HttpPut("{targetUserId:int}/role/{newRoleId:int}")]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> UpdateUserRoleAsync([FromRoute] int targetUserId, [FromRoute] int newRoleId, CancellationToken cancellationToken = default)
        {
            _logger.LogInformation("API Request: Attempting to update role for UserId: {TargetUserId} to RoleId: {NewRoleId}", targetUserId, newRoleId);

            var result = await _service.UpdateUserRoleAsync(targetUserId, newRoleId, cancellationToken);

            if (!result.Success)
                _logger.LogWarning("API Warning: Failed to update role for UserId: {TargetUserId}. Error: {Errors}", targetUserId, result.Errors);

            return this.ToActionResult(result, _localizer);
        }

        [HttpPatch("{targetUserId:int}/toggle-status")]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> ToggleUserActiveStatusAsync([FromRoute] int targetUserId, CancellationToken cancellationToken = default)
        {
            _logger.LogInformation("API Request: Attempting to toggle active status for UserId: {TargetUserId}", targetUserId);

            var result = await _service.ToggleUserActiveStatusAsync(targetUserId, cancellationToken);

            if (!result.Success)
                _logger.LogWarning("API Warning: Failed to toggle status for UserId: {TargetUserId}. Error: {Errors}", targetUserId, result.Errors);

            return this.ToActionResult(result, _localizer);
        }

        [HttpPost("change-password")]
        public async Task<IActionResult> ChangePasswordAsync([FromBody] ChangePasswordDto dto, CancellationToken cancellationToken = default)
        {
            _logger.LogInformation("API Request: User attempting to change password.");

            var result = await _service.ChangePasswordAsync(dto, cancellationToken);

            if (!result.Success)
                _logger.LogWarning("API Warning: Password change failed. Error: {Errors}", result.Errors);

            return this.ToActionResult(result, _localizer);
        }

        [HttpPost("forget-password")]
        [AllowAnonymous]
        public async Task<IActionResult> ForgetPasswordAsync([FromQuery] string identifier, [FromQuery] enRecoveryType recoveryType, CancellationToken cancellationToken = default)
        {
            _logger.LogInformation("API Request: Password recovery requested for identifier: {Identifier} using type: {RecoveryType}", identifier, recoveryType);

            var result = await _service.ForgetPasswordAsync(identifier, recoveryType, cancellationToken);
            return this.ToActionResult(result, _localizer);
        }

        [HttpPost("reset-password")]
        [AllowAnonymous]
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