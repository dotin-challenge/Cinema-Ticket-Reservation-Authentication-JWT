using CinemaReservationSystem.Application.DTOs.Auth;
using CinemaReservationSystem.Application.Interfaces;
using CinemaReservationSystem.Domain.Repositories;

namespace CinemaReservationSystem.Application.Services;

public class AuthService : IAuthService
{
    private readonly IUserRepository _userRepository;
    private readonly IJwtService _jwtService;
    private readonly IPasswordHasher _passwordHasher;
    private readonly IRefreshTokenService _refreshTokenService;

    public AuthService(
        IUserRepository userRepository, 
        IJwtService jwtService, 
        IPasswordHasher passwordHasher,
        IRefreshTokenService refreshTokenService)
    {
        _userRepository = userRepository;
        _jwtService = jwtService;
        _passwordHasher = passwordHasher;
        _refreshTokenService = refreshTokenService;
    }

    public async Task<AuthResponse> LoginAsync(LoginRequest request)
    {
        // Use generic error message to avoid leaking whether username exists
        const string invalidCredentialsMessage = "Invalid credentials";
        
        var user = await _userRepository.GetByUsernameAsync(request.Username);
        
        if (user == null || !_passwordHasher.VerifyPassword(request.Password, user.PasswordHash))
        {
            throw new UnauthorizedAccessException(invalidCredentialsMessage);
        }

        if (!user.IsActive)
        {
            throw new UnauthorizedAccessException(invalidCredentialsMessage);
        }

        var scopes = user.Role.RoleScopes.Select(rs => rs.Scope.Name).ToList();
        var accessToken = _jwtService.GenerateAccessToken(user, scopes);
        var refreshTokenEntity = await _refreshTokenService.GenerateRefreshTokenAsync(user.Id);

        return new AuthResponse
        {
            AccessToken = accessToken,
            TokenType = "Bearer",
            ExpiresInSeconds = _jwtService.GetAccessTokenExpirationMinutes() * 60,
            RefreshToken = refreshTokenEntity.Token
        };
    }

    public async Task<AuthResponse> RegisterAsync(RegisterRequest request)
    {
        // Check if username already exists - use generic message
        if (await _userRepository.GetByUsernameAsync(request.Username) != null)
        {
            throw new InvalidOperationException("Registration failed. Please try with different credentials.");
        }

        // Check if email already exists - use generic message
        if (await _userRepository.GetByEmailAsync(request.Email) != null)
        {
            throw new InvalidOperationException("Registration failed. Please try with different credentials.");
        }

        var user = new Domain.Entities.User
        {
            Username = request.Username,
            Email = request.Email,
            PasswordHash = _passwordHasher.HashPassword(request.Password),
            FullName = request.FullName,
            RoleId = 2, // Default to User role
            IsActive = true,
            CreatedAt = DateTime.UtcNow
        };

        await _userRepository.AddAsync(user);

        // Get user with role and scopes
        var createdUser = await _userRepository.GetUserWithRoleAsync(user.Id);
        if (createdUser == null)
        {
            throw new InvalidOperationException("Registration failed. Please try again.");
        }

        var scopes = createdUser.Role.RoleScopes.Select(rs => rs.Scope.Name).ToList();
        var accessToken = _jwtService.GenerateAccessToken(createdUser, scopes);
        var refreshTokenEntity = await _refreshTokenService.GenerateRefreshTokenAsync(createdUser.Id);

        return new AuthResponse
        {
            AccessToken = accessToken,
            TokenType = "Bearer",
            ExpiresInSeconds = _jwtService.GetAccessTokenExpirationMinutes() * 60,
            RefreshToken = refreshTokenEntity.Token
        };
    }

    public async Task<AuthResponse> RefreshTokenAsync(RefreshTokenRequest request)
    {
        var isValid = await _refreshTokenService.IsRefreshTokenValidAsync(request.RefreshToken);
        
        if (!isValid)
        {
            throw new UnauthorizedAccessException("Invalid or expired refresh token");
        }

        var refreshTokenEntity = await _refreshTokenService.GetRefreshTokenAsync(request.RefreshToken);
        if (refreshTokenEntity == null)
        {
            throw new UnauthorizedAccessException("Invalid or expired refresh token");
        }

        var user = await _userRepository.GetUserWithRoleAsync(refreshTokenEntity.UserId);
        
        if (user == null || !user.IsActive)
        {
            throw new UnauthorizedAccessException("Invalid or expired refresh token");
        }

        // Revoke old token (Token Rotation)
        await _refreshTokenService.RevokeRefreshTokenAsync(request.RefreshToken);

        // Generate new tokens
        var scopes = user.Role.RoleScopes.Select(rs => rs.Scope.Name).ToList();
        var accessToken = _jwtService.GenerateAccessToken(user, scopes);
        var newRefreshTokenEntity = await _refreshTokenService.GenerateRefreshTokenAsync(user.Id);

        return new AuthResponse
        {
            AccessToken = accessToken,
            TokenType = "Bearer",
            ExpiresInSeconds = _jwtService.GetAccessTokenExpirationMinutes() * 60,
            RefreshToken = newRefreshTokenEntity.Token
        };
    }
}

