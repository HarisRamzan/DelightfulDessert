#!/bin/bash

# Development Environment Setup Script for Linux/Mac
# Run this script to set up your development environment

echo "?? Setting up Delightful Dessert E-Commerce API..."
echo ""

# Check .NET SDK
echo "? Checking .NET SDK..."
if ! command -v dotnet &> /dev/null; then
    echo "  ? .NET SDK not found. Please install .NET 8 SDK from https://dotnet.microsoft.com/download"
    exit 1
fi
DOTNET_VERSION=$(dotnet --version)
echo "  .NET SDK version: $DOTNET_VERSION"

# Check Docker (optional)
echo ""
echo "? Checking Docker..."
if command -v docker &> /dev/null; then
    DOCKER_VERSION=$(docker --version)
    echo "  Docker version: $DOCKER_VERSION"
    HAS_DOCKER=true
else
    echo "  ??  Docker not found (optional)"
    HAS_DOCKER=false
fi

# Restore NuGet packages
echo ""
echo "? Restoring NuGet packages..."
dotnet restore
if [ $? -ne 0 ]; then
    echo "  ? Failed to restore packages"
    exit 1
fi
echo "  ? Packages restored successfully"

# Check if EF Core tools are installed
echo ""
echo "? Checking EF Core tools..."
if ! dotnet tool list -g | grep -q "dotnet-ef"; then
    echo "  Installing EF Core tools..."
    dotnet tool install --global dotnet-ef
    echo "  ? EF Core tools installed"
else
    echo "  ? EF Core tools already installed"
fi

# Ask user for setup preference
echo ""
echo "Choose setup method:"
echo "1. Docker (Recommended - includes SQL Server)"
echo "2. Local (requires local SQL Server)"
read -p "Enter choice (1 or 2): " choice

if [ "$choice" == "1" ] && [ "$HAS_DOCKER" == true ]; then
    echo ""
    echo "? Starting Docker containers..."
    docker-compose up -d
    
    if [ $? -eq 0 ]; then
        echo "  ? Docker containers started successfully"
        echo ""
        echo "? Waiting for SQL Server to be ready (30 seconds)..."
        sleep 30
        
        echo ""
        echo "? Setup completed successfully!"
        echo ""
        echo "?? API is running at: http://localhost:5000"
        echo "?? Swagger UI: http://localhost:5000/swagger"
        echo ""
        echo "Default Credentials:"
        echo "  Admin: admin@delightfuldessert.com / Admin@123"
        echo "  User: john@example.com / User@123"
        echo ""
        echo "To stop: docker-compose down"
    else
        echo "  ? Failed to start Docker containers"
        exit 1
    fi
elif [ "$choice" == "2" ]; then
    echo ""
    echo "? Setting up local database..."
    
    # Apply migrations
    echo ""
    echo "? Applying database migrations..."
    cd src/DelightfulDessert.API
    dotnet ef database update
    
    if [ $? -eq 0 ]; then
        echo "  ? Database migrations applied successfully"
        
        echo ""
        echo "? Setup completed!"
        echo ""
        echo "To start the API, run:"
        echo "  cd src/DelightfulDessert.API"
        echo "  dotnet run"
        echo ""
        echo "Then access:"
        echo "  ?? API: http://localhost:5000"
        echo "  ?? Swagger: http://localhost:5000/swagger"
        echo ""
        echo "Default Credentials:"
        echo "  Admin: admin@delightfuldessert.com / Admin@123"
        echo "  User: john@example.com / User@123"
    else
        echo "  ? Failed to apply migrations"
        echo "  Please check your SQL Server connection and try again"
        exit 1
    fi
else
    echo "  ? Invalid choice or Docker not available"
    exit 1
fi

echo ""
echo "?? Next steps:"
echo "  1. Read README.md for detailed documentation"
echo "  2. Check API_TESTING_GUIDE.md for API examples"
echo "  3. Explore Swagger UI for interactive testing"
echo ""
