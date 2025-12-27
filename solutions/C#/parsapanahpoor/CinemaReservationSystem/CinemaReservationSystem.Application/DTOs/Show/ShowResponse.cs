namespace CinemaReservationSystem.Application.DTOs.Show;

public class ShowResponse
{
    public int Id { get; set; }
    public int MovieId { get; set; }
    public string MovieTitle { get; set; } = string.Empty;
    public int HallId { get; set; }
    public string HallName { get; set; } = string.Empty;
    public DateTime ShowTime { get; set; }
    public decimal Price { get; set; }
    public DateTime CreatedAt { get; set; }
}

