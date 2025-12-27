using Microsoft.EntityFrameworkCore;
using CinemaReservationSystem.Domain.Entities;
using CinemaReservationSystem.Domain.Repositories;
using CinemaReservationSystem.Infrastructure.Data;

namespace CinemaReservationSystem.Infrastructure.Repositories;

public class UserRepository : Repository<User>, IUserRepository
{
    public UserRepository(ApplicationDbContext context) : base(context)
    {
    }

    public async Task<User?> GetByUsernameAsync(string username)
    {
        return await _dbSet
            .Include(u => u.Role)
            .ThenInclude(r => r.RoleScopes)
            .ThenInclude(rs => rs.Scope)
            .FirstOrDefaultAsync(u => u.Username == username);
    }

    public async Task<User?> GetByEmailAsync(string email)
    {
        return await _dbSet
            .Include(u => u.Role)
            .ThenInclude(r => r.RoleScopes)
            .ThenInclude(rs => rs.Scope)
            .FirstOrDefaultAsync(u => u.Email == email);
    }

    public async Task<User?> GetUserWithRoleAsync(int userId)
    {
        return await _dbSet
            .Include(u => u.Role)
            .ThenInclude(r => r.RoleScopes)
            .ThenInclude(rs => rs.Scope)
            .FirstOrDefaultAsync(u => u.Id == userId);
    }
}

