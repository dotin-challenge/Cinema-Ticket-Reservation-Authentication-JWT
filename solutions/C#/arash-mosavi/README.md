# Cinema Ticket Reservation - JWT Authentication

ASP.NET Core 8.0 Web API implementing JWT-based authentication and authorization for a cinema ticket reservation system.

## Quick Start

### Prerequisites

- .NET 8.0 SDK
- Any IDE (VS Code, Rider, Visual Studio)

### Setup

1. Set the JWT signing key environment variable:

```bash
# Linux/macOS
export JWT_SIGNING_KEY="YourSuperSecretKeyThatIsAtLeast32CharactersLong!"

# Windows (PowerShell)
$env:JWT_SIGNING_KEY="YourSuperSecretKeyThatIsAtLeast32CharactersLong!"

# Windows (CMD)
set JWT_SIGNING_KEY=YourSuperSecretKeyThatIsAtLeast32CharactersLong!
```

2. Build and run:

```bash
cd src/CinemaReservation
dotnet run
```

3. Access Swagger UI: `https://localhost:5001/swagger`

### Run Tests

```bash
dotnet test
```

---

## Architecture

```
src/CinemaReservation/
├── Authorization/          # Custom authorization handlers
│   ├── ScopeRequirement.cs
│   ├── ScopeAuthorizationHandler.cs
│   └── Scopes.cs
├── Configuration/          # Settings classes
│   └── JwtSettings.cs
├── Controllers/            # API endpoints
│   ├── AuthController.cs
│   ├── ScreeningsController.cs
│   └── TicketsController.cs
├── Domain/
│   ├── Entities/           # Domain models
│   │   ├── User.cs
│   │   ├── Screening.cs
│   │   ├── Ticket.cs
│   │   └── RefreshToken.cs
│   └── Enums/
│       └── Role.cs
├── DTOs/                   # Request/Response models
│   ├── Auth/
│   ├── Screening/
│   └── Ticket/
├── Infrastructure/
│   └── Data/
│       └── ApplicationDbContext.cs
├── Services/               # Business logic
│   ├── IAuthService.cs / AuthService.cs
│   ├── ITokenService.cs / TokenService.cs
│   ├── IScreeningService.cs / ScreeningService.cs
│   └── ITicketService.cs / TicketService.cs
└── Program.cs
```

---

## API Endpoints

### Authentication

| Method | Endpoint | Description | Auth Required |
|--------|----------|-------------|---------------|
| POST | `/api/auth/register` | Register new user | No |
| POST | `/api/auth/login` | Login and get tokens | No |
| POST | `/api/auth/refresh` | Refresh access token | No |
| POST | `/api/auth/revoke` | Revoke refresh token | No |

### Screenings

| Method | Endpoint | Description | Auth Required |
|--------|----------|-------------|---------------|
| POST | `/api/screenings` | Create screening | Admin + `screenings:write` |
| GET | `/api/screenings` | List all screenings | Authenticated |

### Tickets

| Method | Endpoint | Description | Auth Required |
|--------|----------|-------------|---------------|
| POST | `/api/tickets/reserve` | Reserve a ticket | `tickets:reserve` scope |

---

## JWT Structure

### Claims

| Claim | Description | Example |
|-------|-------------|---------|
| `sub` | User ID (GUID) | `b7b1b2a2-6a6a-4d2a-9f49-3d41e3b6d7f1` |
| `role` | User role | `Admin` or `User` |
| `scope` | Space-separated scopes | `tickets:reserve screenings:write` |
| `iat` | Issued at (Unix timestamp) | `1734567890` |
| `exp` | Expiration (Unix timestamp) | `1734571490` |
| `iss` | Issuer | `CinemaReservation` |
| `aud` | Audience | `CinemaReservationApi` |

### Example Decoded JWT Payload

```json
{
  "sub": "b7b1b2a2-6a6a-4d2a-9f49-3d41e3b6d7f1",
  "iat": 1734567890,
  "role": "Admin",
  "scope": "tickets:reserve screenings:write",
  "exp": 1734571490,
  "iss": "CinemaReservation",
  "aud": "CinemaReservationApi"
}
```

---

## Example Requests

### Register

```http
POST /api/auth/register
Content-Type: application/json

{
  "username": "alice",
  "password": "Alice@123"
}
```

Response: `201 Created`

### Login

```http
POST /api/auth/login
Content-Type: application/json

{
  "username": "admin",
  "password": "Admin@123"
}
```

Response:
```json
{
  "accessToken": "eyJhbGciOiJIUzI1NiIs...",
  "refreshToken": "base64-encoded-random-string",
  "tokenType": "Bearer",
  "expiresInSeconds": 3600
}
```

### Refresh Token

```http
POST /api/auth/refresh
Content-Type: application/json

{
  "refreshToken": "your-refresh-token"
}
```

### Create Screening (Admin Only)

```http
POST /api/screenings
Authorization: Bearer <admin-jwt>
Content-Type: application/json

{
  "movieTitle": "Interstellar",
  "startsAt": "2025-12-20T20:30:00Z",
  "hall": "Hall 1"
}
```

Response:
```json
{
  "id": 1,
  "movieTitle": "Interstellar",
  "startsAt": "2025-12-20T20:30:00Z",
  "hall": "Hall 1"
}
```

### Reserve Ticket

```http
POST /api/tickets/reserve
Authorization: Bearer <jwt>
Content-Type: application/json

{
  "screeningId": 1,
  "seatNumber": "A12"
}
```

Response:
```json
{
  "reservationId": "c93a1d9c-3e9c-4c5b-8a59-57f0f7f9c5a2",
  "status": "Reserved"
}
```

---

## Security Implementation

### Password Security
- BCrypt hashing with default work factor
- No plaintext password storage or logging

### Token Security
- HS256 signing algorithm
- Signing key from environment variable (not hardcoded)
- Access token lifetime: 60 minutes (configurable)
- Refresh token lifetime: 7 days (configurable)
- Refresh token rotation on use (old token revoked)

### JWT Validation
- Signature validation
- Expiration (`exp`) check
- Not before (`nbf`) check
- Issuer (`iss`) validation
- Audience (`aud`) validation
- Zero clock skew tolerance

### Authorization
- Role-based: `User`, `Admin`
- Scope-based: `tickets:reserve`, `screenings:write`
- Combined policy: Admin role + required scope for screenings

### Error Responses
- Generic error messages (no information leakage)
- `401 Unauthorized`: Missing or invalid token
- `403 Forbidden`: Valid token but insufficient permissions

---

## Configuration

### appsettings.json

```json
{
  "Jwt": {
    "Issuer": "CinemaReservation",
    "Audience": "CinemaReservationApi",
    "AccessTokenLifetimeMinutes": 60,
    "RefreshTokenLifetimeDays": 7
  }
}
```

### Environment Variables

| Variable | Description | Required |
|----------|-------------|----------|
| `JWT_SIGNING_KEY` | Secret key for signing JWTs (min 32 chars) | Yes |

---

## Test Coverage

22 integration tests covering:

### Auth Tests
- Login with valid credentials
- Login with invalid password (401)
- Login with non-existent user (401)
- Register with valid data (201)
- Register with existing username (400)
- Refresh with valid token
- Refresh with invalid token (401)
- Refresh with revoked token (401)
- Revoke with valid token
- Revoke with invalid token (400)
- Revoke already revoked token (400)

### Screening Tests
- Admin creates screening (201)
- User cannot create screening (403)
- List screenings (authenticated)
- List screenings without token (401)

### Ticket Tests
- Reserve ticket with valid token
- Reserve same seat twice (400)
- Reserve without token (401)
- Reserve without required scope (403)

---

## Seed Data

The application seeds two users on startup:

| Username | Password | Role | Scopes |
|----------|----------|------|--------|
| `admin` | `Admin@123` | Admin | `tickets:reserve`, `screenings:write` |
| `user` | `User@123` | User | `tickets:reserve` |

---

## Design Decisions

1. **InMemory Database**: Chose EF Core InMemory for simplicity and easy testing. Can be swapped for SQL Server/PostgreSQL.

2. **Scope Format**: Using space-separated string (`scope: "tickets:reserve screenings:write"`) following OAuth 2.0 convention.

3. **Refresh Token Storage**: Stored in database with revocation support. Token rotation implemented for security.

4. **Custom Authorization Handler**: `ScopeAuthorizationHandler` validates scope claims against policy requirements.

5. **MapInboundClaims = false**: Prevents ASP.NET Core from mapping JWT claims to long URI-based claim types, keeping `role` as `role` instead of `http://schemas.microsoft.com/ws/2008/06/identity/claims/role`.
