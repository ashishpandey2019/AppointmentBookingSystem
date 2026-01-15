namespace AppointmentBookingSystem.Entities
{
    public class RefreshToken
    {
        public int Id { get; set; }
        public int? UserId { get; set; }
        public string Token { get; set; } = null!;
        public DateTime ExpiryDate { get; set; }
        public bool IsRevoked { get; set; }
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
        public DateTime? RevokedAt { get; set; }

        // Navigation property (optional to avoid filter issues)
        public User? User { get; set; }
    }
}

