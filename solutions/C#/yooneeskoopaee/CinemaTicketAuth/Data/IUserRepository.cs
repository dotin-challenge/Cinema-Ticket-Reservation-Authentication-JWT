using CinemaTicketAuth.Models;

namespace CinemaTicketAuth.Data
{
    public interface IUserRepository
    {
        Task<User?> GetByUsernameAsync(string username);
        Task<User?> GetByIdAsync(Guid id);
        Task CreateAsync(User user);
    }
}
