namespace CinemaReservationSystem.Application.DTOs.Auth;

/// <summary>
/// Response returned after successful authentication
/// </summary>
public class AuthResponse
{
    /// <summary>
    /// JWT access token
    /// </summary>
    public string AccessToken { get; set; } = string.Empty;
    
    /// <summary>
    /// Token type (always "Bearer")
    /// </summary>
    public string TokenType { get; set; } = "Bearer";
    
    /// <summary>
    /// Token expiration time in seconds
    /// </summary>
    public int ExpiresInSeconds { get; set; }
    
    /// <summary>
    /// Refresh token for obtaining new access tokens (optional bonus feature)
    /// </summary>
    public string? RefreshToken { get; set; }
}

