namespace CinemaAuthJWT.DTOs
{
    public class ReserveTicketRequest
    {
        public Guid ScreeningId { get; set; }
        public string SeatNumber { get; set; } = string.Empty;
    }
}