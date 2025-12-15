using CinemaTicketAuth.Configuration;
using CinemaTicketAuth.Data;
using CinemaTicketAuth.DTOs;
using CinemaTicketAuth.Interfaces;
using Microsoft.Extensions.Options;

namespace CinemaTicketAuth.Services
{
    public class AuthService : IAuthService
    {
        private readonly IUserRepository _userRepository;
        private readonly IJwtService _jwtService;
        private readonly JwtSettings _jwtSettings;
        private readonly ILogger<AuthService> _logger;

        public AuthService(
            IUserRepository userRepository,
            IJwtService jwtService,
            IOptions<JwtSettings> jwtSettings,
            ILogger<AuthService> logger)
        {
            _userRepository = userRepository;
            _jwtService = jwtService;
            _jwtSettings = jwtSettings.Value;
            _logger = logger;
        }

        public async Task<LoginResponse?> LoginAsync(LoginRequest request)
        {
            try
            {
                var user = await _userRepository.GetByUsernameAsync(request.Username);
                
                if (user == null || !BCrypt.Net.BCrypt.Verify(request.Password, user.PasswordHash))
                {
                    _logger.LogWarning("Failed login attempt");
                    return null;
                }

                var token = _jwtService.GenerateAccessToken(user);

                return new LoginResponse
                {
                    AccessToken = token,
                    TokenType = "Bearer",
                    ExpiresInSeconds = _jwtSettings.AccessTokenLifetimeMinutes * 60
                };
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error during login");
                return null;
            }
        }

        public async Task<bool> RegisterAsync(RegisterRequest request)
        {
            try
            {
                var existingUser = await _userRepository.GetByUsernameAsync(request.Username);
                if (existingUser != null)
                {
                    return false;
                }

                var passwordHash = BCrypt.Net.BCrypt.HashPassword(request.Password);

                var user = new Models.User
                {
                    Id = Guid.NewGuid(),
                    Username = request.Username,
                    PasswordHash = passwordHash,
                    Role = "User",
                    Scopes = new List<string> { "tickets:reserve" }
                };

                await _userRepository.CreateAsync(user);
                return true;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error during registration");
                return false;
            }
        }
    }

}
