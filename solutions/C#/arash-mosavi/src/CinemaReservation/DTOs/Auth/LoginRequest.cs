using System.ComponentModel.DataAnnotations;

namespace CinemaReservation.DTOs.Auth;

public record LoginRequest
{
    [Required]
    public required string Username { get; init; }

    [Required]
    public required string Password { get; init; }
}
