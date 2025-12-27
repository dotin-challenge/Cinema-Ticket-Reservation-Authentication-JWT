using CinemaReservationSystem.Domain.Entities;
using CinemaReservationSystem.Domain.Common;

namespace CinemaReservationSystem.Domain.Repositories;

public interface IRoleRepository : IRepository<Role>
{
    Task<Role?> GetRoleByNameAsync(string roleName);
    Task<Role?> GetRoleWithScopesAsync(int roleId);
}

