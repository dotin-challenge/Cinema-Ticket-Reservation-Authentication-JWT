using System.ComponentModel.DataAnnotations;

namespace CinemaReservation.DTOs.Screening;

public record CreateScreeningRequest
{
    [Required]
    [MaxLength(200)]
    public required string MovieTitle { get; init; }

    [Required]
    public DateTime StartsAt { get; init; }

    [Required]
    [MaxLength(50)]
    public required string Hall { get; init; }
}
