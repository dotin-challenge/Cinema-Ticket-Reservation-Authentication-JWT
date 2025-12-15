using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Security.Cryptography;
using System.Text;
using Microsoft.Extensions.Configuration;
using Microsoft.IdentityModel.Tokens;
using CinemaReservationSystem.Application.Interfaces;
using CinemaReservationSystem.Domain.Entities;

namespace CinemaReservationSystem.Infrastructure.Services;

public class JwtService : IJwtService
{
    private readonly IConfiguration _configuration;
    private readonly string _secretKey;
    private readonly string _issuer;
    private readonly string _audience;
    private readonly int _accessTokenExpirationMinutes;
    private readonly int _refreshTokenExpirationDays;

    public JwtService(IConfiguration configuration)
    {
        _configuration = configuration;
        
        // Get secret key from configuration - MUST be configured, not hardcoded in code
        // For production: use Environment Variables, Azure Key Vault, or User Secrets
        _secretKey = _configuration["Jwt:SecretKey"] 
            ?? throw new InvalidOperationException("JWT SecretKey must be configured in appsettings.json");
        
        if (_secretKey.Length < 32)
        {
            throw new InvalidOperationException(
                "JWT SecretKey must be at least 256 bits (32 characters) for HS256 algorithm.");
        }
        
        _issuer = _configuration["Jwt:Issuer"] ?? "cinema-auth";
        _audience = _configuration["Jwt:Audience"] ?? "cinema-api";
        _accessTokenExpirationMinutes = int.Parse(_configuration["Jwt:AccessTokenExpirationMinutes"] ?? "60");
        _refreshTokenExpirationDays = int.Parse(_configuration["Jwt:RefreshTokenExpirationDays"] ?? "7");
    }

    public int GetAccessTokenExpirationMinutes() => _accessTokenExpirationMinutes;

    public string GenerateAccessToken(User user, List<string> scopes)
    {
        var now = DateTime.UtcNow;
        
        // Create scope as space-separated string (as per documentation choice)
        var scopeString = string.Join(" ", scopes);
        
        var claims = new List<Claim>
        {
            // sub - Subject (user identifier) - Required by spec
            new Claim(JwtRegisteredClaimNames.Sub, user.Id.ToString()),
            
            // role - User's role
            new Claim("role", user.Role.Name),
            
            // scope - Space-separated scopes (documented choice)
            new Claim("scope", scopeString),
            
            // iat - Issued at (Unix timestamp) - Required by spec
            new Claim(JwtRegisteredClaimNames.Iat, new DateTimeOffset(now).ToUnixTimeSeconds().ToString(), ClaimValueTypes.Integer64),
            
            // jti - JWT ID for uniqueness
            new Claim(JwtRegisteredClaimNames.Jti, Guid.NewGuid().ToString())
        };

        var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(_secretKey));
        var credentials = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);

        var token = new JwtSecurityToken(
            issuer: _issuer,
            audience: _audience,
            claims: claims,
            notBefore: now,
            expires: now.AddMinutes(_accessTokenExpirationMinutes),
            signingCredentials: credentials
        );

        return new JwtSecurityTokenHandler().WriteToken(token);
    }

    public string GenerateRefreshToken()
    {
        var randomNumber = new byte[64];
        using var rng = RandomNumberGenerator.Create();
        rng.GetBytes(randomNumber);
        return Convert.ToBase64String(randomNumber);
    }

    public ClaimsPrincipal? ValidateAccessToken(string token)
    {
        try
        {
            var tokenHandler = new JwtSecurityTokenHandler();
            var key = Encoding.UTF8.GetBytes(_secretKey);

            var validationParameters = new TokenValidationParameters
            {
                ValidateIssuerSigningKey = true,
                IssuerSigningKey = new SymmetricSecurityKey(key),
                ValidateIssuer = true,
                ValidIssuer = _issuer,
                ValidateAudience = true,
                ValidAudience = _audience,
                ValidateLifetime = true,
                ClockSkew = TimeSpan.Zero
            };

            var principal = tokenHandler.ValidateToken(token, validationParameters, out _);
            return principal;
        }
        catch
        {
            return null;
        }
    }
}

