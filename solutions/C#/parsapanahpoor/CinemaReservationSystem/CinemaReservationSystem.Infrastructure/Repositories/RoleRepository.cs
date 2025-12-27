using Microsoft.EntityFrameworkCore;
using CinemaReservationSystem.Domain.Entities;
using CinemaReservationSystem.Domain.Repositories;
using CinemaReservationSystem.Infrastructure.Data;

namespace CinemaReservationSystem.Infrastructure.Repositories;

public class RoleRepository : Repository<Role>, IRoleRepository
{
    public RoleRepository(ApplicationDbContext context) : base(context)
    {
    }

    public async Task<Role?> GetRoleByNameAsync(string roleName)
    {
        return await _dbSet
            .Include(r => r.RoleScopes)
            .ThenInclude(rs => rs.Scope)
            .FirstOrDefaultAsync(r => r.Name == roleName);
    }

    public async Task<Role?> GetRoleWithScopesAsync(int roleId)
    {
        return await _dbSet
            .Include(r => r.RoleScopes)
            .ThenInclude(rs => rs.Scope)
            .FirstOrDefaultAsync(r => r.Id == roleId);
    }
}

