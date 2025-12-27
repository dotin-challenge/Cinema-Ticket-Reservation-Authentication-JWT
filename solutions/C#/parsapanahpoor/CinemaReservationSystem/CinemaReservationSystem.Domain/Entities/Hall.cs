using CinemaReservationSystem.Domain.Common;

namespace CinemaReservationSystem.Domain.Entities;

public class Hall : BaseEntity
{
    public string Name { get; set; } = string.Empty;
    public int Capacity { get; set; }
    public ICollection<Seat> Seats { get; set; } = new List<Seat>();
    public ICollection<Show> Shows { get; set; } = new List<Show>();
}

