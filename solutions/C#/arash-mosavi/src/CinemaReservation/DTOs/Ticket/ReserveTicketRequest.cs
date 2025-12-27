using System.ComponentModel.DataAnnotations;

namespace CinemaReservation.DTOs.Ticket;

public record ReserveTicketRequest
{
    [Required]
    public int ScreeningId { get; init; }

    [Required]
    [MaxLength(10)]
    public required string SeatNumber { get; init; }
}
