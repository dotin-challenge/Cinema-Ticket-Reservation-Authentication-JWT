namespace CinemaAuthJWT.DTOs
{
    public class ReserveTicketResponse
    {
        public Guid ReservationId { get; set; }
        public string Status { get; set; } = "Reserved";
        public DateTime ReservedAt { get; set; }
    }
}