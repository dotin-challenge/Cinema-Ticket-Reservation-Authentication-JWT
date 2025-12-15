using System.Text;
using CinemaReservation.Authorization;
using CinemaReservation.Configuration;
using CinemaReservation.Domain.Entities;
using CinemaReservation.Domain.Enums;
using CinemaReservation.Infrastructure.Data;
using CinemaReservation.Services;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Authorization;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using Microsoft.OpenApi.Models;

var builder = WebApplication.CreateBuilder(args);

var jwtSettings = builder.Configuration.GetSection(JwtSettings.SectionName).Get<JwtSettings>()
    ?? throw new InvalidOperationException("JWT settings not configured");

var signingKey = Environment.GetEnvironmentVariable("JWT_SIGNING_KEY")
    ?? throw new InvalidOperationException("JWT_SIGNING_KEY environment variable is required");

jwtSettings.SigningKey = signingKey;

builder.Services.Configure<JwtSettings>(options =>
{
    options.Issuer = jwtSettings.Issuer;
    options.Audience = jwtSettings.Audience;
    options.SigningKey = jwtSettings.SigningKey;
    options.AccessTokenLifetimeMinutes = jwtSettings.AccessTokenLifetimeMinutes;
    options.RefreshTokenLifetimeDays = jwtSettings.RefreshTokenLifetimeDays;
});

builder.Services.AddDbContext<ApplicationDbContext>(options =>
    options.UseInMemoryDatabase("CinemaDb"));

builder.Services.AddScoped<ITokenService, TokenService>();
builder.Services.AddScoped<IAuthService, AuthService>();
builder.Services.AddScoped<IScreeningService, ScreeningService>();
builder.Services.AddScoped<ITicketService, TicketService>();
builder.Services.AddSingleton<IAuthorizationHandler, ScopeAuthorizationHandler>();

builder.Services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
    .AddJwtBearer(options =>
    {
        options.MapInboundClaims = false;
        options.TokenValidationParameters = new TokenValidationParameters
        {
            ValidateIssuer = true,
            ValidateAudience = true,
            ValidateLifetime = true,
            ValidateIssuerSigningKey = true,
            ValidIssuer = jwtSettings.Issuer,
            ValidAudience = jwtSettings.Audience,
            IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(jwtSettings.SigningKey)),
            ClockSkew = TimeSpan.Zero,
            RoleClaimType = "role",
            NameClaimType = "sub"
        };
    });

builder.Services.AddAuthorizationBuilder()
    .AddPolicy("RequireTicketsReserve", policy =>
        policy.Requirements.Add(new ScopeRequirement(Scopes.TicketsReserve)))
    .AddPolicy("RequireScreeningsWrite", policy =>
        policy.Requirements.Add(new ScopeRequirement(Scopes.ScreeningsWrite)))
    .AddPolicy("AdminWithScreeningsWrite", policy =>
        policy.RequireRole("Admin")
              .Requirements.Add(new ScopeRequirement(Scopes.ScreeningsWrite)));

builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(options =>
{
    options.AddSecurityDefinition("Bearer", new OpenApiSecurityScheme
    {
        Description = "JWT Authorization header using the Bearer scheme. Enter 'Bearer' [space] and then your token",
        Name = "Authorization",
        In = ParameterLocation.Header,
        Type = SecuritySchemeType.ApiKey,
        Scheme = "Bearer"
    });

    options.AddSecurityRequirement(new OpenApiSecurityRequirement
    {
        {
            new OpenApiSecurityScheme
            {
                Reference = new OpenApiReference
                {
                    Type = ReferenceType.SecurityScheme,
                    Id = "Bearer"
                }
            },
            Array.Empty<string>()
        }
    });
});

var app = builder.Build();

using (var scope = app.Services.CreateScope())
{
    var context = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();
    await SeedDataAsync(context);
}

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseAuthentication();
app.UseAuthorization();

app.MapControllers();

app.Run();

static async Task SeedDataAsync(ApplicationDbContext context)
{
    if (await context.Users.AnyAsync())
        return;

    var adminUser = new User
    {
        Id = Guid.NewGuid(),
        Username = "admin",
        PasswordHash = BCrypt.Net.BCrypt.HashPassword("Admin@123"),
        Role = Role.Admin,
        Scopes = [Scopes.TicketsReserve, Scopes.ScreeningsWrite],
        CreatedAt = DateTime.UtcNow
    };

    var regularUser = new User
    {
        Id = Guid.NewGuid(),
        Username = "user",
        PasswordHash = BCrypt.Net.BCrypt.HashPassword("User@123"),
        Role = Role.User,
        Scopes = [Scopes.TicketsReserve],
        CreatedAt = DateTime.UtcNow
    };

    context.Users.AddRange(adminUser, regularUser);
    await context.SaveChangesAsync();
}

public partial class Program { }
