namespace CinemaTicketAuth.DTOs
{
    public class ReserveTicketRequest
    {
        public int ScreeningId { get; set; }
        public string SeatNumber { get; set; } = string.Empty;
    }

    public class ReserveTicketResponse
    {
        public Guid ReservationId { get; set; }
        public string Status { get; set; } = string.Empty;
    }
}
