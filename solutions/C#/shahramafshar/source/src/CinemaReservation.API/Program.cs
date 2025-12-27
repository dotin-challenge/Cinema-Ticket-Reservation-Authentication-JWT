using CinemaReservation.Infrastructure;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.IdentityModel.Tokens;
using Microsoft.OpenApi;
using System.Text;


var builder = WebApplication.CreateBuilder(args);

// اضافه کردن HealthCheck
builder.Services.AddHealthChecks();

// Env secret required

builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(c =>
{
	c.SwaggerDoc("v1", new OpenApiInfo { Title = "CinemaReservation API", Version = "v1" });
	c.EnableAnnotations();
});

builder.Services.AddInfrastructure();

// AuthN
var jwtSecret = builder.Configuration["Jwt:Key"];
var issuer = builder.Configuration["Jwt:Issuer"];
var audience = builder.Configuration["Jwt:Audience"];
var signingKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(jwtSecret));

builder.Services.AddAuthentication(options =>
{
    options.DefaultAuthenticateScheme = JwtBearerDefaults.AuthenticationScheme;
    options.DefaultChallengeScheme = JwtBearerDefaults.AuthenticationScheme;
})
.AddJwtBearer(options =>
{
    options.RequireHttpsMetadata = true;
    options.SaveToken = false;
    options.TokenValidationParameters = new TokenValidationParameters
    {
        ValidateIssuerSigningKey = true,
        IssuerSigningKey = signingKey,
        ValidateIssuer = true,
        ValidIssuer = issuer,
        ValidateAudience = true,
        ValidAudience = audience,
        ValidateLifetime = true,
        ClockSkew = TimeSpan.FromSeconds(30)
    };
});

// AuthZ
builder.Services.AddAuthorization(options =>
{
    options.AddPolicy(CinemaReservation.API.Authorization.Policies.TicketsReserve, policy =>
    {
        policy.RequireAuthenticatedUser();
        policy.RequireClaim("scope", CinemaReservation.API.Authorization.Scopes.TicketsReserve);
    });
    options.AddPolicy(CinemaReservation.API.Authorization.Policies.ScreeningsCreate, policy =>
    {
        policy.RequireRole("Admin");
        policy.RequireClaim("scope", CinemaReservation.API.Authorization.Scopes.ScreeningsCreate);
    });
});

var app = builder.Build();

app.UseHttpsRedirection();

app.UseSwagger();
app.UseSwaggerUI();

app.UseAuthentication();
app.UseAuthorization();

app.MapControllers();

// Endpoint برای HealthCheck
app.MapHealthChecks("/health");

app.Run();
