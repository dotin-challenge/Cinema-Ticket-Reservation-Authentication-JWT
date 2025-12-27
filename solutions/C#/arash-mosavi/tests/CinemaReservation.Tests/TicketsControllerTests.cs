using System.Net;
using System.Net.Http.Headers;
using System.Net.Http.Json;
using CinemaReservation.DTOs.Auth;
using CinemaReservation.DTOs.Screening;
using CinemaReservation.DTOs.Ticket;

namespace CinemaReservation.Tests;

[Collection("Sequential")]
public class TicketsControllerTests : IClassFixture<CustomWebApplicationFactory>
{
    private readonly CustomWebApplicationFactory _factory;

    public TicketsControllerTests(CustomWebApplicationFactory factory)
    {
        _factory = factory;
    }

    [Fact]
    public async Task ReserveTicket_WithValidToken_Returns200()
    {
        var client = _factory.CreateClient();

        var adminToken = await GetTokenAsync(client, "admin", "Admin@123");

        var screeningRequest = new CreateScreeningRequest
        {
            MovieTitle = "Interstellar",
            StartsAt = DateTime.UtcNow.AddDays(1),
            Hall = "Hall 1"
        };

        using var screeningMsg = new HttpRequestMessage(HttpMethod.Post, "/api/screenings");
        screeningMsg.Headers.Authorization = new AuthenticationHeaderValue("Bearer", adminToken);
        screeningMsg.Content = JsonContent.Create(screeningRequest);
        var screeningResponse = await client.SendAsync(screeningMsg);
        var screening = await screeningResponse.Content.ReadFromJsonAsync<ScreeningResponse>();

        var userToken = await GetTokenAsync(client, "user", "User@123");

        var reserveRequest = new ReserveTicketRequest
        {
            ScreeningId = screening!.Id,
            SeatNumber = $"A{Guid.NewGuid():N}"[..6]
        };

        using var reserveMsg = new HttpRequestMessage(HttpMethod.Post, "/api/tickets/reserve");
        reserveMsg.Headers.Authorization = new AuthenticationHeaderValue("Bearer", userToken);
        reserveMsg.Content = JsonContent.Create(reserveRequest);
        var response = await client.SendAsync(reserveMsg);

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        var result = await response.Content.ReadFromJsonAsync<ReserveTicketResponse>();
        Assert.NotNull(result);
        Assert.NotEqual(Guid.Empty, result.ReservationId);
        Assert.Equal("Reserved", result.Status);
    }

    [Fact]
    public async Task ReserveTicket_WithoutToken_Returns401()
    {
        var client = _factory.CreateClient();

        var request = new ReserveTicketRequest
        {
            ScreeningId = 1,
            SeatNumber = "Z99"
        };

        var response = await client.PostAsJsonAsync("/api/tickets/reserve", request);

        Assert.Equal(HttpStatusCode.Unauthorized, response.StatusCode);
    }

    [Fact]
    public async Task ReserveTicket_WithInvalidToken_Returns401()
    {
        var client = _factory.CreateClient();

        var request = new ReserveTicketRequest
        {
            ScreeningId = 1,
            SeatNumber = "Z98"
        };

        using var msg = new HttpRequestMessage(HttpMethod.Post, "/api/tickets/reserve");
        msg.Headers.Authorization = new AuthenticationHeaderValue("Bearer", "invalid.token.here");
        msg.Content = JsonContent.Create(request);
        var response = await client.SendAsync(msg);

        Assert.Equal(HttpStatusCode.Unauthorized, response.StatusCode);
    }

    [Fact]
    public async Task ReserveTicket_WithNonExistentScreening_Returns400()
    {
        var client = _factory.CreateClient();
        var token = await GetTokenAsync(client, "user", "User@123");

        var request = new ReserveTicketRequest
        {
            ScreeningId = 99999,
            SeatNumber = "Z97"
        };

        using var msg = new HttpRequestMessage(HttpMethod.Post, "/api/tickets/reserve");
        msg.Headers.Authorization = new AuthenticationHeaderValue("Bearer", token);
        msg.Content = JsonContent.Create(request);
        var response = await client.SendAsync(msg);

        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
    }

    [Fact]
    public async Task ReserveTicket_AdminCanAlsoReserve_Returns200()
    {
        var client = _factory.CreateClient();
        var adminToken = await GetTokenAsync(client, "admin", "Admin@123");

        var screeningRequest = new CreateScreeningRequest
        {
            MovieTitle = $"Movie_{Guid.NewGuid():N}",
            StartsAt = DateTime.UtcNow.AddDays(2),
            Hall = "Hall Admin"
        };

        using var screeningMsg = new HttpRequestMessage(HttpMethod.Post, "/api/screenings");
        screeningMsg.Headers.Authorization = new AuthenticationHeaderValue("Bearer", adminToken);
        screeningMsg.Content = JsonContent.Create(screeningRequest);
        var screeningResponse = await client.SendAsync(screeningMsg);

        Assert.Equal(HttpStatusCode.Created, screeningResponse.StatusCode);

        var screening = await screeningResponse.Content.ReadFromJsonAsync<ScreeningResponse>();
        Assert.NotNull(screening);

        var reserveRequest = new ReserveTicketRequest
        {
            ScreeningId = screening.Id,
            SeatNumber = $"B{Guid.NewGuid():N}"[..6]
        };

        using var reserveMsg = new HttpRequestMessage(HttpMethod.Post, "/api/tickets/reserve");
        reserveMsg.Headers.Authorization = new AuthenticationHeaderValue("Bearer", adminToken);
        reserveMsg.Content = JsonContent.Create(reserveRequest);
        var response = await client.SendAsync(reserveMsg);

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
    }

    private static async Task<string> GetTokenAsync(HttpClient client, string username, string password)
    {
        var loginRequest = new LoginRequest { Username = username, Password = password };
        var response = await client.PostAsJsonAsync("/api/auth/login", loginRequest);
        var result = await response.Content.ReadFromJsonAsync<LoginResponse>();
        return result!.AccessToken;
    }
}
