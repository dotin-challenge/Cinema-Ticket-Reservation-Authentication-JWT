using CinemaReservationSystem.Domain.Entities;

namespace CinemaReservationSystem.Application.Interfaces;

public interface IRefreshTokenService
{
    Task<RefreshToken> GenerateRefreshTokenAsync(int userId);
    Task<RefreshToken?> GetRefreshTokenAsync(string token);
    Task RevokeRefreshTokenAsync(string token);
    Task RevokeAllRefreshTokensAsync(int userId);
    Task<bool> IsRefreshTokenValidAsync(string token);
    Task CleanupExpiredTokensAsync();
}

