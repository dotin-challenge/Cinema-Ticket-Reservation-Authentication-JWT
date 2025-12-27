namespace CinemaReservation.Domain.Entities;

public class TicketReservation
{
    public Guid ReservationId { get; init; } = Guid.NewGuid();
    public Guid ScreeningId { get; init; }
    public List<string> Seats { get; init; } = new();
    public string Username { get; init; } = default!;
    public DateTimeOffset ReservedAt { get; init; } = DateTimeOffset.UtcNow;
}
