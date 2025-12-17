namespace CinemaAuthJWT.Models
{
    public class Screening
    {
        public Guid Id { get; set; }
        public string MovieTitle { get; set; } = string.Empty;
        public DateTime StartsAt { get; set; }
        public string Hall { get; set; } = string.Empty;
        public int TotalSeats { get; set; }
        public int AvailableSeats { get; set; }
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
        public Guid CreatedBy { get; set; }
        public List<Reservation> Reservations { get; set; } = new();
    }
}