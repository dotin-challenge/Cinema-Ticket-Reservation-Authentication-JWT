using System.Net;
using System.Net.Http.Json;
using FluentAssertions;
using CinemaReservationSystem.Application.DTOs.Auth;
using CinemaReservationSystem.IntegrationTests.Helpers;

namespace CinemaReservationSystem.IntegrationTests.Controllers;

public class AuthControllerTests : IClassFixture<WebApplicationFactoryHelper>
{
    private readonly WebApplicationFactoryHelper _factory;
    private readonly HttpClient _client;

    public AuthControllerTests(WebApplicationFactoryHelper factory)
    {
        _factory = factory;
        _client = _factory.CreateClient();
    }

    [Fact]
    public async Task Register_ShouldReturnOk_WithValidRequest()
    {
        // Arrange
        var request = new RegisterRequest
        {
            Username = $"testuser_{Guid.NewGuid()}",
            Email = $"test{Guid.NewGuid()}@example.com",
            Password = "Password123!",
            FullName = "Test User"
        };

        // Act
        var response = await _client.PostAsJsonAsync("/api/auth/register", request);

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.OK);
        var result = await response.Content.ReadFromJsonAsync<AuthResponse>();
        result.Should().NotBeNull();
        result!.AccessToken.Should().NotBeNullOrEmpty();
        result.TokenType.Should().Be("Bearer");
        result.ExpiresInSeconds.Should().BeGreaterThan(0);
    }

    [Fact]
    public async Task Register_ShouldReturnBadRequest_WithDuplicateUsername()
    {
        // Arrange
        var username = $"testuser_{Guid.NewGuid()}";
        var request1 = new RegisterRequest
        {
            Username = username,
            Email = $"test1{Guid.NewGuid()}@example.com",
            Password = "Password123!",
            FullName = "Test User 1"
        };
        var request2 = new RegisterRequest
        {
            Username = username,
            Email = $"test2{Guid.NewGuid()}@example.com",
            Password = "Password123!",
            FullName = "Test User 2"
        };

        // Act
        await _client.PostAsJsonAsync("/api/auth/register", request1);
        var response = await _client.PostAsJsonAsync("/api/auth/register", request2);

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.BadRequest);
    }

    [Fact]
    public async Task Login_ShouldReturnOk_WithValidCredentials()
    {
        // Arrange - use seeded user alice
        var loginRequest = new LoginRequest
        {
            Username = "alice",
            Password = "P@ssw0rd!"
        };

        // Act
        var response = await _client.PostAsJsonAsync("/api/auth/login", loginRequest);

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.OK);
        var result = await response.Content.ReadFromJsonAsync<AuthResponse>();
        result.Should().NotBeNull();
        result!.AccessToken.Should().NotBeNullOrEmpty();
        result.TokenType.Should().Be("Bearer");
        result.ExpiresInSeconds.Should().BeGreaterThan(0);
    }

    [Fact]
    public async Task Login_ShouldReturnOk_WithAdminCredentials()
    {
        // Arrange - use seeded admin user
        var loginRequest = new LoginRequest
        {
            Username = "admin",
            Password = "Admin@123!"
        };

        // Act
        var response = await _client.PostAsJsonAsync("/api/auth/login", loginRequest);

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.OK);
        var result = await response.Content.ReadFromJsonAsync<AuthResponse>();
        result.Should().NotBeNull();
        result!.AccessToken.Should().NotBeNullOrEmpty();
    }

    [Fact]
    public async Task Login_ShouldReturnUnauthorized_WithInvalidCredentials()
    {
        // Arrange
        var loginRequest = new LoginRequest
        {
            Username = "nonexistent",
            Password = "WrongPassword!"
        };

        // Act
        var response = await _client.PostAsJsonAsync("/api/auth/login", loginRequest);

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.Unauthorized);
    }

    [Fact]
    public async Task Login_ShouldReturnUnauthorized_WithWrongPassword()
    {
        // Arrange
        var loginRequest = new LoginRequest
        {
            Username = "alice",
            Password = "WrongPassword!"
        };

        // Act
        var response = await _client.PostAsJsonAsync("/api/auth/login", loginRequest);

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.Unauthorized);
    }
}

