using CinemaReservationSystem.Domain.Enums;

namespace CinemaReservationSystem.Application.DTOs.Reservation;

public class ReservationResponse
{
    public int Id { get; set; }
    public int ShowId { get; set; }
    public string MovieTitle { get; set; } = string.Empty;
    public string HallName { get; set; } = string.Empty;
    public string SeatNumber { get; set; } = string.Empty;
    public DateTime ShowTime { get; set; }
    public decimal TotalPrice { get; set; }
    public string Status { get; set; } = string.Empty; // Will be converted from enum
    public DateTime ReservationDate { get; set; }
}

