using CinemaAuthJWT.DTOs;
using CinemaAuthJWT.Models;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.Extensions.Configuration;
using System.Net;
using System.Net.Http.Headers;
using System.Net.Http.Json;

namespace CinemaAuthJWT.Tests
{
    public class IntegrationTests : IClassFixture<WebApplicationFactory<Program>>
    {
        private readonly WebApplicationFactory<Program> _factory;
        private readonly HttpClient _client;
        private readonly string _adminToken;
        private readonly string _userToken;

        public IntegrationTests(WebApplicationFactory<Program> factory)
        {
            _factory = factory.WithWebHostBuilder(builder =>
            {
                builder.ConfigureAppConfiguration((context, config) =>
                {
                    // Override configuration for testing
                    config.AddInMemoryCollection(new Dictionary<string, string>
                    {
                        ["JwtSettings:SecretKey"] = "SuperSecretKeyWithAtLeast32CharactersLong!@#123",
                        ["JwtSettings:ExpiresInMinutes"] = "5"
                    });
                });
            });

            _client = _factory.CreateClient();

            // Get tokens for testing
            _adminToken = GetTokenAsync("admin", "Admin@123!").Result;
            _userToken = GetTokenAsync("alice", "P@ssw0rd!").Result;
        }

        private async Task<string> GetTokenAsync(string username, string password)
        {
            var loginRequest = new LoginRequest
            {
                Username = username,
                Password = password
            };

            var response = await _client.PostAsJsonAsync("/api/auth/login", loginRequest);
            response.EnsureSuccessStatusCode();

            var loginResponse = await response.Content.ReadFromJsonAsync<LoginResponse>();
            return loginResponse?.AccessToken ?? string.Empty;
        }

        [Fact]
        public async Task Login_ValidCredentials_ReturnsToken()
        {
            // Arrange
            var request = new LoginRequest
            {
                Username = "alice",
                Password = "P@ssw0rd!"
            };

            // Act
            var response = await _client.PostAsJsonAsync("/api/auth/login", request);
            var loginResponse = await response.Content.ReadFromJsonAsync<LoginResponse>();

            // Assert
            Assert.Equal(HttpStatusCode.OK, response.StatusCode);
            Assert.NotNull(loginResponse);
            Assert.NotNull(loginResponse.AccessToken);
            Assert.Equal("Bearer", loginResponse.TokenType);
            Assert.True(loginResponse.ExpiresInSeconds > 0);
        }

        [Fact]
        public async Task Login_InvalidCredentials_Returns401()
        {
            // Arrange
            var request = new LoginRequest
            {
                Username = "nonexistent",
                Password = "wrongpassword"
            };

            // Act
            var response = await _client.PostAsJsonAsync("/api/auth/login", request);
            var error = await response.Content.ReadFromJsonAsync<ErrorResponse>();

            // Assert
            Assert.Equal(HttpStatusCode.Unauthorized, response.StatusCode);
            Assert.NotNull(error);
            Assert.Equal("authentication_error", error.Type);
        }

        [Fact]
        public async Task ReserveTicket_WithoutToken_Returns401()
        {
            // Arrange
            var request = new ReserveTicketRequest
            {
                ScreeningId = Guid.NewGuid(),
                SeatNumber = "A1"
            };

            // Act
            var response = await _client.PostAsJsonAsync("/api/tickets/reserve", request);

            // Assert
            Assert.Equal(HttpStatusCode.Unauthorized, response.StatusCode);
        }

        [Fact]
        public async Task ReserveTicket_WithUserToken_Returns200()
        {
            // Arrange
            var screeningsResponse = await _client.GetAsync("/api/screenings");
            var screenings = await screeningsResponse.Content.ReadFromJsonAsync<List<Screening>>();

            var request = new ReserveTicketRequest
            {
                ScreeningId = screenings.First().Id,
                SeatNumber = "B2"
            };

            _client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", _userToken);

            // Act
            var response = await _client.PostAsJsonAsync("/api/tickets/reserve", request);
            var result = await response.Content.ReadFromJsonAsync<ReserveTicketResponse>();

            // Assert
            Assert.Equal(HttpStatusCode.OK, response.StatusCode);
            Assert.NotNull(result);
            Assert.NotEqual(Guid.Empty, result.ReservationId);
        }

        [Fact]
        public async Task AddScreening_WithUserToken_Returns403()
        {
            // Arrange
            var request = new AddScreeningRequest
            {
                MovieTitle = "Test Movie",
                Hall = "Test Hall",
                StartsAt = DateTime.UtcNow.AddDays(1),
                TotalSeats = 50
            };

            _client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", _userToken);

            // Act
            var response = await _client.PostAsJsonAsync("/api/screenings", request);

            // Assert
            Assert.Equal(HttpStatusCode.Forbidden, response.StatusCode);
        }

        [Fact]
        public async Task AddScreening_WithAdminToken_Returns201()
        {
            // Arrange
            var request = new AddScreeningRequest
            {
                MovieTitle = "Admin Test Movie",
                Hall = "Admin Hall",
                StartsAt = DateTime.UtcNow.AddDays(2).AddHours(15),
                TotalSeats = 100
            };

            _client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", _adminToken);

            // Act
            var response = await _client.PostAsJsonAsync("/api/screenings", request);

            // Assert
            Assert.Equal(HttpStatusCode.Created, response.StatusCode);
        }

        [Fact]
        public async Task GetScreenings_WithoutToken_Returns200()
        {
            // Act
            var response = await _client.GetAsync("/api/screenings");

            // Assert
            Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        }

        [Fact]
        public async Task GetMyReservations_WithToken_Returns200()
        {
            // Arrange
            _client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", _userToken);

            // Act
            var response = await _client.GetAsync("/api/tickets/my-reservations");

            // Assert
            Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        }

        [Fact]
        public async Task InvalidToken_Returns401()
        {
            // Arrange
            _client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", "invalid.token.here");

            // Act
            var response = await _client.GetAsync("/api/tickets/my-reservations");

            // Assert
            Assert.Equal(HttpStatusCode.Unauthorized, response.StatusCode);
        }
    }
}