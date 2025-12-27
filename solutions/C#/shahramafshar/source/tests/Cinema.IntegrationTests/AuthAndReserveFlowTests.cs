using System;
using System.Collections.Generic;
using System.Net;
using System.Net.Http.Headers;
using System.Text;
using System.Text.Json;

namespace Cinema.IntegrationTests;



public class AuthAndReserveFlowTests : IClassFixture<CustomWebAppFactory>
{
    private readonly HttpClient _client;

    public AuthAndReserveFlowTests(CustomWebAppFactory factory)
    {
        _client = factory.CreateClient();
    }

    [Fact]
    public async Task Login_Then_ReserveTicket_AsUser_Succeeds()
    {
        var loginPayload = JsonSerializer.Serialize(new { username = "alice", password = "P@ssw0rd!" });
        var loginResp = await _client.PostAsync("/api/auth/login", new StringContent(loginPayload, Encoding.UTF8, "application/json"));
        Assert.Equal(HttpStatusCode.OK, loginResp.StatusCode);

        var json = await loginResp.Content.ReadAsStringAsync();
        using var doc = JsonDocument.Parse(json);
        var token = doc.RootElement.GetProperty("accessToken").GetString();

        // Create screening as admin
        var adminPayload = JsonSerializer.Serialize(new { username = "admin", password = "Admin@123" });
        var adminResp = await _client.PostAsync("/api/auth/login", new StringContent(adminPayload, Encoding.UTF8, "application/json"));
        var adminJson = await adminResp.Content.ReadAsStringAsync();
        var adminToken = JsonDocument.Parse(adminJson).RootElement.GetProperty("accessToken").GetString();

        _client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", adminToken);
        var screeningPayload = JsonSerializer.Serialize(new { movieTitle = "Interstellar", startTime = DateTimeOffset.UtcNow.AddHours(2), totalSeats = 100 });
        var createResp = await _client.PostAsync("/api/screenings", new StringContent(screeningPayload, Encoding.UTF8, "application/json"));
        Assert.Equal(HttpStatusCode.Created, createResp.StatusCode);

        var createdJson = await createResp.Content.ReadAsStringAsync();
        using var createdDoc = JsonDocument.Parse(createdJson);
        var screeningId = createdDoc.RootElement.GetProperty("id").GetGuid();

        // Reserve as user (needs scope tickets.reserve)
        _client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", token);
        var reservePayload = JsonSerializer.Serialize(new { screeningId, seats = new[] { "A1", "A2" } });
        var reserveResp = await _client.PostAsync("/api/tickets/reserve", new StringContent(reservePayload, Encoding.UTF8, "application/json"));
        Assert.Equal(HttpStatusCode.OK, reserveResp.StatusCode);
    }

    [Fact]
    public async Task CreateScreening_WithUserToken_Forbidden()
    {
        var loginPayload = JsonSerializer.Serialize(new { username = "alice", password = "P@ssw0rd!" });
        var loginResp = await _client.PostAsync("/api/auth/login", new StringContent(loginPayload, Encoding.UTF8, "application/json"));
        var token = JsonDocument.Parse(await loginResp.Content.ReadAsStringAsync()).RootElement.GetProperty("accessToken").GetString();

        _client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", token);
        var screeningPayload = JsonSerializer.Serialize(new { movieTitle = "A", startTime = DateTimeOffset.UtcNow.AddHours(1), totalSeats = 50 });
        var resp = await _client.PostAsync("/api/screenings", new StringContent(screeningPayload, Encoding.UTF8, "application/json"));

        Assert.Equal(HttpStatusCode.Forbidden, resp.StatusCode);
    }
}