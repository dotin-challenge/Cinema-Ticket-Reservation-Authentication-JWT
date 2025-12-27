using AspNetCoreRateLimit;
using FluentValidation;
using FluentValidation.AspNetCore;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Caching.Memory;
using Microsoft.IdentityModel.Tokens;
using Microsoft.OpenApi.Models;
using Serilog;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using System.Text.Json.Serialization;
using CinemaReservationSystem.API.Middleware;
using CinemaReservationSystem.Application.Interfaces;
using CinemaReservationSystem.Application.Services;
using CinemaReservationSystem.Application.Validators;
using CinemaReservationSystem.Domain.Common;
using CinemaReservationSystem.Domain.Entities;
using CinemaReservationSystem.Domain.Repositories;
using CinemaReservationSystem.Infrastructure.Data;
using CinemaReservationSystem.Infrastructure.Repositories;
using CinemaReservationSystem.Infrastructure.Services;

// Configure Serilog
Log.Logger = new LoggerConfiguration()
    .WriteTo.Console()
    .WriteTo.File("logs/cinema-api-.txt", rollingInterval: RollingInterval.Day)
    .CreateLogger();

var builder = WebApplication.CreateBuilder(args);

// Use Serilog
builder.Host.UseSerilog();

// Add services to the container
builder.Services.AddControllers()
    .AddJsonOptions(options =>
    {
        options.JsonSerializerOptions.Converters.Add(new JsonStringEnumConverter());
    });

// FluentValidation
builder.Services.AddValidatorsFromAssemblyContaining<LoginRequestValidator>();
builder.Services.AddFluentValidationAutoValidation();
builder.Services.AddFluentValidationClientsideAdapters();

// Swagger/OpenAPI
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(c =>
{
    c.SwaggerDoc("v1", new OpenApiInfo
    {
        Title = "Cinema Ticket Reservation API",
        Version = "v1",
        Description = "API for Cinema Ticket Reservation System with JWT Authentication"
    });

    // Add JWT Authentication to Swagger
    c.AddSecurityDefinition("Bearer", new OpenApiSecurityScheme
    {
        Description = "JWT Authorization header using the Bearer scheme. Enter 'Bearer' [space] and then your token.",
        Name = "Authorization",
        In = ParameterLocation.Header,
        Type = SecuritySchemeType.ApiKey,
        Scheme = "Bearer"
    });

    c.AddSecurityRequirement(new OpenApiSecurityRequirement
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

// Database Configuration
var connectionString = builder.Configuration.GetConnectionString("DefaultConnection") 
    ?? "Server=localhost;Database=CinemaReservationDb;Trusted_Connection=true;TrustServerCertificate=true;";

builder.Services.AddDbContext<ApplicationDbContext>(options =>
{
    if (builder.Environment.IsDevelopment())
    {
        // Using InMemory database for development
        options.UseInMemoryDatabase("CinemaReservationDb");
    }
    else
    {
        // Using SQL Server for production
        options.UseSqlServer(connectionString, sqlOptions =>
        {
            sqlOptions.EnableRetryOnFailure(
                maxRetryCount: 5,
                maxRetryDelay: TimeSpan.FromSeconds(30),
                errorNumbersToAdd: null);
            sqlOptions.MigrationsAssembly("CinemaReservationSystem.Infrastructure");
        });
    }
});

// JWT Configuration - Secret key MUST be configured externally
var jwtSecretKey = builder.Configuration["Jwt:SecretKey"] 
    ?? throw new InvalidOperationException("JWT SecretKey must be configured in appsettings.json or environment variables");
var jwtIssuer = builder.Configuration["Jwt:Issuer"] ?? "cinema-auth";
var jwtAudience = builder.Configuration["Jwt:Audience"] ?? "cinema-api";

// Clear default claim type mapping to preserve JWT claim names
JwtSecurityTokenHandler.DefaultInboundClaimTypeMap.Clear();

builder.Services.AddAuthentication(options =>
{
    options.DefaultAuthenticateScheme = JwtBearerDefaults.AuthenticationScheme;
    options.DefaultChallengeScheme = JwtBearerDefaults.AuthenticationScheme;
})
.AddJwtBearer(options =>
{
    options.TokenValidationParameters = new TokenValidationParameters
    {
        ValidateIssuerSigningKey = true,
        IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(jwtSecretKey)),
        ValidateIssuer = true,
        ValidIssuer = jwtIssuer,
        ValidateAudience = true,
        ValidAudience = jwtAudience,
        ValidateLifetime = true,
        ClockSkew = TimeSpan.Zero, // No tolerance for token expiration
        NameClaimType = JwtRegisteredClaimNames.Sub,
        RoleClaimType = "role"
    };
    
    options.Events = new JwtBearerEvents
    {
        OnAuthenticationFailed = context =>
        {
            if (context.Exception.GetType() == typeof(SecurityTokenExpiredException))
            {
                context.Response.Headers.Append("Token-Expired", "true");
            }
            return Task.CompletedTask;
        }
    };
});

// Authorization Policies
builder.Services.AddAuthorization(options =>
{
    // Admin only policy (role-based)
    options.AddPolicy("AdminOnly", policy => 
    {
        policy.RequireAuthenticatedUser();
        policy.RequireAssertion(context =>
        {
            // Try multiple claim types for role
            var roleClaim = context.User.FindFirst("role")?.Value 
                ?? context.User.FindFirst(ClaimTypes.Role)?.Value
                ?? context.User.Claims.FirstOrDefault(c => c.Type.EndsWith("/role"))?.Value;
            return roleClaim == "Admin";
        });
    });
    
    // Admin with screenings:write scope (role + scope based)
    options.AddPolicy("AdminWithScreeningsWrite", policy =>
    {
        policy.RequireAuthenticatedUser();
        policy.RequireAssertion(context =>
        {
            // Try multiple claim types for role
            var roleClaim = context.User.FindFirst("role")?.Value 
                ?? context.User.FindFirst(ClaimTypes.Role)?.Value
                ?? context.User.Claims.FirstOrDefault(c => c.Type.EndsWith("/role"))?.Value;
            
            // Try multiple claim types for scope
            var scopeClaim = context.User.FindFirst("scope")?.Value 
                ?? context.User.FindFirst("scp")?.Value
                ?? context.User.Claims.FirstOrDefault(c => c.Type.EndsWith("/scope"))?.Value;
            
            var isAdmin = roleClaim == "Admin";
            var hasScope = scopeClaim != null && scopeClaim.Split(' ').Contains("screenings:write");
            
            return isAdmin && hasScope;
        });
    });
    
    // Require tickets:reserve scope (scope-based)
    options.AddPolicy("RequireTicketsReserve", policy =>
    {
        policy.RequireAuthenticatedUser();
        policy.RequireAssertion(context =>
        {
            var scopeClaim = context.User.FindFirst("scope")?.Value 
                ?? context.User.FindFirst("scp")?.Value
                ?? context.User.Claims.FirstOrDefault(c => c.Type.EndsWith("/scope"))?.Value;
            return scopeClaim != null && scopeClaim.Split(' ').Contains("tickets:reserve");
        });
    });
});

// Rate Limiting Configuration
builder.Services.AddMemoryCache();
builder.Services.Configure<IpRateLimitOptions>(builder.Configuration.GetSection("IpRateLimiting"));
builder.Services.AddInMemoryRateLimiting();
builder.Services.AddSingleton<IRateLimitConfiguration, RateLimitConfiguration>();

// Health Checks
builder.Services.AddHealthChecks()
    .AddDbContextCheck<ApplicationDbContext>("database");

// CORS Configuration
builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowAll", policy =>
    {
        policy.AllowAnyOrigin()
              .AllowAnyMethod()
              .AllowAnyHeader();
    });
});

// Dependency Injection
// UnitOfWork
builder.Services.AddScoped<IUnitOfWork, UnitOfWork>();

// Repositories
builder.Services.AddScoped<IUserRepository, UserRepository>();
builder.Services.AddScoped<IRoleRepository, RoleRepository>();
builder.Services.AddScoped<IShowRepository, ShowRepository>();
builder.Services.AddScoped<IReservationRepository, ReservationRepository>();
builder.Services.AddScoped<IRefreshTokenRepository, RefreshTokenRepository>();
builder.Services.AddScoped<IRepository<Movie>, Repository<Movie>>();
builder.Services.AddScoped<IRepository<Hall>, Repository<Hall>>();
builder.Services.AddScoped<IRepository<Seat>, Repository<Seat>>();

// Memory Cache
builder.Services.AddMemoryCache();

// Services
builder.Services.AddScoped<IPasswordHasher, PasswordHasherService>();
builder.Services.AddScoped<IJwtService, JwtService>();
builder.Services.AddScoped<IRefreshTokenService, RefreshTokenService>();
builder.Services.AddScoped<IAuthService, AuthService>();
builder.Services.AddScoped<IReservationService, ReservationService>();

// Show Service with Caching
builder.Services.AddScoped<ShowService>();
builder.Services.AddScoped<IShowService>(sp =>
{
    var showService = sp.GetRequiredService<ShowService>();
    var cache = sp.GetRequiredService<IMemoryCache>();
    var logger = sp.GetRequiredService<ILogger<CachedShowService>>();
    return new CachedShowService(showService, cache, logger);
});

var app = builder.Build();

// Seed Database (skip in test environment)
if (!app.Environment.EnvironmentName.Equals("Testing", StringComparison.OrdinalIgnoreCase))
{
    using (var scope = app.Services.CreateScope())
    {
        var context = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();
        var passwordHasher = scope.ServiceProvider.GetRequiredService<IPasswordHasher>();
        
        // Ensure database is created (for SQL Server) or use EnsureCreated for InMemory
        if (!app.Environment.IsDevelopment() && context.Database.IsRelational())
        {
            await context.Database.MigrateAsync();
        }
        
        await DataSeeder.SeedAsync(context, passwordHasher);
    }
}

// Configure the HTTP request pipeline
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();

// Rate Limiting
app.UseIpRateLimiting();

app.UseCors("AllowAll");

// Request Logging Middleware
app.UseMiddleware<RequestLoggingMiddleware>();

// Exception Handling Middleware
app.UseMiddleware<ExceptionHandlingMiddleware>();

app.UseAuthentication();
app.UseAuthorization();

app.MapControllers();

// Health Check Endpoints
app.MapHealthChecks("/health");
app.MapHealthChecks("/health/ready", new Microsoft.AspNetCore.Diagnostics.HealthChecks.HealthCheckOptions
{
    Predicate = check => check.Tags.Contains("ready")
});

app.Run();

// Make Program class accessible for integration tests
public partial class Program { }
