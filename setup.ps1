# Development Environment Setup Script
# Run this script to set up your development environment

Write-Host "?? Setting up Delightful Dessert E-Commerce API..." -ForegroundColor Green
Write-Host ""

# Check .NET SDK
Write-Host "? Checking .NET SDK..." -ForegroundColor Yellow
try {
    $dotnetVersion = dotnet --version
    Write-Host "  .NET SDK version: $dotnetVersion" -ForegroundColor Green
} catch {
    Write-Host "  ? .NET SDK not found. Please install .NET 8 SDK from https://dotnet.microsoft.com/download" -ForegroundColor Red
    exit 1
}

# Check Docker (optional)
Write-Host ""
Write-Host "? Checking Docker..." -ForegroundColor Yellow
try {
    $dockerVersion = docker --version
    Write-Host "  Docker version: $dockerVersion" -ForegroundColor Green
    $hasDocker = $true
} catch {
    Write-Host "  ??  Docker not found (optional)" -ForegroundColor Yellow
    $hasDocker = $false
}

# Restore NuGet packages
Write-Host ""
Write-Host "? Restoring NuGet packages..." -ForegroundColor Yellow
dotnet restore
if ($LASTEXITCODE -ne 0) {
    Write-Host "  ? Failed to restore packages" -ForegroundColor Red
    exit 1
}
Write-Host "  ? Packages restored successfully" -ForegroundColor Green

# Check if EF Core tools are installed
Write-Host ""
Write-Host "? Checking EF Core tools..." -ForegroundColor Yellow
$efInstalled = dotnet tool list -g | Select-String "dotnet-ef"
if (-not $efInstalled) {
    Write-Host "  Installing EF Core tools..." -ForegroundColor Yellow
    dotnet tool install --global dotnet-ef
    Write-Host "  ? EF Core tools installed" -ForegroundColor Green
} else {
    Write-Host "  ? EF Core tools already installed" -ForegroundColor Green
}

# Ask user for setup preference
Write-Host ""
Write-Host "Choose setup method:" -ForegroundColor Cyan
Write-Host "1. Docker (Recommended - includes SQL Server)" -ForegroundColor White
Write-Host "2. Local (requires local SQL Server)" -ForegroundColor White
$choice = Read-Host "Enter choice (1 or 2)"

if ($choice -eq "1" -and $hasDocker) {
    Write-Host ""
    Write-Host "? Starting Docker containers..." -ForegroundColor Yellow
    docker-compose up -d
    
    if ($LASTEXITCODE -eq 0) {
        Write-Host "  ? Docker containers started successfully" -ForegroundColor Green
        Write-Host ""
        Write-Host "? Waiting for SQL Server to be ready (30 seconds)..." -ForegroundColor Yellow
        Start-Sleep -Seconds 30
        
        Write-Host ""
        Write-Host "? Setup completed successfully!" -ForegroundColor Green
        Write-Host ""
        Write-Host "?? API is running at: http://localhost:5000" -ForegroundColor Cyan
        Write-Host "?? Swagger UI: http://localhost:5000/swagger" -ForegroundColor Cyan
        Write-Host ""
        Write-Host "Default Credentials:" -ForegroundColor Yellow
        Write-Host "  Admin: admin@delightfuldessert.com / Admin@123" -ForegroundColor White
        Write-Host "  User: john@example.com / User@123" -ForegroundColor White
        Write-Host ""
        Write-Host "To stop: docker-compose down" -ForegroundColor Gray
    } else {
        Write-Host "  ? Failed to start Docker containers" -ForegroundColor Red
        exit 1
    }
} elseif ($choice -eq "2") {
    Write-Host ""
    Write-Host "? Setting up local database..." -ForegroundColor Yellow
    
    # Check connection string
    $appsettings = Get-Content "src/DelightfulDessert.API/appsettings.json" -Raw | ConvertFrom-Json
    $connString = $appsettings.ConnectionStrings.DefaultConnection
    Write-Host "  Connection String: $connString" -ForegroundColor Gray
    
    # Apply migrations
    Write-Host ""
    Write-Host "? Applying database migrations..." -ForegroundColor Yellow
    Set-Location "src/DelightfulDessert.API"
    dotnet ef database update
    
    if ($LASTEXITCODE -eq 0) {
        Write-Host "  ? Database migrations applied successfully" -ForegroundColor Green
        
        Write-Host ""
        Write-Host "? Starting API..." -ForegroundColor Yellow
        Write-Host ""
        Write-Host "? Setup completed!" -ForegroundColor Green
        Write-Host ""
        Write-Host "To start the API, run:" -ForegroundColor Cyan
        Write-Host "  cd src/DelightfulDessert.API" -ForegroundColor White
        Write-Host "  dotnet run" -ForegroundColor White
        Write-Host ""
        Write-Host "Then access:" -ForegroundColor Yellow
        Write-Host "  ?? API: http://localhost:5000" -ForegroundColor White
        Write-Host "  ?? Swagger: http://localhost:5000/swagger" -ForegroundColor White
        Write-Host ""
        Write-Host "Default Credentials:" -ForegroundColor Yellow
        Write-Host "  Admin: admin@delightfuldessert.com / Admin@123" -ForegroundColor White
        Write-Host "  User: john@example.com / User@123" -ForegroundColor White
    } else {
        Write-Host "  ? Failed to apply migrations" -ForegroundColor Red
        Write-Host "  Please check your SQL Server connection and try again" -ForegroundColor Red
        exit 1
    }
} else {
    Write-Host "  ? Invalid choice or Docker not available" -ForegroundColor Red
    exit 1
}

Write-Host ""
Write-Host "?? Next steps:" -ForegroundColor Cyan
Write-Host "  1. Read README.md for detailed documentation" -ForegroundColor White
Write-Host "  2. Check API_TESTING_GUIDE.md for API examples" -ForegroundColor White
Write-Host "  3. Explore Swagger UI for interactive testing" -ForegroundColor White
Write-Host ""
