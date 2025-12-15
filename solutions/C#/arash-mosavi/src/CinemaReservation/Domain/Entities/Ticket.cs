namespace CinemaReservation.Domain.Entities;

public class Ticket
{
    public Guid Id { get; set; }
    public int ScreeningId { get; set; }
    public required string SeatNumber { get; set; }
    public Guid UserId { get; set; }
    public DateTime ReservedAt { get; set; }
}
