# Contributing to Cinema Reservation System

Thank you for your interest in contributing to this project!

## Getting Started

1. Clone the repository
2. Install .NET 8.0 SDK
3. Restore dependencies: `dotnet restore`
4. Build the solution: `dotnet build`
5. Run the API: `dotnet run --project CinemaReservationSystem.API`

## Development Guidelines

### Code Style
- Follow C# coding conventions
- Use meaningful variable and method names
- Add XML documentation comments for public APIs
- Keep methods focused and small

### Architecture
- Follow Clean Architecture principles
- Domain layer should not depend on other layers
- Application layer depends only on Domain
- Infrastructure implements Application interfaces
- API depends on Application and Infrastructure

### Testing
- Write unit tests for business logic
- Write integration tests for API endpoints
- Aim for high code coverage

### Pull Requests
1. Create a feature branch
2. Make your changes
3. Ensure all tests pass
4. Update documentation if needed
5. Submit a pull request with a clear description

## Project Structure

```
CinemaReservationSystem/
├── Domain/          # Entities, Interfaces, Enums
├── Application/     # Services, DTOs, Validators
├── Infrastructure/  # Repositories, Data Access, External Services
└── API/            # Controllers, Middleware, Configuration
```

## Questions?

Feel free to open an issue for any questions or suggestions.

