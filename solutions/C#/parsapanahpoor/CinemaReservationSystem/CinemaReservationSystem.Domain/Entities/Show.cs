using CinemaReservationSystem.Domain.Common;

namespace CinemaReservationSystem.Domain.Entities;

public class Show : BaseEntity
{
    public int MovieId { get; set; }
    public Movie Movie { get; set; } = null!;
    public int HallId { get; set; }
    public Hall Hall { get; set; } = null!;
    public DateTime ShowTime { get; set; }
    public decimal Price { get; set; }
    public int CreatedBy { get; set; } // User ID who created the show
    public ICollection<Reservation> Reservations { get; set; } = new List<Reservation>();
}

