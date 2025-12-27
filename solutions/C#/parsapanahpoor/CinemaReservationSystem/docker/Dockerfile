FROM mcr.microsoft.com/dotnet/aspnet:8.0 AS base
WORKDIR /app
EXPOSE 80
EXPOSE 443

FROM mcr.microsoft.com/dotnet/sdk:8.0 AS build
WORKDIR /src

# Copy csproj files and restore dependencies
COPY ["CinemaReservationSystem.API/CinemaReservationSystem.API.csproj", "CinemaReservationSystem.API/"]
COPY ["CinemaReservationSystem.Application/CinemaReservationSystem.API.csproj", "CinemaReservationSystem.Application/"]
COPY ["CinemaReservationSystem.Infrastructure/CinemaReservationSystem.Infrastructure.csproj", "CinemaReservationSystem.Infrastructure/"]
COPY ["CinemaReservationSystem.Domain/CinemaReservationSystem.Domain.csproj", "CinemaReservationSystem.Domain/"]

RUN dotnet restore "CinemaReservationSystem.API/CinemaReservationSystem.API.csproj"

# Copy everything else and build
COPY . .
WORKDIR "/src/CinemaReservationSystem.API"
RUN dotnet build "CinemaReservationSystem.API.csproj" -c Release -o /app/build

FROM build AS publish
RUN dotnet publish "CinemaReservationSystem.API.csproj" -c Release -o /app/publish /p:UseAppHost=false

FROM base AS final
WORKDIR /app
COPY --from=publish /app/publish .

# Create logs directory
RUN mkdir -p /app/logs

ENTRYPOINT ["dotnet", "CinemaReservationSystem.API.dll"]

