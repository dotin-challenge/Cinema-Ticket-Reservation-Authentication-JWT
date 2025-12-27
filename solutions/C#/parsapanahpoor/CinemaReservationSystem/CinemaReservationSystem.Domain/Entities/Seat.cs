using CinemaReservationSystem.Domain.Common;

namespace CinemaReservationSystem.Domain.Entities;

public class Seat : BaseEntity
{
    public int HallId { get; set; }
    public Hall Hall { get; set; } = null!;
    public string SeatNumber { get; set; } = string.Empty; // e.g., "A1", "B5"
    public int RowNumber { get; set; }
    public ICollection<Reservation> Reservations { get; set; } = new List<Reservation>();
}

