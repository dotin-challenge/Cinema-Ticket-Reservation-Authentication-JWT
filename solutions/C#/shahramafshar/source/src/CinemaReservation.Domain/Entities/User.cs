namespace CinemaReservation.Domain.Entities;

public class User
{
    public Guid Id { get; init; } = Guid.NewGuid();
    public string Username { get; private set; } = default!;
    public string PasswordHash { get; private set; } = default!;
    public string Role { get; private set; } = "User"; // User or Admin
    public IReadOnlyCollection<string> Scopes => _scopes.AsReadOnly();
    private readonly List<string> _scopes = new();

    private User() { }

    public User(string username, string passwordHash, string role, IEnumerable<string> scopes)
    {
        Username = username;
        PasswordHash = passwordHash;
        Role = role;
        _scopes = scopes.Distinct(StringComparer.Ordinal).ToList();
    }
}
