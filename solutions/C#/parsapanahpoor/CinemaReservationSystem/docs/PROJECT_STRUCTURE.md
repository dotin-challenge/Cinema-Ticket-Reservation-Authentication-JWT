# Project Structure

This document describes the organization and structure of the Cinema Reservation System project.

## Root Directory

The root directory contains only essential files:

- `README.md` - Main project documentation
- `CinemaReservationSystem.sln` - Visual Studio solution file
- `.editorconfig` - Code style configuration
- `.gitignore` - Git ignore rules

## Project Folders

### Core Projects (Clean Architecture)

```
CinemaReservationSystem.Domain/
├── Common/              # BaseEntity, IRepository, IUnitOfWork
├── Entities/            # Domain entities (User, Role, Show, etc.)
├── Enums/               # Domain enums (ReservationStatus)
├── Exceptions/          # Custom exceptions
└── Repositories/        # Repository interfaces

CinemaReservationSystem.Application/
├── Common/              # Result<T> pattern
├── DTOs/                # Data Transfer Objects
│   ├── Auth/
│   ├── Reservation/
│   └── Show/
├── Interfaces/          # Service interfaces
├── Services/            # Business logic services
└── Validators/          # FluentValidation validators

CinemaReservationSystem.Infrastructure/
├── Data/                # DbContext, DataSeeder, Migrations
├── Repositories/        # Repository implementations
└── Services/            # Infrastructure services (JWT, PasswordHasher)

CinemaReservationSystem.API/
├── Controllers/         # API controllers
├── Middleware/          # Custom middleware
├── Properties/          # Launch settings
└── Program.cs           # Application entry point
```

### Test Projects

```
CinemaReservationSystem.UnitTests/
└── Services/            # Unit tests for services

CinemaReservationSystem.IntegrationTests/
├── Controllers/         # Integration tests for controllers
└── Helpers/             # Test helpers (WebApplicationFactory)
```

## Supporting Directories

### `docs/`
Contains all project documentation:
- `CHANGELOG.md` - Version history
- `CONTRIBUTING.md` - Contribution guidelines
- `README.md` - Documentation index
- `CinemaReservationSystem.postman_collection.json` - Postman API collection
- `TODO_STATUS*.md` - Task tracking files

### `docker/`
Contains Docker-related files:
- `Dockerfile` - Docker image definition
- `docker-compose.yml` - Multi-container setup
- `.dockerignore` - Docker build exclusions
- `README.md` - Docker usage guide

### `scripts/`
Contains setup and utility scripts:
- `setup.ps1` - Windows setup script
- `setup.sh` - Linux/Mac setup script
- `README.md` - Scripts usage guide

## File Organization Principles

1. **Separation of Concerns**: Each layer has a clear responsibility
2. **Feature-Based Grouping**: Related files are grouped together (DTOs by feature)
3. **Documentation Centralization**: All docs in `docs/` folder
4. **Infrastructure Isolation**: Docker and scripts in separate folders
5. **Clean Root**: Only essential files in root directory

## Naming Conventions

- **Projects**: `CinemaReservationSystem.{Layer}`
- **Folders**: PascalCase (e.g., `Controllers`, `Services`)
- **Files**: PascalCase for classes, camelCase for configs
- **Namespaces**: Match folder structure

