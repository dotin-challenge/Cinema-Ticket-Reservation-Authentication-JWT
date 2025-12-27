using System.Security.Claims;
using CinemaReservationSystem.Domain.Entities;

namespace CinemaReservationSystem.Application.Interfaces;

public interface IJwtService
{
    /// <summary>
    /// Generates a JWT access token for the user
    /// </summary>
    string GenerateAccessToken(User user, List<string> scopes);
    
    /// <summary>
    /// Generates a cryptographically secure refresh token
    /// </summary>
    string GenerateRefreshToken();
    
    /// <summary>
    /// Validates an access token and returns the claims principal
    /// </summary>
    ClaimsPrincipal? ValidateAccessToken(string token);
    
    /// <summary>
    /// Gets the configured access token expiration in minutes
    /// </summary>
    int GetAccessTokenExpirationMinutes();
}

