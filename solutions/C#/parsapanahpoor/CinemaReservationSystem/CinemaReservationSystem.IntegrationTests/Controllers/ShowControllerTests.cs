using System.Net;
using System.Net.Http.Headers;
using System.Net.Http.Json;
using System.IdentityModel.Tokens.Jwt;
using FluentAssertions;
using CinemaReservationSystem.Application.DTOs.Auth;
using CinemaReservationSystem.Application.DTOs.Show;
using CinemaReservationSystem.API.Controllers;
using CinemaReservationSystem.IntegrationTests.Helpers;

namespace CinemaReservationSystem.IntegrationTests.Controllers;

public class ScreeningsControllerTests : IClassFixture<WebApplicationFactoryHelper>
{
    private readonly WebApplicationFactoryHelper _factory;

    public ScreeningsControllerTests(WebApplicationFactoryHelper factory)
    {
        _factory = factory;
    }

    #region Public Endpoints

    [Fact]
    public async Task GetAllScreenings_ShouldReturnOk_WithoutAuthentication()
    {
        // Arrange
        var client = _factory.CreateClient();
        
        // Act
        var response = await client.GetAsync("/api/screenings");

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.OK);
        var result = await response.Content.ReadFromJsonAsync<List<ShowResponse>>();
        result.Should().NotBeNull();
    }

    [Fact]
    public async Task GetScreeningById_ShouldReturnOk_WithoutAuthentication()
    {
        // Arrange
        var client = _factory.CreateClient();
        
        // Act
        var response = await client.GetAsync("/api/screenings/1");

        // Assert
        response.StatusCode.Should().BeOneOf(HttpStatusCode.OK, HttpStatusCode.NotFound);
    }

    #endregion

    #region Admin Protected Endpoints

    [Fact]
    public async Task CreateScreening_ShouldReturn401_WithoutToken()
    {
        // Arrange
        var client = _factory.CreateClient();
        var request = new CreateScreeningRequest
        {
            MovieTitle = "Interstellar",
            Hall = "Hall 1",
            StartsAt = DateTime.UtcNow.AddDays(7)
        };

        // Act
        var response = await client.PostAsJsonAsync("/api/screenings", request);

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.Unauthorized);
    }

    [Fact]
    public async Task CreateScreening_ShouldReturn403_WithUserToken()
    {
        // Arrange
        var client = _factory.CreateClient();
        
        // Login as regular user
        var loginRequest = new LoginRequest
        {
            Username = "alice",
            Password = "P@ssw0rd!"
        };
        var loginResponse = await client.PostAsJsonAsync("/api/auth/login", loginRequest);
        loginResponse.StatusCode.Should().Be(HttpStatusCode.OK);
        var authResult = await loginResponse.Content.ReadFromJsonAsync<AuthResponse>();
        
        client.DefaultRequestHeaders.Authorization = 
            new AuthenticationHeaderValue("Bearer", authResult!.AccessToken);

        var request = new CreateScreeningRequest
        {
            MovieTitle = "Inception",
            Hall = "Hall 2",
            StartsAt = DateTime.UtcNow.AddDays(7)
        };

        // Act
        var response = await client.PostAsJsonAsync("/api/screenings", request);

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.Forbidden);
    }

    [Fact]
    public async Task CreateScreening_ShouldReturnCreated_WithAdminToken()
    {
        // Arrange
        var client = _factory.CreateClient();
        
        // Login as admin
        var loginRequest = new LoginRequest
        {
            Username = "admin",
            Password = "Admin@123!"
        };
        var loginResponse = await client.PostAsJsonAsync("/api/auth/login", loginRequest);
        loginResponse.StatusCode.Should().Be(HttpStatusCode.OK, 
            "Admin login should succeed");
        var authResult = await loginResponse.Content.ReadFromJsonAsync<AuthResponse>();
        authResult.Should().NotBeNull();
        authResult!.AccessToken.Should().NotBeNullOrEmpty();
        
        // Decode and verify token claims
        var handler = new JwtSecurityTokenHandler();
        var token = handler.ReadJwtToken(authResult.AccessToken);
        var roleClaim = token.Claims.FirstOrDefault(c => c.Type == "role")?.Value;
        var scopeClaim = token.Claims.FirstOrDefault(c => c.Type == "scope")?.Value;
        
        roleClaim.Should().Be("Admin", "Token should have Admin role");
        scopeClaim.Should().Contain("screenings:write", "Token should have screenings:write scope");
        
        client.DefaultRequestHeaders.Authorization = 
            new AuthenticationHeaderValue("Bearer", authResult.AccessToken);

        var request = new CreateScreeningRequest
        {
            MovieTitle = "Interstellar",
            Hall = "Hall 1",
            StartsAt = DateTime.UtcNow.AddDays(7)
        };

        // Act
        var response = await client.PostAsJsonAsync("/api/screenings", request);
        var responseContent = await response.Content.ReadAsStringAsync();

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.Created, 
            $"Response: {responseContent}. Token role: {roleClaim}, scope: {scopeClaim}");
    }

    #endregion
}

