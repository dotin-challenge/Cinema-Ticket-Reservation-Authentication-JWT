using System.ComponentModel.DataAnnotations;

namespace CinemaReservation.DTOs.Auth;

public record RegisterRequest
{
    [Required]
    [MinLength(3)]
    [MaxLength(50)]
    public required string Username { get; init; }

    [Required]
    [MinLength(8)]
    [MaxLength(100)]
    public required string Password { get; init; }
}
