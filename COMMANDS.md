# Command Reference

Quick reference for common commands used in the Delightful Dessert project.

---

## ?? Getting Started

### Initial Setup
```bash
# Clone repository
git clone <repository-url>
cd DelightfulDessert

# Restore packages
dotnet restore

# Build solution
dotnet build
```

### Database Setup
```bash
# Install EF Core tools (if not installed)
dotnet tool install --global dotnet-ef

# Create migration
cd src/DelightfulDessert.API
dotnet ef migrations add InitialCreate --project ../DelightfulDessert.Infrastructure

# Apply migrations
dotnet ef database update

# Generate SQL script
dotnet ef migrations script --output migration.sql
```

### Run Application
```bash
# Run API
cd src/DelightfulDessert.API
dotnet run

# Run with watch (auto-reload)
dotnet watch run

# Run specific project
dotnet run --project src/DelightfulDessert.API
```

---

## ?? Docker Commands

### Basic Operations
```bash
# Build and start all services
docker-compose up -d

# Stop all services
docker-compose down

# Rebuild and start
docker-compose up -d --build

# View logs
docker-compose logs -f

# View API logs only
docker-compose logs -f api

# Stop and remove volumes
docker-compose down -v
```

### Docker Management
```bash
# List running containers
docker ps

# Stop specific container
docker stop delightful-dessert-api

# Start specific container
docker start delightful-dessert-api

# Remove container
docker rm delightful-dessert-api

# View container logs
docker logs delightful-dessert-api

# Execute command in container
docker exec -it delightful-dessert-api /bin/bash

# Build image manually
docker build -t delightful-dessert-api:latest -f src/DelightfulDessert.API/Dockerfile .

# Run image manually
docker run -p 5000:80 delightful-dessert-api:latest
```

---

## ?? Testing Commands

### Run Tests
```bash
# Run all tests
dotnet test

# Run tests with detailed output
dotnet test --verbosity normal

# Run tests in specific project
dotnet test tests/DelightfulDessert.Tests

# Run tests with coverage
dotnet test /p:CollectCoverage=true /p:CoverletOutputFormat=opencover

# Run specific test
dotnet test --filter "FullyQualifiedName~ProductValidatorTests"
```

---

## ?? Build & Publish Commands

### Build
```bash
# Build solution
dotnet build

# Build in Release mode
dotnet build -c Release

# Clean build artifacts
dotnet clean

# Restore, clean, and build
dotnet clean && dotnet restore && dotnet build
```

### Publish
```bash
# Publish for deployment
dotnet publish src/DelightfulDessert.API/DelightfulDessert.API.csproj -c Release -o ./publish

# Publish self-contained (includes runtime)
dotnet publish -c Release -r win-x64 --self-contained

# Publish for Linux
dotnet publish -c Release -r linux-x64

# Create deployment package
cd publish && zip -r ../deploy.zip .
```

---

## ??? Database Commands

### Migrations
```bash
# Add new migration
cd src/DelightfulDessert.API
dotnet ef migrations add MigrationName --project ../DelightfulDessert.Infrastructure

# Remove last migration
dotnet ef migrations remove --project ../DelightfulDessert.Infrastructure

# Update database to latest migration
dotnet ef database update

# Update to specific migration
dotnet ef database update PreviousMigrationName

# Drop database
dotnet ef database drop

# List all migrations
dotnet ef migrations list

# Generate idempotent SQL script
dotnet ef migrations script --idempotent --output migration.sql
```

### DbContext
```bash
# Scaffold DbContext from existing database
dotnet ef dbcontext scaffold "connection-string" Microsoft.EntityFrameworkCore.SqlServer -o Entities

# Generate DbContext info
dotnet ef dbcontext info

# List DbContexts
dotnet ef dbcontext list
```

---

## ?? Package Management

### NuGet Packages
```bash
# Add package to project
dotnet add src/DelightfulDessert.API package PackageName

# Remove package
dotnet remove src/DelightfulDessert.API package PackageName

# Update package
dotnet add src/DelightfulDessert.API package PackageName --version 1.2.3

# List packages in project
dotnet list src/DelightfulDessert.API package

# List outdated packages
dotnet list package --outdated

# Restore packages
dotnet restore
```

---

## ?? Inspection Commands

### Project Information
```bash
# List projects in solution
dotnet sln list

# Show SDK version
dotnet --version

# List installed SDKs
dotnet --list-sdks

# List installed runtimes
dotnet --list-runtimes

# Show project references
dotnet list src/DelightfulDessert.API reference
```

---

## ??? Development Tools

### Code Generation
```bash
# Create new controller
dotnet aspnet-codegenerator controller -name ProductsController -api -m Product -dc ApplicationDbContext --relativeFolderPath Controllers

# Create new Razor page
dotnet aspnet-codegenerator razorpage -name Index -m Product -dc ApplicationDbContext --relativeFolderPath Pages
```

### Solution Management
```bash
# Create new solution
dotnet new sln -n DelightfulDessert

# Add project to solution
dotnet sln add src/DelightfulDessert.API/DelightfulDessert.API.csproj

# Remove project from solution
dotnet sln remove src/DelightfulDessert.API/DelightfulDessert.API.csproj

# Create new project
dotnet new webapi -n DelightfulDessert.API -o src/DelightfulDessert.API
```

---

## ?? Certificate Management

### HTTPS Development Certificate
```bash
# Trust HTTPS certificate
dotnet dev-certs https --trust

# Clean certificates
dotnet dev-certs https --clean

# Generate certificate
dotnet dev-certs https

# Export certificate
dotnet dev-certs https -ep certificate.pfx -p YourPassword
```

---

## ?? Performance & Diagnostics

### Diagnostics
```bash
# List running .NET processes
dotnet-trace ps

# Collect trace
dotnet-trace collect --process-id <PID>

# Analyze performance
dotnet-counters ps
dotnet-counters monitor --process-id <PID>

# Memory dump
dotnet-dump collect --process-id <PID>

# GC diagnostics
dotnet-gcdump collect --process-id <PID>
```

---

## ?? API Testing

### cURL Commands
```bash
# Test health endpoint
curl http://localhost:5000/health

# Login
curl -X POST http://localhost:5000/api/auth/login \
  -H "Content-Type: application/json" \
  -d '{"email":"admin@delightfuldessert.com","password":"Admin@123"}'

# Get products (with token)
curl -H "Authorization: Bearer YOUR_TOKEN" \
  http://localhost:5000/api/products

# Create product (Admin)
curl -X POST http://localhost:5000/api/products \
  -H "Authorization: Bearer YOUR_ADMIN_TOKEN" \
  -H "Content-Type: application/json" \
  -d '{"name":"New Product","description":"Description","price":29.99,"sku":"PROD-001","stock":10,"categoryId":1}'
```

### Using PowerShell
```powershell
# Test API
Invoke-RestMethod -Uri "http://localhost:5000/api/products" -Method Get

# Login
$body = @{
    email = "admin@delightfuldessert.com"
    password = "Admin@123"
} | ConvertTo-Json

$response = Invoke-RestMethod -Uri "http://localhost:5000/api/auth/login" `
    -Method Post `
    -Body $body `
    -ContentType "application/json"

$token = $response.data.token

# Use token
$headers = @{
    Authorization = "Bearer $token"
}

Invoke-RestMethod -Uri "http://localhost:5000/api/products" `
    -Method Get `
    -Headers $headers
```

---

## ?? Troubleshooting Commands

### Common Issues
```bash
# Clear NuGet cache
dotnet nuget locals all --clear

# Repair .NET installation
dotnet --info

# Check for broken projects
dotnet build --no-incremental

# Force package restore
dotnet restore --force

# Verbose build output
dotnet build --verbosity detailed

# Check port usage
netstat -ano | findstr :5000

# Kill process on port (Windows)
taskkill /F /PID <process-id>

# Kill process on port (Linux/Mac)
lsof -ti:5000 | xargs kill -9
```

---

## ?? Git Commands

### Version Control
```bash
# Initialize repository
git init

# Add all files
git add .

# Commit changes
git commit -m "Initial commit"

# Create .gitignore
echo "bin/" >> .gitignore
echo "obj/" >> .gitignore

# Check status
git status

# View diff
git diff

# Create branch
git checkout -b feature/new-feature

# Push to remote
git push origin main
```

---

## ?? Shortcuts & Aliases

### PowerShell Aliases (Add to $PROFILE)
```powershell
function drun { dotnet run --project src/DelightfulDessert.API }
function dbuild { dotnet build }
function dtest { dotnet test }
function dwatch { dotnet watch run --project src/DelightfulDessert.API }
function dmigrate { dotnet ef database update --project src/DelightfulDessert.API }
function dcup { docker-compose up -d }
function dcdown { docker-compose down }
function dclogs { docker-compose logs -f api }
```

### Bash Aliases (Add to ~/.bashrc or ~/.zshrc)
```bash
alias drun='dotnet run --project src/DelightfulDessert.API'
alias dbuild='dotnet build'
alias dtest='dotnet test'
alias dwatch='dotnet watch run --project src/DelightfulDessert.API'
alias dmigrate='dotnet ef database update --project src/DelightfulDessert.API'
alias dcup='docker-compose up -d'
alias dcdown='docker-compose down'
alias dclogs='docker-compose logs -f api'
```

---

## ?? Additional Resources

- [.NET CLI Documentation](https://docs.microsoft.com/en-us/dotnet/core/tools/)
- [Docker CLI Documentation](https://docs.docker.com/engine/reference/commandline/cli/)
- [EF Core Tools](https://docs.microsoft.com/en-us/ef/core/cli/dotnet)
- [Git Documentation](https://git-scm.com/doc)

---

**Quick Tip**: Run `dotnet --help` or `docker --help` for more command options!
