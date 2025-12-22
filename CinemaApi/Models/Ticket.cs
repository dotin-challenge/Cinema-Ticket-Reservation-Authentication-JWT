namespace CinemaApi.Models
{
    public class Ticket
    {
        public Guid Id { get; set; } = Guid.NewGuid();
        public int ScreeningId { get; set; }
        public Guid UserId { get; set; }
        public string SeatNumber { get; set; } = string.Empty;
        public DateTime ReservedAt { get; set; } = DateTime.UtcNow;
        public DateTime? ExpiresAt { get; set; } // For reservation expiration
        public string Status { get; set; } = "Reserved"; // Reserved, Confirmed, Cancelled
        public string ReservationCode { get; set; } = string.Empty;

        // Navigation properties
        public Screening Screening { get; set; } = null!;
        public User User { get; set; } = null!;

        public Ticket()
        {
            // Generate reservation code
            ReservationCode = GenerateReservationCode();
            // Set expiration to 15 minutes from reservation
            ExpiresAt = ReservedAt.AddMinutes(15);
        }

        private string GenerateReservationCode()
        {
            return $"TICK-{Guid.NewGuid().ToString("N").Substring(0, 8).ToUpper()}";
        }
    }
}