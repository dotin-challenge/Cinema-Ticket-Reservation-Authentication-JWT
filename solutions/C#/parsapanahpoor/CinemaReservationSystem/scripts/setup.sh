#!/bin/bash

# Cinema Reservation System Setup Script for Linux/Mac

SCRIPT_DIR="$( cd "$( dirname "${BASH_SOURCE[0]}" )" && pwd )"
ROOT_DIR="$( cd "$SCRIPT_DIR/.." && pwd )"

cd "$ROOT_DIR"

echo "Setting up Cinema Reservation System..."

# Check if .NET SDK is installed
echo "Checking .NET SDK..."
if ! command -v dotnet &> /dev/null; then
    echo "Error: .NET SDK is not installed. Please install .NET 8.0 SDK."
    exit 1
fi

DOTNET_VERSION=$(dotnet --version)
echo ".NET SDK version: $DOTNET_VERSION"

# Restore packages
echo "Restoring NuGet packages..."
dotnet restore
if [ $? -ne 0 ]; then
    echo "Error: Failed to restore packages."
    exit 1
fi

# Build solution
echo "Building solution..."
dotnet build CinemaReservationSystem.sln
if [ $? -ne 0 ]; then
    echo "Error: Build failed."
    exit 1
fi

# Create logs directory
echo "Creating logs directory..."
mkdir -p CinemaReservationSystem.API/logs

echo "Setup completed successfully!"
echo "To run the API, use: dotnet run --project CinemaReservationSystem.API"

