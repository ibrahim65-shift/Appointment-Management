
namespace AppointmentManagement.Business.Interfaces.Services
{
    public interface IJwtTokenService
    {
        string GenerateAccessToken(int userId, string userName, string roleName);
    }
}
