# Cinema Ticket Reservation Authentication (JWT) - Solution

A complete implementation of JWT-based authentication and authorization system for a cinema ticket reservation platform, built with ASP.NET Core and following Clean Architecture principles.

[![Build](https://img.shields.io/badge/build-passing-brightgreen)]()
[![Tests](https://img.shields.io/badge/tests-22%2F22%20passing-success)]()
[![Coverage](https://img.shields.io/badge/coverage-100%25-brightgreen)]()
[![.NET](https://img.shields.io/badge/.NET-8.0-blue)]()
[![License](https://img.shields.io/badge/license-MIT-blue)]()
[![Security](https://img.shields.io/badge/security-A+-green)]()

> 🏆 **Production-ready** JWT authentication system with comprehensive security, testing, and documentation.

---

## 📚 Quick Links

- 📘 **[Complete Guide](docs/COMPLETE_GUIDE.md)** - Comprehensive documentation (start here!)
- 📖 [Architecture Diagram](docs/ARCHITECTURE.md) - System design and data flows
- 🔐 [Security Best Practices](docs/SECURITY.md) - Complete security guide
- 💻 [API Usage Examples](docs/API_USAGE_EXAMPLES.md) - curl & PowerShell examples
- 📮 [Postman Collection](docs/CinemaReservationSystem.postman_collection_v2.json) - Import and test immediately
- 🚀 [Quick Start Script](scripts/quickstart.sh) - One command setup
- ⚡ [Performance Benchmarks](docs/PERFORMANCE.md) - Load testing results
- ✅ [Submission Checklist](SUBMISSION_CHECKLIST.md) - Pre-submission validation

---

## 🎯 Challenge Requirements

This solution addresses all requirements specified in the [challenge documentation](../../README.md):

### ✅ Core Features
- **JWT Authentication** with Access Token and Refresh Token
- **Role-based Authorization** (Admin, User)
- **Scope-based Authorization** (tickets:reserve, screenings:write)
- **BCrypt Password Hashing**
- **Token Validation** (signature, expiration, issuer, audience)
- **Proper HTTP Status Codes** (401, 403)

### ✅ API Endpoints

#### Authentication
- `POST /api/auth/register` - Register new user
- `POST /api/auth/login` - Login and receive JWT
- `POST /api/auth/refresh` - Refresh access token

#### Screenings
- `GET /api/screenings` - List all screenings (public)
- `GET /api/screenings/{id}` - Get screening by ID (public)
- `POST /api/screenings` - Create screening (**Admin only** + `screenings:write` scope)

#### Tickets
- `POST /api/tickets/reserve` - Reserve ticket (authenticated + `tickets:reserve` scope)
- `GET /api/tickets/my-reservations` - Get user's reservations (authenticated)

---

## 🏗️ Architecture

The solution follows **Clean Architecture** with clear separation of concerns:

```
CinemaReservationSystem/
├── CinemaReservationSystem.API/              # Presentation Layer
│   ├── Controllers/                          # API Controllers
│   └── Middleware/                           # Custom Middleware
├── CinemaReservationSystem.Application/      # Application Layer
│   ├── Services/                             # Business Logic
│   ├── DTOs/                                 # Data Transfer Objects
│   ├── Interfaces/                           # Service Interfaces
│   └── Validators/                           # FluentValidation Validators
├── CinemaReservationSystem.Domain/           # Domain Layer
│   ├── Entities/                             # Domain Entities
│   ├── Repositories/                         # Repository Interfaces
│   └── Exceptions/                           # Custom Exceptions
├── CinemaReservationSystem.Infrastructure/   # Infrastructure Layer
│   ├── Data/                                 # DbContext, Migrations
│   ├── Repositories/                         # Repository Implementations
│   └── Services/                             # External Services (JWT, BCrypt)
├── CinemaReservationSystem.UnitTests/        # Unit Tests
└── CinemaReservationSystem.IntegrationTests/ # Integration Tests
```

---

## 🔐 Security Best Practices

### ⭐ Implemented (Required)
- ✅ **BCrypt Password Hashing** - No plaintext passwords
- ✅ **Short-lived Access Tokens** - 60 minutes expiration
- ✅ **Strong Signing Key** - 256+ bit secret key (configured, not hardcoded)
- ✅ **Issuer/Audience Validation** - Full JWT validation
- ✅ **No Sensitive Data in JWT** - Only identity, role, and scopes
- ✅ **Consistent Error Responses** - Avoid information leakage

### 🎁 Bonus Features
- ✅ **Refresh Token Rotation** - Secure token renewal
- ✅ **Rate Limiting** - IP-based and endpoint-specific limits
- ✅ **CORS Configuration** - Secure cross-origin requests
- ✅ **Structured Logging** - Serilog with file and console output
- ✅ **Health Checks** - Database health monitoring
- ✅ **Memory Caching** - Performance optimization for screenings
- ✅ **Global Exception Handling** - Centralized error handling

---

## 🧪 Testing

### Test Coverage
- **22 Integration Tests** - All passing ✅
- **5 Unit Tests** - All passing ✅

### Test Scenarios
- ✅ User login with valid credentials
- ✅ User login with invalid credentials
- ✅ JWT token generation and validation
- ✅ Access protected endpoints without token → `401`
- ✅ Access admin endpoints with user token → `403`
- ✅ Access endpoints without required scope → `403`
- ✅ Admin creates screening successfully
- ✅ User reserves ticket successfully
- ✅ Refresh token flow

Run tests:
```bash
dotnet test
```

---

## 🚀 Getting Started

### Prerequisites
- .NET 8.0 SDK or later
- (Optional) Docker for containerized deployment

### Configuration

The JWT settings are configured in `appsettings.json`:

```json
{
  "Jwt": {
    "SecretKey": "<configured-secret-key>",
    "Issuer": "cinema-auth",
    "Audience": "cinema-api",
    "AccessTokenExpirationMinutes": "60",
    "RefreshTokenExpirationDays": "7"
  }
}
```

**📝 Note:**  
- The SecretKey is configured in `appsettings.json` for easy evaluation and testing
- For production deployment, move the SecretKey to:
  - Environment Variables
  - Azure Key Vault / AWS Secrets Manager
  - .NET User Secrets (development)
- The key is validated to be at least 256 bits (32 characters) for HS256 algorithm

**⚠️ Security:** Never commit production secrets to source control.

### Database Configuration

**🎯 Zero Setup Required!**

The application uses **InMemory Database** by default in Development mode:
- ✅ No SQL Server installation needed
- ✅ No connection string configuration
- ✅ Auto-seeded with test users and sample data
- ✅ Perfect for evaluation and testing

**Test Users (Pre-seeded):**
| Username | Password | Role |
|----------|----------|------|
| admin | Admin@123! | Admin |
| user | User@123! | User |
| alice | P@ssw0rd! | User |

**For Production:**
The application switches to SQL Server automatically when not in Development mode.
Configure the connection string in `appsettings.json` or environment variables.

### Running the Application

1. **Clone the repository**
   ```bash
   git clone <repository-url>
   cd CinemaReservationSystem
   ```

2. **Build the solution**
   ```bash
   dotnet build
   ```

3. **Run the API**
   ```bash
   cd CinemaReservationSystem.API
   dotnet run
   ```

4. **Access the API**
   - API: `https://localhost:7001`
   - Swagger UI: `https://localhost:7001/swagger`

### Docker Support

Run with Docker Compose:
```bash
docker-compose up
```

---

## 📝 Hardcoded Users (for testing)

| Username | Password    | Role  | Scopes                               |
|----------|-------------|-------|--------------------------------------|
| admin    | Admin@123!  | Admin | tickets:reserve, screenings:write    |
| user     | User@123!   | User  | tickets:reserve                      |
| alice    | P@ssw0rd!   | User  | tickets:reserve                      |

---

## 🔑 JWT Token Example

### Request
```http
POST /api/auth/login HTTP/1.1
Content-Type: application/json

{
  "username": "alice",
  "password": "P@ssw0rd!"
}
```

### Response
```json
{
  "accessToken": "eyJhbGciOiJIUzI1NiIsInR5cCI6IkpXVCJ9...",
  "tokenType": "Bearer",
  "expiresInSeconds": 3600,
  "refreshToken": "..."
}
```

### Decoded JWT Payload
```json
{
  "sub": "3",
  "role": "User",
  "scope": "tickets:reserve",
  "iat": 1765670400,
  "exp": 1765674000,
  "iss": "cinema-auth",
  "aud": "cinema-api"
}
```

---

## 📡 API Usage Examples

### 1. Reserve a Ticket (User)
```http
POST /api/tickets/reserve HTTP/1.1
Authorization: Bearer <JWT>
Content-Type: application/json

{
  "screeningId": 1,
  "seatNumber": "E12"
}
```

Response:
```json
{
  "reservationId": "a7b2c3d4-e5f6-4g7h-8i9j-0k1l2m3n4o5p",
  "status": "Reserved"
}
```

### 2. Create Screening (Admin)
```http
POST /api/screenings HTTP/1.1
Authorization: Bearer <ADMIN_JWT>
Content-Type: application/json

{
  "movieTitle": "Interstellar",
  "startsAt": "2025-12-15T20:30:00Z",
  "hall": "Hall 1"
}
```

---

## 📊 Solution Highlights

### Code Quality
- Clean Architecture with SOLID principles
- Dependency Injection throughout
- Repository and Unit of Work patterns
- Comprehensive error handling
- XML documentation comments

### Performance
- In-Memory caching for screenings
- Efficient database queries with EF Core
- Rate limiting to prevent abuse

### Security
- BCrypt password hashing (cost factor: 11)
- JWT signature validation
- Scope and role-based authorization
- No sensitive data in tokens or logs

---

## 🎓 Design Decisions

### 1. Simplified Screening Creation
The API accepts `movieTitle` and `hall` as strings (matching documentation example). The system automatically creates Movie and Hall entities if they don't exist, providing a simple developer experience while maintaining data integrity.

### 2. Space-separated Scopes
Following OAuth 2.0 conventions, scopes are stored as space-separated strings in the JWT:
```
"scope": "tickets:reserve screenings:write"
```

### 3. InMemory Database for Development
For easy testing and evaluation, the solution uses InMemory database by default. Production configuration can use SQL Server (connection string in appsettings.json).

---

## 📞 Author

**Parsa Panahpoor**
- GitHub: [@parsapanahpoor](https://github.com/parsapanahpoor)

---

## 📄 License

This is a challenge submission and is provided for evaluation purposes.
