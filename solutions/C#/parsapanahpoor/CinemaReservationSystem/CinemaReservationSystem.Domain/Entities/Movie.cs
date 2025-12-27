using CinemaReservationSystem.Domain.Common;

namespace CinemaReservationSystem.Domain.Entities;

public class Movie : BaseEntity
{
    public string Title { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public int Duration { get; set; } // Duration in minutes
    public string Genre { get; set; } = string.Empty;
    public DateTime ReleaseDate { get; set; }
    public ICollection<Show> Shows { get; set; } = new List<Show>();
}

