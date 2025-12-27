using CinemaReservation.Application.Services;
using CinemaReservation.Domain.Entities;
using CinemaReservation.Domain.Repositories;

namespace CinemaReservation.Application.Auth;

public class AuthService
{
    private readonly IUserRepository _users;
    private readonly IJwtTokenService _jwt;

    public AuthService(IUserRepository users, IJwtTokenService jwt)
    {
        _users = users;
        _jwt = jwt;
    }

    public LoginResponse Login(LoginRequest req)
    {
        var user = _users.GetByUsername(req.Username);
        if (user is null || !BCrypt.Net.BCrypt.Verify(req.Password, user.PasswordHash))
            throw new UnauthorizedAccessException("invalid_credentials");

        var (token, exp) = _jwt.CreateToken(user);
        return new LoginResponse(token, "Bearer", exp);
    }

    public Guid Register(RegisterRequest req)
    {
        if (_users.Exists(req.Username))
            throw new InvalidOperationException("username_exists");

        var role = string.IsNullOrWhiteSpace(req.Role) ? "User" : req.Role!;
        var scopes = role == "Admin"
            ? new[] { "tickets.reserve", "screenings.create" }
            : new[] { "tickets.reserve" };

        var hash = BCrypt.Net.BCrypt.HashPassword(req.Password);
        var user = new User(req.Username, hash, role, scopes);
        _users.Add(user);
        return user.Id;
    }
}
