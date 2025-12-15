namespace CinemaReservation.DTOs.Auth;

public record LoginResponse
{
    public required string AccessToken { get; init; }
    public required string RefreshToken { get; init; }
    public string TokenType { get; init; } = "Bearer";
    public int ExpiresInSeconds { get; init; }
}
