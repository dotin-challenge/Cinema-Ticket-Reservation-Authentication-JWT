# Cinema Ticket Reservation System

A cinema ticket reservation API with JWT authentication and authorization.

## Features

- JWT Authentication with Access Token and Refresh Token
- Role-based Authorization (Admin, User)
- Scope-based Authorization (tickets:reserve, screenings:write)
- Clean Architecture
- BCrypt Password Hashing
- Rate Limiting
- Swagger Documentation

## Getting Started

### Prerequisites

- .NET 8.0 SDK

### Run

```bash
cd CinemaReservationSystem.API
dotnet run
```

API: `https://localhost:7001`  
Swagger: `https://localhost:7001/swagger`

### Test

```bash
dotnet test
```

## Configuration

JWT settings in `appsettings.json`:

```json
{
  "Jwt": {
    "SecretKey": "<your-secret-key>",
    "Issuer": "cinema-auth",
    "Audience": "cinema-api",
    "AccessTokenExpirationMinutes": "60"
  }
}
```

## API Endpoints

| Method | Endpoint | Description | Auth |
|--------|----------|-------------|------|
| POST | /api/auth/login | Login | - |
| POST | /api/auth/register | Register | - |
| POST | /api/auth/refresh | Refresh token | - |
| GET | /api/screenings | Get screenings | - |
| POST | /api/screenings | Create screening | Admin |
| POST | /api/tickets/reserve | Reserve ticket | User/Admin |

## Test Users

| Username | Password | Role |
|----------|----------|------|
| admin | Admin@123! | Admin |
| user | User@123! | User |
| alice | P@ssw0rd! | User |

## JWT Claims

```json
{
  "sub": "1",
  "role": "User",
  "scope": "tickets:reserve",
  "iss": "cinema-auth",
  "aud": "cinema-api",
  "iat": 1702500000,
  "exp": 1702503600
}
```

## Author

Parsa Panahpoor

