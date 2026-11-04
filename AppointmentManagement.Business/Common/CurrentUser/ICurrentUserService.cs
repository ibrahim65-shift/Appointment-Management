
using AppointmentManagement.Domain.Enums;

namespace AppointmentManagement.Business.Common.CurrentUser
{
    public interface ICurrentUserService
    {
        int? UserId { get; }
        string? UserName { get; }
        string? Email { get; }
        bool IsAuthenticated { get; }
        enRole? Role { get; }
        bool IsInRole(enRole role);
        bool HasAdminOrEmployeeRole();
    }
}
