
using AppointmentManagement.Domain.Enums;

namespace AppointmentManagement.Domain.Entities
{
    public class AccountChangeRequest
    {
        public int AccountChangeRequestId { get; set; }
        public int UserId { get; set; }
        public enAccountChangeType ChangeType { get; set; }
        public string NewValue { get; set; } = null!;
        public string VerificationCodeHash { get; set; } = null!;
        public DateTime ExpiresAt { get; set; }
        public byte AttemptCount { get; set; }
        public DateTime? VerifiedAt { get; set; }
        public DateTime CreatedDate { get; set; }


        // Navigation Property

        public User User { get; set; } = null!;
    }
}
