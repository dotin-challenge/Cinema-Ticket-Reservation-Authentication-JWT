using System.ComponentModel.DataAnnotations;

namespace CinemaReservation.DTOs.Auth;

public record RefreshTokenRequest
{
    [Required]
    public required string RefreshToken { get; init; }
}
