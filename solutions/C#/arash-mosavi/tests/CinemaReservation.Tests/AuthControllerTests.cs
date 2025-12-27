using System.Net;
using System.Net.Http.Json;
using CinemaReservation.DTOs.Auth;

namespace CinemaReservation.Tests;

[Collection("Sequential")]
public class AuthControllerTests : IClassFixture<CustomWebApplicationFactory>
{
    private readonly CustomWebApplicationFactory _factory;

    public AuthControllerTests(CustomWebApplicationFactory factory)
    {
        _factory = factory;
    }

    [Fact]
    public async Task Login_WithValidCredentials_ReturnsToken()
    {
        var client = _factory.CreateClient();
        var request = new LoginRequest { Username = "admin", Password = "Admin@123" };

        var response = await client.PostAsJsonAsync("/api/auth/login", request);

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        var result = await response.Content.ReadFromJsonAsync<LoginResponse>();
        Assert.NotNull(result);
        Assert.NotEmpty(result.AccessToken);
        Assert.NotEmpty(result.RefreshToken);
        Assert.Equal("Bearer", result.TokenType);
        Assert.True(result.ExpiresInSeconds > 0);
    }

    [Fact]
    public async Task Login_WithInvalidPassword_Returns401()
    {
        var client = _factory.CreateClient();
        var request = new LoginRequest { Username = "admin", Password = "WrongPassword" };

        var response = await client.PostAsJsonAsync("/api/auth/login", request);

        Assert.Equal(HttpStatusCode.Unauthorized, response.StatusCode);
    }

    [Fact]
    public async Task Login_WithNonExistentUser_Returns401()
    {
        var client = _factory.CreateClient();
        var request = new LoginRequest { Username = "nonexistent", Password = "Password123" };

        var response = await client.PostAsJsonAsync("/api/auth/login", request);

        Assert.Equal(HttpStatusCode.Unauthorized, response.StatusCode);
    }

    [Fact]
    public async Task Register_WithValidData_Returns201()
    {
        var client = _factory.CreateClient();
        var uniqueUsername = $"newuser_{Guid.NewGuid():N}";
        var request = new RegisterRequest { Username = uniqueUsername, Password = "NewUser@123" };

        var response = await client.PostAsJsonAsync("/api/auth/register", request);

        Assert.Equal(HttpStatusCode.Created, response.StatusCode);
    }

    [Fact]
    public async Task Register_WithExistingUsername_Returns400()
    {
        var client = _factory.CreateClient();
        var request = new RegisterRequest { Username = "admin", Password = "SomePassword@123" };

        var response = await client.PostAsJsonAsync("/api/auth/register", request);

        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
    }

    [Fact]
    public async Task Refresh_WithValidToken_ReturnsNewTokens()
    {
        var client = _factory.CreateClient();
        var loginRequest = new LoginRequest { Username = "admin", Password = "Admin@123" };
        var loginResponse = await client.PostAsJsonAsync("/api/auth/login", loginRequest);
        var loginResult = await loginResponse.Content.ReadFromJsonAsync<LoginResponse>();

        var refreshRequest = new RefreshTokenRequest { RefreshToken = loginResult!.RefreshToken };
        var refreshResponse = await client.PostAsJsonAsync("/api/auth/refresh", refreshRequest);

        Assert.Equal(HttpStatusCode.OK, refreshResponse.StatusCode);
        var refreshResult = await refreshResponse.Content.ReadFromJsonAsync<LoginResponse>();
        Assert.NotNull(refreshResult);
        Assert.NotEmpty(refreshResult.AccessToken);
        Assert.NotEmpty(refreshResult.RefreshToken);
        Assert.NotEqual(loginResult.RefreshToken, refreshResult.RefreshToken);
    }

    [Fact]
    public async Task Refresh_WithInvalidToken_Returns401()
    {
        var client = _factory.CreateClient();
        var refreshRequest = new RefreshTokenRequest { RefreshToken = "invalid-refresh-token" };

        var response = await client.PostAsJsonAsync("/api/auth/refresh", refreshRequest);

        Assert.Equal(HttpStatusCode.Unauthorized, response.StatusCode);
    }

    [Fact]
    public async Task Refresh_WithRevokedToken_Returns401()
    {
        var client = _factory.CreateClient();
        var loginRequest = new LoginRequest { Username = "admin", Password = "Admin@123" };
        var loginResponse = await client.PostAsJsonAsync("/api/auth/login", loginRequest);
        var loginResult = await loginResponse.Content.ReadFromJsonAsync<LoginResponse>();

        var revokeRequest = new RevokeTokenRequest { RefreshToken = loginResult!.RefreshToken };
        await client.PostAsJsonAsync("/api/auth/revoke", revokeRequest);

        var refreshRequest = new RefreshTokenRequest { RefreshToken = loginResult.RefreshToken };
        var refreshResponse = await client.PostAsJsonAsync("/api/auth/refresh", refreshRequest);

        Assert.Equal(HttpStatusCode.Unauthorized, refreshResponse.StatusCode);
    }

    [Fact]
    public async Task Revoke_WithValidToken_ReturnsOk()
    {
        var client = _factory.CreateClient();
        var loginRequest = new LoginRequest { Username = "admin", Password = "Admin@123" };
        var loginResponse = await client.PostAsJsonAsync("/api/auth/login", loginRequest);
        var loginResult = await loginResponse.Content.ReadFromJsonAsync<LoginResponse>();

        var revokeRequest = new RevokeTokenRequest { RefreshToken = loginResult!.RefreshToken };
        var revokeResponse = await client.PostAsJsonAsync("/api/auth/revoke", revokeRequest);

        Assert.Equal(HttpStatusCode.OK, revokeResponse.StatusCode);
    }

    [Fact]
    public async Task Revoke_WithInvalidToken_Returns400()
    {
        var client = _factory.CreateClient();
        var revokeRequest = new RevokeTokenRequest { RefreshToken = "invalid-token" };

        var response = await client.PostAsJsonAsync("/api/auth/revoke", revokeRequest);

        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
    }

    [Fact]
    public async Task Revoke_WithAlreadyRevokedToken_Returns400()
    {
        var client = _factory.CreateClient();
        var loginRequest = new LoginRequest { Username = "admin", Password = "Admin@123" };
        var loginResponse = await client.PostAsJsonAsync("/api/auth/login", loginRequest);
        var loginResult = await loginResponse.Content.ReadFromJsonAsync<LoginResponse>();

        var revokeRequest = new RevokeTokenRequest { RefreshToken = loginResult!.RefreshToken };
        await client.PostAsJsonAsync("/api/auth/revoke", revokeRequest);

        var secondRevokeResponse = await client.PostAsJsonAsync("/api/auth/revoke", revokeRequest);

        Assert.Equal(HttpStatusCode.BadRequest, secondRevokeResponse.StatusCode);
    }
}
