# Docker Setup

This directory contains Docker-related files for the Cinema Reservation System.

## Files

- `Dockerfile`: Docker image definition for the API
- `docker-compose.yml`: Docker Compose configuration for running the entire stack (API, SQL Server, Redis)
- `.dockerignore`: Files to exclude from Docker build context

## Usage

### Build Docker Image

```bash
docker build -f docker/Dockerfile -t cinema-api .
```

### Run with Docker Compose

```bash
cd docker
docker-compose up -d
```

The API will be available at:
- HTTP: http://localhost:5000
- HTTPS: https://localhost:5001

### Services

- **api**: The Cinema Reservation System API
- **sqlserver**: SQL Server 2022 database
- **redis**: Redis cache (optional, for future use)

## Environment Variables

Update the environment variables in `docker-compose.yml` as needed:
- `ASPNETCORE_ENVIRONMENT`: Set to `Production` for production
- `ConnectionStrings__DefaultConnection`: SQL Server connection string
- `Jwt__SecretKey`: JWT secret key (change in production!)

