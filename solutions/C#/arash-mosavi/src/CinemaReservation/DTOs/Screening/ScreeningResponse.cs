namespace CinemaReservation.DTOs.Screening;

public record ScreeningResponse
{
    public int Id { get; init; }
    public required string MovieTitle { get; init; }
    public DateTime StartsAt { get; init; }
    public required string Hall { get; init; }
}
