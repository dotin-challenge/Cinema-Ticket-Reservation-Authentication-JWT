using System.Net;
using System.Net.Http.Headers;
using System.Net.Http.Json;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.VisualStudio.TestPlatform.TestHost;
using Xunit;

namespace CinemaTicketAuth.Tests;

public class AuthTests : IClassFixture<WebApplicationFactory<Program>>
{
    private readonly HttpClient _client;

    public AuthTests(WebApplicationFactory<Program> factory)
    {
        _client = factory.CreateClient();
    }

    [Fact]
    public async Task Login_WithValidCredentials_ReturnsTokens()
    {
        // Arrange
        var loginRequest = new
        {
            username = "user1",
            password = "password123"
        };

        // Act
        var response = await _client.PostAsJsonAsync("/api/auth/login", loginRequest);
        var result = await response.Content.ReadFromJsonAsync<dynamic>();

        // Assert
        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        Assert.NotNull(result);
    }

    [Fact]
    public async Task ReserveTicket_WithValidToken_ReturnsSuccess()
    {
        // Arrange - Login first
        var token = await GetUserToken();
        _client.DefaultRequestHeaders.Authorization =
            new AuthenticationHeaderValue("Bearer", token);

        var reserveRequest = new { screeningId = 1, seatNumber = "A1" };

        // Act
        var response = await _client.PostAsJsonAsync("/api/tickets/reserve", reserveRequest);

        // Assert
        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
    }

    [Fact]
    public async Task ReserveTicket_WithoutToken_Returns401()
    {
        // Arrange
        var reserveRequest = new { screeningId = 1, seatNumber = "A1" };

        // Act
        var response = await _client.PostAsJsonAsync("/api/tickets/reserve", reserveRequest);

        // Assert
        Assert.Equal(HttpStatusCode.Unauthorized, response.StatusCode);
    }

    [Fact]
    public async Task AddScreening_WithUserToken_Returns403()
    {
        // Arrange - Login as regular user
        var token = await GetUserToken();
        _client.DefaultRequestHeaders.Authorization =
            new AuthenticationHeaderValue("Bearer", token);

        var screeningRequest = new
        {
            movieTitle = "New Movie",
            showTime = DateTime.UtcNow.AddDays(1)
        };

        // Act
        var response = await _client.PostAsJsonAsync("/api/screenings", screeningRequest);

        // Assert
        Assert.Equal(HttpStatusCode.Forbidden, response.StatusCode);
    }

    private async Task<string> GetUserToken()
    {
        var loginRequest = new { username = "user1", password = "password123" };
        var response = await _client.PostAsJsonAsync("/api/auth/login", loginRequest);
        var result = await response.Content.ReadFromJsonAsync<TokenResponse>();
        return result?.AccessToken ?? string.Empty;
    }

    private record TokenResponse(string AccessToken, string RefreshToken);
}
