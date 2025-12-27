using System.Net;
using System.Net.Http.Headers;
using System.Net.Http.Json;
using FluentAssertions;
using CinemaReservationSystem.Application.DTOs.Auth;
using CinemaReservationSystem.API.Controllers;
using CinemaReservationSystem.IntegrationTests.Helpers;

namespace CinemaReservationSystem.IntegrationTests.Controllers;

public class TicketsControllerTests : IClassFixture<WebApplicationFactoryHelper>
{
    private readonly WebApplicationFactoryHelper _factory;

    public TicketsControllerTests(WebApplicationFactoryHelper factory)
    {
        _factory = factory;
    }

    #region Authentication Tests

    [Fact]
    public async Task ReserveTicket_ShouldReturn401_WithoutToken()
    {
        // Arrange
        var client = _factory.CreateClient();
        var request = new ReserveTicketRequest
        {
            ScreeningId = 1,
            SeatNumber = "A1"
        };

        // Act
        var response = await client.PostAsJsonAsync("/api/tickets/reserve", request);

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.Unauthorized);
    }

    [Fact]
    public async Task ReserveTicket_ShouldWork_WithUserToken()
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

        var request = new ReserveTicketRequest
        {
            ScreeningId = 1,
            SeatNumber = "B5"
        };

        // Act
        var response = await client.PostAsJsonAsync("/api/tickets/reserve", request);

        // Assert
        // Should be OK or BadRequest (if screening/seat doesn't exist), but not Unauthorized or Forbidden
        response.StatusCode.Should().NotBe(HttpStatusCode.Unauthorized);
        response.StatusCode.Should().NotBe(HttpStatusCode.Forbidden);
    }

    [Fact]
    public async Task ReserveTicket_ShouldWork_WithAdminToken()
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
        loginResponse.StatusCode.Should().Be(HttpStatusCode.OK);
        var authResult = await loginResponse.Content.ReadFromJsonAsync<AuthResponse>();
        
        client.DefaultRequestHeaders.Authorization = 
            new AuthenticationHeaderValue("Bearer", authResult!.AccessToken);

        var request = new ReserveTicketRequest
        {
            ScreeningId = 1,
            SeatNumber = "C3"
        };

        // Act
        var response = await client.PostAsJsonAsync("/api/tickets/reserve", request);

        // Assert
        // Admin should also be able to reserve tickets (has tickets:reserve scope)
        response.StatusCode.Should().NotBe(HttpStatusCode.Unauthorized);
        response.StatusCode.Should().NotBe(HttpStatusCode.Forbidden);
    }

    #endregion

    #region Invalid Token Tests

    [Fact]
    public async Task ReserveTicket_ShouldReturn401_WithInvalidToken()
    {
        // Arrange
        var client = _factory.CreateClient();
        client.DefaultRequestHeaders.Authorization = 
            new AuthenticationHeaderValue("Bearer", "invalid.token.here");

        var request = new ReserveTicketRequest
        {
            ScreeningId = 1,
            SeatNumber = "A1"
        };

        // Act
        var response = await client.PostAsJsonAsync("/api/tickets/reserve", request);

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.Unauthorized);
    }

    [Fact]
    public async Task ReserveTicket_ShouldReturn401_WithExpiredToken()
    {
        // Arrange
        var client = _factory.CreateClient();
        // Using an expired token format
        var expiredToken = "eyJhbGciOiJIUzI1NiIsInR5cCI6IkpXVCJ9.eyJzdWIiOiIxIiwicm9sZSI6IlVzZXIiLCJzY29wZSI6InRpY2tldHM6cmVzZXJ2ZSIsImlhdCI6MTYwMDAwMDAwMCwiZXhwIjoxNjAwMDAwMDAxLCJpc3MiOiJjaW5lbWEtYXV0aCIsImF1ZCI6ImNpbmVtYS1hcGkifQ.invalid_signature";
        
        client.DefaultRequestHeaders.Authorization = 
            new AuthenticationHeaderValue("Bearer", expiredToken);

        var request = new ReserveTicketRequest
        {
            ScreeningId = 1,
            SeatNumber = "A1"
        };

        // Act
        var response = await client.PostAsJsonAsync("/api/tickets/reserve", request);

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.Unauthorized);
    }

    #endregion

    #region My Reservations Tests

    [Fact]
    public async Task GetMyReservations_ShouldReturn401_WithoutToken()
    {
        // Arrange
        var client = _factory.CreateClient();
        
        // Act
        var response = await client.GetAsync("/api/tickets/my-reservations");

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.Unauthorized);
    }

    [Fact]
    public async Task GetMyReservations_ShouldReturnOk_WithValidToken()
    {
        // Arrange
        var client = _factory.CreateClient();
        
        // Login as user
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

        // Act
        var response = await client.GetAsync("/api/tickets/my-reservations");

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.OK);
    }

    #endregion
}
