namespace CinemaReservation.Domain.Entities;

public class Screening
{
    public int Id { get; set; }
    public required string MovieTitle { get; set; }
    public DateTime StartsAt { get; set; }
    public required string Hall { get; set; }
    public DateTime CreatedAt { get; set; }
    public Guid CreatedByUserId { get; set; }
}
