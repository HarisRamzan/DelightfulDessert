# Quick Start Guide

Get the Delightful Dessert API up and running in 5 minutes!

## Prerequisites

- ? .NET 8 SDK installed
- ? SQL Server (or use Docker)

## Steps

### 1?? Clone and Navigate
```bash
git clone <repository-url>
cd DelightfulDessert
```

### 2?? Update Connection String (Optional)
Edit `src/DelightfulDessert.API/appsettings.json` if not using Docker:
```json
"ConnectionStrings": {
  "DefaultConnection": "Server=localhost;Database=DelightfulDessertDb;Integrated Security=true;TrustServerCertificate=True;"
}
```

### 3?? Option A: Run with Docker (Recommended)
```bash
docker-compose up -d
```
? API: http://localhost:5000  
? Swagger: http://localhost:5000/swagger

### 3?? Option B: Run Locally
```bash
# Restore packages
dotnet restore

# Apply migrations
cd src/DelightfulDessert.API
dotnet ef database update

# Run the application
dotnet run
```
? API: http://localhost:5000  
? Swagger: http://localhost:5001/swagger

### 4?? Test the API

**Login as Admin:**
```bash
curl -X POST http://localhost:5000/api/auth/login \
  -H "Content-Type: application/json" \
  -d '{
    "email": "admin@delightfuldessert.com",
    "password": "Admin@123"
  }'
```

**Get Products:**
```bash
curl http://localhost:5000/api/products
```

### 5?? Explore Swagger UI
Open http://localhost:5000/swagger in your browser to:
- View all endpoints
- Test API calls interactively
- See request/response examples

## Default Credentials

**Admin:**
- Email: `admin@delightfuldessert.com`
- Password: `Admin@123`

**User:**
- Email: `john@example.com`
- Password: `User@123`

## Troubleshooting

**Port Already in Use?**
```bash
# Stop Docker containers
docker-compose down

# Or change port in docker-compose.yml
ports:
  - "5001:80"  # Change 5000 to 5001
```

**Database Connection Error?**
- Ensure SQL Server is running
- Check connection string in appsettings.json
- Wait 30 seconds for SQL Server container to start

**Migrations Not Applied?**
```bash
cd src/DelightfulDessert.API
dotnet ef database update --verbose
```

## Next Steps

1. ?? Read [API_TESTING_GUIDE.md](./API_TESTING_GUIDE.md) for detailed endpoint documentation
2. ??? Read [README.md](./README.md) for architecture and full documentation
3. ?? Try the sample requests in the testing guide
4. ?? Build your frontend application

## Quick Commands Reference

```bash
# Start with Docker
docker-compose up -d

# Stop Docker
docker-compose down

# View logs
docker-compose logs -f api

# Run locally
dotnet run --project src/DelightfulDessert.API

# Run tests
dotnet test

# Add migration
dotnet ef migrations add MigrationName --project src/DelightfulDessert.Infrastructure

# Update database
dotnet ef database update --project src/DelightfulDessert.API
```

## ?? You're Ready!

The API is now running with:
- ? Sample data seeded
- ? Admin and user accounts
- ? 5 sample products
- ? 4 categories with subcategories
- ? JWT authentication configured
- ? Swagger documentation available

Happy coding! ??
