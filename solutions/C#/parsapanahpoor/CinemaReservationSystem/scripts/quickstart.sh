#!/bin/bash

# Cinema Reservation System - Quick Start Script
# This script builds, tests, and runs the application

set -e  # Exit on error

echo "🎬 Cinema Reservation System - Quick Start"
echo "=========================================="
echo ""

# Colors for output
RED='\033[0;31m'
GREEN='\033[0;32m'
YELLOW='\033[1;33m'
NC='\033[0m' # No Color

# Check if .NET SDK is installed
echo "📋 Checking prerequisites..."
if ! command -v dotnet &> /dev/null; then
    echo -e "${RED}❌ .NET SDK is not installed${NC}"
    echo "Please install .NET 8.0 SDK from: https://dotnet.microsoft.com/download"
    exit 1
fi

DOTNET_VERSION=$(dotnet --version)
echo -e "${GREEN}✅ .NET SDK version: $DOTNET_VERSION${NC}"
echo ""

# Navigate to solution directory
SCRIPT_DIR="$( cd "$( dirname "${BASH_SOURCE[0]}" )" && pwd )"
cd "$SCRIPT_DIR/.."

# Restore packages
echo "📦 Restoring NuGet packages..."
dotnet restore
if [ $? -ne 0 ]; then
    echo -e "${RED}❌ Failed to restore packages${NC}"
    exit 1
fi
echo -e "${GREEN}✅ Packages restored${NC}"
echo ""

# Build solution
echo "🔨 Building solution..."
dotnet build --no-restore
if [ $? -ne 0 ]; then
    echo -e "${RED}❌ Build failed${NC}"
    exit 1
fi
echo -e "${GREEN}✅ Build successful${NC}"
echo ""

# Run tests
echo "🧪 Running tests..."
dotnet test --no-build --verbosity quiet
if [ $? -ne 0 ]; then
    echo -e "${YELLOW}⚠️  Some tests failed${NC}"
else
    echo -e "${GREEN}✅ All tests passed${NC}"
fi
echo ""

# Run the API
echo "🚀 Starting API..."
echo -e "${YELLOW}API will be available at: https://localhost:7001${NC}"
echo -e "${YELLOW}Swagger UI: https://localhost:7001/swagger${NC}"
echo ""
echo "Press Ctrl+C to stop the server"
echo ""

cd CinemaReservationSystem.API
dotnet run --no-build
