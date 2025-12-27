namespace CinemaTicketAuth.Models
{
    public class Reservation
    {
        public Guid Id { get; set; }
        public int ScreeningId { get; set; }
        public string SeatNumber { get; set; } = string.Empty;
        public Guid UserId { get; set; }
        public string Status { get; set; } = "Reserved";
    }
}
