# Changelog

All notable changes to this project will be documented in this file.

The format is based on [Keep a Changelog](https://keepachangelog.com/en/1.0.0/),
and this project adheres to [Semantic Versioning](https://semver.org/spec/v2.0.0.html).

## [1.0.0] - 2024-12-14

### Added
- Initial release of Cinema Reservation System
- JWT Authentication with Access Token and Refresh Token
- User Registration and Login
- Role-based and Scope-based Authorization
- Movie, Hall, Show, and Reservation management
- Admin-only Show creation
- Public Show viewing
- User Reservation management
- BCrypt password hashing
- FluentValidation for request validation
- Serilog structured logging
- Request/Response logging middleware
- Rate limiting with IP-based and endpoint-specific limits
- Health checks for database
- Memory caching for Shows
- UnitOfWork pattern
- Custom exception handling
- Result<T> pattern
- SQL Server migration support
- Swagger/OpenAPI documentation with JWT support

### Security
- BCrypt password hashing
- JWT token-based authentication
- Refresh token rotation
- Rate limiting
- CORS configuration
- Input validation

### Infrastructure
- Clean Architecture (Domain, Application, Infrastructure, API)
- Entity Framework Core with InMemory (Development) and SQL Server (Production)
- Repository pattern
- Dependency Injection

