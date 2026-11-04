namespace AppointmentManagement.Business.DTOs.RefreshTokens
{
    public class RefreshTokenDto
    {
        public int RefreshTokenId { get; init; }
        public int UserId { get; init; }
        public string TokenHash { get; init; } = string.Empty;
        public DateTime ExpiresAt { get; init; }
        public DateTime CreatedAt { get; init; }
        public DateTime? RevokedAt { get; init; }
    }
}
