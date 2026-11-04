

namespace AppointmentManagement.Business.Interfaces.Auth
{
    public enum PasswordVerificationStatus
    {
        Failed,
        Success,
        SuccessRehashNeeded
    }
    public interface IPasswordHasher
    {
        string HashPassword(string password);
        PasswordVerificationStatus VerifyHashedPassword(string password, string passwordHash);
    }
}
