namespace CinemaReservation.DTOs.Ticket;

public record ReserveTicketResponse
{
    public Guid ReservationId { get; init; }
    public string Status { get; init; } = "Reserved";
}
