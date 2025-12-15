using CinemaReservationSystem.Domain.Common;
using CinemaReservationSystem.Domain.Entities;

namespace CinemaReservationSystem.Domain.Repositories;

public interface IUserRepository : IRepository<User>
{
    Task<User?> GetByUsernameAsync(string username);
    Task<User?> GetByEmailAsync(string email);
    Task<User?> GetUserWithRoleAsync(int userId);
}

