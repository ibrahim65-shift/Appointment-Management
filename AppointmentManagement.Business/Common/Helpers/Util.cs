using AppointmentManagement.Business.Common.CurrentUser;
using System.Net.Mail;
using System.Security.Cryptography;
using System.Text;
using System.Text.RegularExpressions;

namespace AppointmentManagement.Business.Common.Helpers
{
    public static class Util
    {
        private static readonly Regex TimeoutRegex = new Regex(@"^[^@\s]+@[^@\s]+\.[^@\s]+$",
        RegexOptions.IgnoreCase, TimeSpan.FromMilliseconds(250));

        private static readonly Regex PhoneRegex = new Regex(@"^(\+|00)?(9665\d{8}|[1-9]\d{6,14}|05\d{8})$",
        RegexOptions.Compiled | RegexOptions.IgnoreCase,
        TimeSpan.FromMilliseconds(250));

        private static readonly Regex PasswordRegex = new Regex(@"^(?=.*[a-z])(?=.*[A-Z])(?=.*\d)(?=.*[^a-zA-Z0-9\s])\S{8,}$",
           RegexOptions.Compiled,

        TimeSpan.FromMilliseconds(250));
        public static bool IsValidEmail(string email)
        {
            if (string.IsNullOrWhiteSpace(email))
                return false;

            if (!TimeoutRegex.IsMatch(email))
                return false;

            try
            {
                var mailAddress = new MailAddress(email);
                return mailAddress.Address == email;
            }
            catch
            {
                return false;
            }
        }
        public static bool IsValidMobilePhone(string mobilePhone)
        {
            if (string.IsNullOrWhiteSpace(mobilePhone))
                return false;

            // إزالة المسافات والأقواس والشرطات للتحقق من الأرقام الصافية فقط
            string sanitized = Regex.Replace(mobilePhone, @"[\s\-\(\)]", "");

            return PhoneRegex.IsMatch(sanitized);
        }
        public static bool IsValidPassword(string password)
        {

            if (string.IsNullOrWhiteSpace(password))
                return false;

            return PasswordRegex.IsMatch(password);
        }
        public static bool TryGetUserId(this ICurrentUserService currentUser, out int userId)
        {
            userId = 0;

            if (currentUser?.UserId is null || !currentUser.UserId.HasValue)
                return false;

            userId = currentUser.UserId.Value;
            return true;
        }
        public static string FormatFullName(string first, string second, string? third, string last) =>
            $"{first} {second} {(string.IsNullOrEmpty(third) ? "" : third + " ")}{last}";
        public static (string Hash, string RawCode) GenerateOtpHashBytes()
        {
            string otp = RandomNumberGenerator.GetInt32(100000, 999999).ToString();
            string hash = Convert.ToHexString(SHA256.HashData(Encoding.UTF8.GetBytes(otp)));
            return (hash, otp);
        }

        public static bool VerifyOtpHash(string inputCode, string storedHash)
        {
            try
            {
                string inputHash = Convert.ToHexString(SHA256.HashData(Encoding.UTF8.GetBytes(inputCode)));

                byte[] hash1 = Convert.FromHexString(inputHash);
                byte[] hash2 = Convert.FromHexString(storedHash);

                return CryptographicOperations.FixedTimeEquals(hash1, hash2);
            }
            catch
            {
                return false;
            }
        }
    }
}
