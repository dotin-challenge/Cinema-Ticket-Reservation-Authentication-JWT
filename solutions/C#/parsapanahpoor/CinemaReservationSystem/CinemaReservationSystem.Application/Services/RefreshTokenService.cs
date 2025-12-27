using Microsoft.Extensions.Configuration;
using System.Security.Cryptography;
using CinemaReservationSystem.Application.Interfaces;
using CinemaReservationSystem.Domain.Entities;
using CinemaReservationSystem.Domain.Repositories;

namespace CinemaReservationSystem.Application.Services;

public class RefreshTokenService : IRefreshTokenService
{
    private readonly IRefreshTokenRepository _refreshTokenRepository;
    private readonly IUserRepository _userRepository;
    private readonly int _refreshTokenExpirationDays;

    public RefreshTokenService(
        IRefreshTokenRepository refreshTokenRepository,
        IUserRepository userRepository,
        IConfiguration configuration)
    {
        _refreshTokenRepository = refreshTokenRepository;
        _userRepository = userRepository;
        _refreshTokenExpirationDays = int.Parse(configuration["Jwt:RefreshTokenExpirationDays"] ?? "7");
    }

    public async Task<RefreshToken> GenerateRefreshTokenAsync(int userId)
    {
        // Revoke old tokens for this user (Token Rotation)
        await RevokeAllRefreshTokensAsync(userId);

        var token = GenerateRandomToken();
        var refreshToken = new RefreshToken
        {
            Token = token,
            UserId = userId,
            ExpiresAt = DateTime.UtcNow.AddDays(_refreshTokenExpirationDays),
            IsRevoked = false,
            CreatedAt = DateTime.UtcNow
        };

        return await _refreshTokenRepository.AddAsync(refreshToken);
    }

    public async Task<RefreshToken?> GetRefreshTokenAsync(string token)
    {
        return await _refreshTokenRepository.GetByTokenAsync(token);
    }

    public async Task RevokeRefreshTokenAsync(string token)
    {
        await _refreshTokenRepository.RevokeTokenAsync(token);
    }

    public async Task RevokeAllRefreshTokensAsync(int userId)
    {
        await _refreshTokenRepository.RevokeAllUserTokensAsync(userId);
    }

    public async Task<bool> IsRefreshTokenValidAsync(string token)
    {
        var refreshToken = await GetRefreshTokenAsync(token);
        
        if (refreshToken == null)
            return false;

        if (refreshToken.IsRevoked)
            return false;

        if (refreshToken.ExpiresAt < DateTime.UtcNow)
            return false;

        return true;
    }

    public async Task CleanupExpiredTokensAsync()
    {
        var expiredTokens = await _refreshTokenRepository.GetExpiredTokensAsync();
        foreach (var token in expiredTokens)
        {
            await _refreshTokenRepository.DeleteAsync(token);
        }
    }

    private string GenerateRandomToken()
    {
        var randomNumber = new byte[64];
        using var rng = RandomNumberGenerator.Create();
        rng.GetBytes(randomNumber);
        return Convert.ToBase64String(randomNumber);
    }
}

