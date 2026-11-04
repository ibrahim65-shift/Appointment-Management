using AppointmentManagement.Business.Common.CurrentUser;
using AppointmentManagement.Domain.Enums;
using System.Security.Claims;

namespace AppointmentManagement.API.Services
{
    public class CurrentUserService : ICurrentUserService
    {
        private readonly IHttpContextAccessor _httpContextAccessor;

        public CurrentUserService(IHttpContextAccessor httpContextAccessor)
        {
            _httpContextAccessor = httpContextAccessor;
        }

        private ClaimsPrincipal? User => _httpContextAccessor.HttpContext?.User;
        public int? UserId
        {
            get
            {
                var claim = User?.FindFirst(ClaimTypes.NameIdentifier) ?? User?.FindFirst("sub");
                return int.TryParse(claim?.Value, out var id) ? id : null;
            }
        }
        public string? UserName => User?.FindFirst(ClaimTypes.Name)?.Value ?? User?.Identity?.Name;
        public string? Email => User?.FindFirst(ClaimTypes.Email)?.Value;
        public bool IsAuthenticated => User?.Identity?.IsAuthenticated ?? false;
        public enRole? Role
        {
            get
            {
                var value = User?.FindFirst(ClaimTypes.Role)?.Value;
                return Enum.TryParse<enRole>(value, true, out var role) ? role : null;
            }
        }
        public bool IsInRole(enRole role)
        {
            return Role == role;
        }

        public bool HasAdminOrEmployeeRole() => IsInRole(enRole.Admin) || IsInRole(enRole.Employee);

    }
}