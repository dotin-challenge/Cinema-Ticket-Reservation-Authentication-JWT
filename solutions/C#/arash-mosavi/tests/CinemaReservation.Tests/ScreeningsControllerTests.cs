using System.Net;
using System.Net.Http.Headers;
using System.Net.Http.Json;
using CinemaReservation.DTOs.Auth;
using CinemaReservation.DTOs.Screening;

namespace CinemaReservation.Tests;

[Collection("Sequential")]
public class ScreeningsControllerTests : IClassFixture<CustomWebApplicationFactory>
{
    private readonly CustomWebApplicationFactory _factory;

    public ScreeningsControllerTests(CustomWebApplicationFactory factory)
    {
        _factory = factory;
    }

    [Fact]
    public async Task CreateScreening_WithAdminToken_Returns201()
    {
        var client = _factory.CreateClient();
        var token = await GetTokenAsync(client, "admin", "Admin@123");

        var request = new CreateScreeningRequest
        {
            MovieTitle = "Test Movie",
            StartsAt = DateTime.UtcNow.AddDays(1),
            Hall = "Hall 1"
        };

        using var msg = new HttpRequestMessage(HttpMethod.Post, "/api/screenings");
        msg.Headers.Authorization = new AuthenticationHeaderValue("Bearer", token);
        msg.Content = JsonContent.Create(request);
        var response = await client.SendAsync(msg);

        Assert.Equal(HttpStatusCode.Created, response.StatusCode);
    }

    [Fact]
    public async Task CreateScreening_WithUserToken_Returns403()
    {
        var client = _factory.CreateClient();
        var token = await GetTokenAsync(client, "user", "User@123");

        var request = new CreateScreeningRequest
        {
            MovieTitle = "Test Movie",
            StartsAt = DateTime.UtcNow.AddDays(1),
            Hall = "Hall 1"
        };

        using var msg = new HttpRequestMessage(HttpMethod.Post, "/api/screenings");
        msg.Headers.Authorization = new AuthenticationHeaderValue("Bearer", token);
        msg.Content = JsonContent.Create(request);
        var response = await client.SendAsync(msg);

        Assert.Equal(HttpStatusCode.Forbidden, response.StatusCode);
    }

    [Fact]
    public async Task CreateScreening_WithoutToken_Returns401()
    {
        var client = _factory.CreateClient();

        var request = new CreateScreeningRequest
        {
            MovieTitle = "Test Movie",
            StartsAt = DateTime.UtcNow.AddDays(1),
            Hall = "Hall 1"
        };

        var response = await client.PostAsJsonAsync("/api/screenings", request);

        Assert.Equal(HttpStatusCode.Unauthorized, response.StatusCode);
    }

    [Fact]
    public async Task CreateScreening_WithInvalidToken_Returns401()
    {
        var client = _factory.CreateClient();

        var request = new CreateScreeningRequest
        {
            MovieTitle = "Test Movie",
            StartsAt = DateTime.UtcNow.AddDays(1),
            Hall = "Hall 1"
        };

        using var msg = new HttpRequestMessage(HttpMethod.Post, "/api/screenings");
        msg.Headers.Authorization = new AuthenticationHeaderValue("Bearer", "invalid.token.here");
        msg.Content = JsonContent.Create(request);
        var response = await client.SendAsync(msg);

        Assert.Equal(HttpStatusCode.Unauthorized, response.StatusCode);
    }

    [Fact]
    public async Task GetScreenings_WithValidToken_Returns200()
    {
        var client = _factory.CreateClient();
        var token = await GetTokenAsync(client, "user", "User@123");

        using var msg = new HttpRequestMessage(HttpMethod.Get, "/api/screenings");
        msg.Headers.Authorization = new AuthenticationHeaderValue("Bearer", token);
        var response = await client.SendAsync(msg);

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
    }

    [Fact]
    public async Task GetScreenings_WithoutToken_Returns401()
    {
        var client = _factory.CreateClient();

        var response = await client.GetAsync("/api/screenings");

        Assert.Equal(HttpStatusCode.Unauthorized, response.StatusCode);
    }

    private static async Task<string> GetTokenAsync(HttpClient client, string username, string password)
    {
        var loginRequest = new LoginRequest { Username = username, Password = password };
        var response = await client.PostAsJsonAsync("/api/auth/login", loginRequest);
        var result = await response.Content.ReadFromJsonAsync<LoginResponse>();
        return result!.AccessToken;
    }
}
