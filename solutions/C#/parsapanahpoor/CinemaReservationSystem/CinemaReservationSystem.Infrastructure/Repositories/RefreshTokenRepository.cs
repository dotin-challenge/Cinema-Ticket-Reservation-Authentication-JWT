using Microsoft.EntityFrameworkCore;
using CinemaReservationSystem.Domain.Entities;
using CinemaReservationSystem.Domain.Repositories;
using CinemaReservationSystem.Infrastructure.Data;

namespace CinemaReservationSystem.Infrastructure.Repositories;

public class RefreshTokenRepository : Repository<RefreshToken>, IRefreshTokenRepository
{
    public RefreshTokenRepository(ApplicationDbContext context) : base(context)
    {
    }

    public async Task<RefreshToken?> GetByTokenAsync(string token)
    {
        return await _dbSet
            .Include(rt => rt.User)
            .FirstOrDefaultAsync(rt => rt.Token == token && !rt.IsRevoked);
    }

    public async Task<IEnumerable<RefreshToken>> GetByUserIdAsync(int userId)
    {
        return await _dbSet
            .Where(rt => rt.UserId == userId && !rt.IsRevoked)
            .ToListAsync();
    }

    public async Task<IEnumerable<RefreshToken>> GetExpiredTokensAsync()
    {
        return await _dbSet
            .Where(rt => rt.ExpiresAt < DateTime.UtcNow && !rt.IsRevoked)
            .ToListAsync();
    }

    public async Task RevokeTokenAsync(string token)
    {
        var refreshToken = await GetByTokenAsync(token);
        if (refreshToken != null)
        {
            refreshToken.IsRevoked = true;
            refreshToken.RevokedAt = DateTime.UtcNow;
            refreshToken.UpdatedAt = DateTime.UtcNow;
            await UpdateAsync(refreshToken);
        }
    }

    public async Task RevokeAllUserTokensAsync(int userId)
    {
        var tokens = await GetByUserIdAsync(userId);
        foreach (var token in tokens)
        {
            token.IsRevoked = true;
            token.RevokedAt = DateTime.UtcNow;
            token.UpdatedAt = DateTime.UtcNow;
            await UpdateAsync(token);
        }
    }
}

