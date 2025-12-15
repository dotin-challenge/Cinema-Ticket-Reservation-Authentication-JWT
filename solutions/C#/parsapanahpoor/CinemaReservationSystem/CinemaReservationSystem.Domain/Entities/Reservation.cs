using CinemaReservationSystem.Domain.Common;
using CinemaReservationSystem.Domain.Enums;

namespace CinemaReservationSystem.Domain.Entities;

public class Reservation : BaseEntity
{
    public int UserId { get; set; }
    public User User { get; set; } = null!;
    public int ShowId { get; set; }
    public Show Show { get; set; } = null!;
    public int SeatId { get; set; }
    public Seat Seat { get; set; } = null!;
    public DateTime ReservationDate { get; set; } = DateTime.UtcNow;
    public decimal TotalPrice { get; set; }
    public ReservationStatus Status { get; set; } = ReservationStatus.Confirmed;
}

