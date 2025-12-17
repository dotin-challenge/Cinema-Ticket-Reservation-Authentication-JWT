namespace CinemaAuthJWT.Models
{
    public class Reservation
    {
        public Guid Id { get; set; }
        public Guid UserId { get; set; }
        public Guid ScreeningId { get; set; }
        public string SeatNumber { get; set; } = string.Empty;
        public DateTime ReservedAt { get; set; } = DateTime.UtcNow;
        public ReservationStatus Status { get; set; } = ReservationStatus.Reserved;
        public User User { get; set; } = null!;
        public Screening Screening { get; set; } = null!;
    }

    public enum ReservationStatus
    {
        Reserved,
        Confirmed,
        Cancelled
    }
}