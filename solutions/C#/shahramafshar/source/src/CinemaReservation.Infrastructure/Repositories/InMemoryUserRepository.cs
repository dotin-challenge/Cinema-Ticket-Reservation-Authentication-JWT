using CinemaReservation.Domain.Entities;
using CinemaReservation.Domain.Repositories;

namespace CinemaReservation.Infrastructure.Repositories;



public class InMemoryUserRepository : IUserRepository
{
    private readonly Dictionary<string, User> _users = new(StringComparer.OrdinalIgnoreCase);

    public InMemoryUserRepository()
    {
        var admin = new User("admin", BCrypt.Net.BCrypt.HashPassword("Admin@123"), "Admin",
            new[] { "tickets.reserve", "screenings.create" });
        var user = new User("alice", BCrypt.Net.BCrypt.HashPassword("P@ssw0rd!"), "User",
            new[] { "tickets.reserve" });
        _users[admin.Username] = admin;
        _users[user.Username] = user;
    }

    public User? GetByUsername(string username) => _users.TryGetValue(username, out var u) ? u : null;
    public void Add(User user) => _users[user.Username] = user;
    public bool Exists(string username) => _users.ContainsKey(username);
}
