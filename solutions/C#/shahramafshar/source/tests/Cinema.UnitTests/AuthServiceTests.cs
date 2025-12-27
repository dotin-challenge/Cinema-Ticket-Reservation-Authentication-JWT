using CinemaReservation.Application.Auth;
using CinemaReservation.Application.Services;
using CinemaReservation.Domain.Entities;
using CinemaReservation.Domain.Repositories;
using Moq;
using System;
using System.Collections.Generic;
using System.Text;

namespace Cinema.UnitTests;


public class AuthServiceTests
{
    [Fact]
    public void Login_WithValidCredentials_ReturnsToken()
    {
        var user = new User("alice", BCrypt.Net.BCrypt.HashPassword("P@ssw0rd!"), "User", new[] { "tickets.reserve" });
        var userRepo = new Mock<IUserRepository>();
        userRepo.Setup(r => r.GetByUsername("alice")).Returns(user);

        var jwt = new Mock<IJwtTokenService>();
        jwt.Setup(j => j.CreateToken(user)).Returns(("token123", 1800));

        var service = new AuthService(userRepo.Object, jwt.Object);

        var resp = service.Login(new LoginRequest("alice", "P@ssw0rd!"));

        Assert.Equal("token123", resp.AccessToken);
        Assert.Equal("Bearer", resp.TokenType);
        Assert.Equal(1800, resp.ExpiresInSeconds);
    }

    [Fact]
    public void Login_WithInvalidCredentials_ThrowsUnauthorized()
    {
        var userRepo = new Mock<IUserRepository>();
        userRepo.Setup(r => r.GetByUsername("alice")).Returns((User?)null);
        var jwt = new Mock<IJwtTokenService>();
        var service = new AuthService(userRepo.Object, jwt.Object);

        Assert.Throws<UnauthorizedAccessException>(() => service.Login(new LoginRequest("alice", "wrong")));
    }
}
