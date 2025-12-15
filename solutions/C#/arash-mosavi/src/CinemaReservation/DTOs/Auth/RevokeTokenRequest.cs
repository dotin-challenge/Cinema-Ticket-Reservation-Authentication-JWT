using System.ComponentModel.DataAnnotations;

namespace CinemaReservation.DTOs.Auth;

public record RevokeTokenRequest
{
    [Required]
    public required string RefreshToken { get; init; }
}
