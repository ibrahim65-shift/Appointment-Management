using AppointmentManagement.Business.Interfaces.Auth;
using Microsoft.AspNetCore.Identity;

namespace AppointmentManagement.Business.Services.Auth
{
    public class PasswordHasherService : IPasswordHasher
    {
        private readonly PasswordHasher<object> _hasher = new();
        public string HashPassword(string password)
        {
            ArgumentException.ThrowIfNullOrWhiteSpace(password);

            return _hasher.HashPassword(new object(), password);
        }

        public PasswordVerificationStatus VerifyHashedPassword(string password, string passwordHash)
        {
            if (string.IsNullOrWhiteSpace(password) || string.IsNullOrWhiteSpace(passwordHash))
            {
                return PasswordVerificationStatus.Failed;
            }

            var result = _hasher.VerifyHashedPassword(new object(), passwordHash, password);

            return result switch
            {
                PasswordVerificationResult.Success => PasswordVerificationStatus.Success,
                PasswordVerificationResult.SuccessRehashNeeded => PasswordVerificationStatus.SuccessRehashNeeded,
                _ => PasswordVerificationStatus.Failed
            };
        }
    }
}
