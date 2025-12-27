using CinemaAuthJWT.Data;
using CinemaAuthJWT.DTOs;
using CinemaAuthJWT.Models;
using Microsoft.EntityFrameworkCore;

namespace CinemaAuthJWT.Services
{
    public class AuthService : IAuthService
    {
        private readonly ApplicationDbContext _context;
        private readonly IPasswordHasher _passwordHasher;
        private readonly ITokenService _tokenService;

        public AuthService(ApplicationDbContext context, IPasswordHasher passwordHasher, ITokenService tokenService)
        {
            _context = context;
            _passwordHasher = passwordHasher;
            _tokenService = tokenService;
        }

        public async Task<LoginResponse> LoginAsync(LoginRequest request)
        {
            var user = await _context.Users.FirstOrDefaultAsync(u => u.Username == request.Username && u.IsActive);

            if (user == null || !_passwordHasher.VerifyPassword(request.Password, user.PasswordHash))
            {
                throw new UnauthorizedAccessException("Invalid username or password");
            }

            string[] scopes = user.Role == "Admin" ? ["screenings:write"] : ["tickets:reserve"];
            var token = _tokenService.GenerateToken(user, scopes);

            return new LoginResponse
            {
                AccessToken = token,
                ExpiresInSeconds = _tokenService.GetTokenLifetimeInSeconds(),
                ExpiresAt = DateTime.UtcNow.AddSeconds(_tokenService.GetTokenLifetimeInSeconds())
            };
        }

        public async Task<RegisterRequest> RegisterAsync(RegisterRequest request)
        {
            if (await _context.Users.AnyAsync(u => u.Username == request.Username))
            {
                throw new InvalidOperationException("Username already exists");
            }

            if (await _context.Users.AnyAsync(u => u.Email == request.Email))
            {
                throw new InvalidOperationException("Email already exists");
            }

            string role = request.Role?.ToLower() == "admin" ? "Admin" : "User";

            // For security, only allow Admin registration in development
            if (role == "Admin" && !IsDevelopmentEnvironment())
            {
                throw new UnauthorizedAccessException("Admin registration is not allowed");
            }

            var passwordHash = _passwordHasher.HashPassword(request.Password);

            var user = new User
            {
                Id = Guid.NewGuid(),
                Username = request.Username,
                Email = request.Email,
                PasswordHash = passwordHash,
                Role = role,
                CreatedAt = DateTime.UtcNow,
                IsActive = true
            };

            _context.Users.Add(user);
            await _context.SaveChangesAsync();

            return request;
        }

        public async Task<User?> GetUserByIdAsync(Guid userId)
        {
            return await _context.Users.FindAsync(userId);
        }

        private bool IsDevelopmentEnvironment()
        {
            return Environment.GetEnvironmentVariable("ASPNETCORE_ENVIRONMENT") == "Development";
        }
    }
}