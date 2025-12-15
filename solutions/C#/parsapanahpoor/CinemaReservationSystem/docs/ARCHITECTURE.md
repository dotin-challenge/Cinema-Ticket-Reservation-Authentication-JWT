# Cinema Reservation System - Architecture

## System Architecture Diagram

```
┌─────────────────────────────────────────────────────────────────────┐
│                           Client Layer                              │
│  (Postman, Browser, Mobile App, Third-party Services)               │
└──────────────────────────────┬──────────────────────────────────────┘
                               │ HTTPS
                               ↓
┌─────────────────────────────────────────────────────────────────────┐
│                      API Layer (ASP.NET Core)                       │
│  ┌────────────────────────────────────────────────────────────┐    │
│  │  Controllers                                                │    │
│  │  • AuthController (Login, Register, Refresh)               │    │
│  │  • ScreeningsController (CRUD)                             │    │
│  │  • TicketsController (Reserve, My Reservations)            │    │
│  └────────────────────────────────────────────────────────────┘    │
│  ┌────────────────────────────────────────────────────────────┐    │
│  │  Middleware Pipeline                                        │    │
│  │  1. Request Logging                                         │    │
│  │  2. Exception Handling                                      │    │
│  │  3. Rate Limiting (IP-based)                                │    │
│  │  4. JWT Authentication                                      │    │
│  │  5. Authorization (Role + Scope)                            │    │
│  │  6. CORS                                                    │    │
│  └────────────────────────────────────────────────────────────┘    │
└──────────────────────────────┬──────────────────────────────────────┘
                               │
                               ↓
┌─────────────────────────────────────────────────────────────────────┐
│                     Application Layer                               │
│  ┌────────────────────────────────────────────────────────────┐    │
│  │  Services (Business Logic)                                  │    │
│  │  • AuthService (Login, Register, Token Management)          │    │
│  │  • ShowService (Screening Management)                       │    │
│  │  • CachedShowService (Performance Optimization)             │    │
│  │  • ReservationService (Ticket Booking)                      │    │
│  │  • RefreshTokenService (Token Rotation)                     │    │
│  └────────────────────────────────────────────────────────────┘    │
│  ┌────────────────────────────────────────────────────────────┐    │
│  │  DTOs & Validators                                          │    │
│  │  • Request/Response Models                                  │    │
│  │  • FluentValidation Rules                                   │    │
│  └────────────────────────────────────────────────────────────┘    │
└──────────────────────────────┬──────────────────────────────────────┘
                               │
                               ↓
┌─────────────────────────────────────────────────────────────────────┐
│                       Domain Layer                                  │
│  ┌────────────────────────────────────────────────────────────┐    │
│  │  Entities                                                   │    │
│  │  • User (Identity + Role)                                   │    │
│  │  • Role (Admin, User)                                       │    │
│  │  • Scope (tickets:reserve, screenings:write)                │    │
│  │  • Movie, Hall, Show, Seat, Reservation                     │    │
│  │  • RefreshToken                                             │    │
│  └────────────────────────────────────────────────────────────┘    │
│  ┌────────────────────────────────────────────────────────────┐    │
│  │  Repository Interfaces                                      │    │
│  │  • IUserRepository, IShowRepository, etc.                   │    │
│  │  • IUnitOfWork                                              │    │
│  └────────────────────────────────────────────────────────────┘    │
└──────────────────────────────┬──────────────────────────────────────┘
                               │
                               ↓
┌─────────────────────────────────────────────────────────────────────┐
│                    Infrastructure Layer                             │
│  ┌────────────────────────────────────────────────────────────┐    │
│  │  Repositories (Data Access)                                 │    │
│  │  • UserRepository, ShowRepository, etc.                     │    │
│  │  • UnitOfWork Implementation                                │    │
│  └────────────────────────────────────────────────────────────┘    │
│  ┌────────────────────────────────────────────────────────────┐    │
│  │  External Services                                          │    │
│  │  • JwtService (Token Generation & Validation)               │    │
│  │  • BcryptPasswordHasher (Password Security)                 │    │
│  └────────────────────────────────────────────────────────────┘    │
│  ┌────────────────────────────────────────────────────────────┐    │
│  │  Data Context                                               │    │
│  │  • ApplicationDbContext (EF Core)                           │    │
│  │  • DataSeeder (Initial Data)                                │    │
│  └────────────────────────────────────────────────────────────┘    │
└──────────────────────────────┬──────────────────────────────────────┘
                               │
                               ↓
┌─────────────────────────────────────────────────────────────────────┐
│                      Data Storage Layer                             │
│  ┌────────────────────────────────────────────────────────────┐    │
│  │  InMemory Database (Development)                            │    │
│  │  SQL Server (Production)                                    │    │
│  └────────────────────────────────────────────────────────────┘    │
└─────────────────────────────────────────────────────────────────────┘
```

## Authentication Flow

```
┌──────┐        ┌──────────┐       ┌─────────┐       ┌──────────┐
│Client│        │   API    │       │  Auth   │       │ Database │
│      │        │Controller│       │ Service │       │          │
└──┬───┘        └────┬─────┘       └────┬────┘       └────┬─────┘
   │                 │                   │                 │
   │  POST /login    │                   │                 │
   │────────────────>│                   │                 │
   │                 │ ValidateUser()    │                 │
   │                 │──────────────────>│                 │
   │                 │                   │  Query User     │
   │                 │                   │────────────────>│
   │                 │                   │  User Data      │
   │                 │                   │<────────────────│
   │                 │                   │                 │
   │                 │                   │ Verify Password │
   │                 │                   │ (BCrypt)        │
   │                 │                   │                 │
   │                 │                   │ Generate JWT    │
   │                 │                   │ (sub,role,scope)│
   │                 │                   │                 │
   │                 │  AuthResponse     │                 │
   │                 │<──────────────────│                 │
   │  200 OK + JWT   │                   │                 │
   │<────────────────│                   │                 │
```

## Authorization Flow

```
┌──────┐      ┌──────────┐     ┌────────────┐     ┌──────────┐
│Client│      │   API    │     │    JWT     │     │  Policy  │
│      │      │Controller│     │ Middleware │     │ Handler  │
└──┬───┘      └────┬─────┘     └─────┬──────┘     └────┬─────┘
   │               │                  │                 │
   │ POST /tickets │                  │                 │
   │ + JWT Token   │                  │                 │
   │──────────────>│                  │                 │
   │               │ Validate Token   │                 │
   │               │─────────────────>│                 │
   │               │                  │ • Check Signature
   │               │                  │ • Check Expiry
   │               │                  │ • Check Issuer
   │               │                  │ • Check Audience
   │               │                  │                 │
   │               │ Valid Token      │                 │
   │               │<─────────────────│                 │
   │               │                  │                 │
   │               │ Check Authorization                │
   │               │────────────────────────────────────>│
   │               │                  │                 │
   │               │                  │ • Check Role
   │               │                  │ • Check Scope
   │               │                  │                 │
   │               │ Authorized       │                 │
   │               │<────────────────────────────────────│
   │               │                  │                 │
   │               │ Execute Action   │                 │
   │  200 OK       │                  │                 │
   │<──────────────│                  │                 │
```

## Technology Stack

### API Layer
- ASP.NET Core 8.0
- Swagger/OpenAPI
- Serilog (Structured Logging)
- AspNetCoreRateLimit

### Application Layer
- FluentValidation
- AutoMapper (if needed)

### Domain Layer
- Clean Domain Models
- Repository Pattern
- Unit of Work Pattern

### Infrastructure Layer
- Entity Framework Core
- JWT Bearer Authentication
- BCrypt.Net-Next

### Testing
- xUnit
- FluentAssertions
- WebApplicationFactory (Integration Tests)

## Security Layers

```
┌─────────────────────────────────────────────────────────┐
│ Layer 1: Rate Limiting (Prevent Brute Force)            │
├─────────────────────────────────────────────────────────┤
│ Layer 2: Input Validation (FluentValidation)            │
├─────────────────────────────────────────────────────────┤
│ Layer 3: JWT Validation (Signature, Expiry, Iss, Aud)   │
├─────────────────────────────────────────────────────────┤
│ Layer 4: Authorization (Role + Scope)                   │
├─────────────────────────────────────────────────────────┤
│ Layer 5: BCrypt Password Hashing                        │
├─────────────────────────────────────────────────────────┤
│ Layer 6: Exception Handling (No Info Leakage)           │
└─────────────────────────────────────────────────────────┘
```

## Performance Optimizations

- **Memory Caching**: Frequently accessed screenings cached for 5 minutes
- **Async/Await**: All I/O operations are asynchronous
- **InMemory Database**: Fast testing and development
- **Connection Pooling**: EF Core default configuration
- **Rate Limiting**: Prevent API abuse

## Deployment Options

1. **Azure App Service** + Azure SQL Database
2. **Docker Container** (Dockerfile provided)
3. **Kubernetes** (can be containerized)
4. **IIS** (traditional hosting)
