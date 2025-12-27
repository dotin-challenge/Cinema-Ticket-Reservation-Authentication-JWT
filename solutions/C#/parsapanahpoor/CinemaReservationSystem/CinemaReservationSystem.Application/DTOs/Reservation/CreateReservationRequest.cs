using System.ComponentModel.DataAnnotations;

namespace CinemaReservationSystem.Application.DTOs.Reservation;

public class CreateReservationRequest
{
    [Required(ErrorMessage = "Show ID is required")]
    public int ShowId { get; set; }

    [Required(ErrorMessage = "Seat ID is required")]
    public int SeatId { get; set; }
}

