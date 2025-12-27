namespace CinemaReservation.Application.Auth;



public record LoginRequest(string Username, string Password);
public record RegisterRequest(string Username, string Password, string? Role);
public record LoginResponse(string AccessToken, string TokenType, int ExpiresInSeconds);
