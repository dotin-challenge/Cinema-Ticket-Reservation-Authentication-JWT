using CinemaReservationSystem.Domain.Common;
using CinemaReservationSystem.Domain.Entities;

namespace CinemaReservationSystem.Domain.Repositories;

public interface IRefreshTokenRepository : IRepository<RefreshToken>
{
    Task<RefreshToken?> GetByTokenAsync(string token);
    Task<IEnumerable<RefreshToken>> GetByUserIdAsync(int userId);
    Task<IEnumerable<RefreshToken>> GetExpiredTokensAsync();
    Task RevokeTokenAsync(string token);
    Task RevokeAllUserTokensAsync(int userId);
}

