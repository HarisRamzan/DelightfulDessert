# Production Deployment Guide

This guide covers deploying the Delightful Dessert API to production environments.

## ?? Pre-Deployment Checklist

### Security
- [ ] Change JWT Key to a strong, randomly generated secret (min 32 characters)
- [ ] Update Stripe API keys to production keys
- [ ] Configure Google OAuth production credentials
- [ ] Set strong database password
- [ ] Enable HTTPS/TLS
- [ ] Configure CORS for production frontend URLs
- [ ] Review and update appsettings.Production.json
- [ ] Never commit secrets to version control

### Configuration
- [ ] Update connection strings
- [ ] Configure logging levels
- [ ] Set up file storage (local or cloud)
- [ ] Configure email service (if implemented)
- [ ] Set up monitoring and health checks

### Database
- [ ] Backup existing data
- [ ] Plan migration strategy
- [ ] Test migrations on staging
- [ ] Configure automated backups

### Performance
- [ ] Enable response compression
- [ ] Configure caching (Redis recommended)
- [ ] Set up CDN for static files
- [ ] Review and optimize database indexes

---

## ?? Deployment Options

### Option 1: Docker Deployment (Recommended)

#### 1. Build Production Image
```bash
docker build -t delightfuldessert-api:latest -f src/DelightfulDessert.API/Dockerfile .
```

#### 2. Run with Docker Compose
Create `docker-compose.production.yml`:

```yaml
version: '3.8'

services:
  sqlserver:
    image: mcr.microsoft.com/mssql/server:2022-latest
    container_name: delightful-dessert-sqlserver-prod
    environment:
      SA_PASSWORD: ${DB_SA_PASSWORD}
      ACCEPT_EULA: "Y"
    ports:
      - "1433:1433"
    volumes:
      - sqlserver-data-prod:/var/opt/mssql
    networks:
      - delightful-dessert-network
    restart: unless-stopped

  api:
    image: delightfuldessert-api:latest
    container_name: delightful-dessert-api-prod
    environment:
      ASPNETCORE_ENVIRONMENT: Production
      ASPNETCORE_URLS: http://+:80
      ConnectionStrings__DefaultConnection: ${CONNECTION_STRING}
      Jwt__Key: ${JWT_KEY}
      Jwt__Issuer: ${JWT_ISSUER}
      Jwt__Audience: ${JWT_AUDIENCE}
      Authentication__Google__ClientId: ${GOOGLE_CLIENT_ID}
      Stripe__PublishableKey: ${STRIPE_PUBLISHABLE_KEY}
      Stripe__SecretKey: ${STRIPE_SECRET_KEY}
    ports:
      - "80:80"
    depends_on:
      - sqlserver
    networks:
      - delightful-dessert-network
    volumes:
      - api-uploads-prod:/app/wwwroot/uploads
    restart: unless-stopped

volumes:
  sqlserver-data-prod:
  api-uploads-prod:

networks:
  delightful-dessert-network:
    driver: bridge
```

#### 3. Create Environment File
Create `.env` file (DO NOT commit this file):

```env
DB_SA_PASSWORD=YourProductionPassword!2024
CONNECTION_STRING=Server=sqlserver;Database=DelightfulDessertDb;User Id=sa;Password=YourProductionPassword!2024;TrustServerCertificate=True;
JWT_KEY=YourSuperSecureJWTKeyMustBeAtLeast32CharactersLongForProduction!
JWT_ISSUER=DelightfulDessertAPI
JWT_AUDIENCE=DelightfulDessertClient
GOOGLE_CLIENT_ID=your-production-google-client-id.apps.googleusercontent.com
STRIPE_PUBLISHABLE_KEY=pk_live_your_live_publishable_key
STRIPE_SECRET_KEY=sk_live_your_live_secret_key
```

#### 4. Start Production Services
```bash
docker-compose -f docker-compose.production.yml --env-file .env up -d
```

---

### Option 2: Azure App Service Deployment

#### 1. Create Azure Resources
```bash
# Login to Azure
az login

# Create resource group
az group create --name delightful-dessert-rg --location eastus

# Create SQL Server
az sql server create \
  --name delightful-dessert-sql \
  --resource-group delightful-dessert-rg \
  --location eastus \
  --admin-user sqladmin \
  --admin-password YourSecurePassword123!

# Create SQL Database
az sql db create \
  --resource-group delightful-dessert-rg \
  --server delightful-dessert-sql \
  --name DelightfulDessertDb \
  --service-objective S0

# Create App Service Plan
az appservice plan create \
  --name delightful-dessert-plan \
  --resource-group delightful-dessert-rg \
  --sku B1 \
  --is-linux

# Create Web App
az webapp create \
  --resource-group delightful-dessert-rg \
  --plan delightful-dessert-plan \
  --name delightful-dessert-api \
  --runtime "DOTNETCORE:8.0"
```

#### 2. Configure Application Settings
```bash
az webapp config appsettings set \
  --resource-group delightful-dessert-rg \
  --name delightful-dessert-api \
  --settings \
    ConnectionStrings__DefaultConnection="Server=tcp:delightful-dessert-sql.database.windows.net,1433;Database=DelightfulDessertDb;User ID=sqladmin;Password=YourSecurePassword123!;Encrypt=True;TrustServerCertificate=False;" \
    Jwt__Key="YourSuperSecureJWTKeyHere" \
    Jwt__Issuer="DelightfulDessertAPI" \
    Jwt__Audience="DelightfulDessertClient" \
    Authentication__Google__ClientId="your-google-client-id" \
    Stripe__PublishableKey="pk_live_your_key" \
    Stripe__SecretKey="sk_live_your_key"
```

#### 3. Deploy Application
```bash
# Publish application
dotnet publish src/DelightfulDessert.API/DelightfulDessert.API.csproj -c Release -o ./publish

# Create deployment package
cd publish
zip -r ../deploy.zip .

# Deploy to Azure
az webapp deployment source config-zip \
  --resource-group delightful-dessert-rg \
  --name delightful-dessert-api \
  --src ../deploy.zip
```

#### 4. Configure Custom Domain and SSL
```bash
# Add custom domain
az webapp config hostname add \
  --webapp-name delightful-dessert-api \
  --resource-group delightful-dessert-rg \
  --hostname api.yourdomain.com

# Enable HTTPS
az webapp update \
  --name delightful-dessert-api \
  --resource-group delightful-dessert-rg \
  --https-only true
```

---

### Option 3: AWS Elastic Beanstalk

#### 1. Install EB CLI
```bash
pip install awsebcli
```

#### 2. Initialize Elastic Beanstalk
```bash
eb init -p "64bit Amazon Linux 2 v2.5.0 running .NET Core" -r us-east-1 delightful-dessert-api
```

#### 3. Create Environment
```bash
eb create delightful-dessert-prod --database
```

#### 4. Set Environment Variables
```bash
eb setenv \
  ConnectionStrings__DefaultConnection="your-connection-string" \
  Jwt__Key="your-jwt-key" \
  Jwt__Issuer="DelightfulDessertAPI" \
  Jwt__Audience="DelightfulDessertClient"
```

#### 5. Deploy
```bash
dotnet publish -c Release -o ./publish
cd publish
zip -r ../deploy.zip .
eb deploy
```

---

### Option 4: Traditional IIS Deployment

#### 1. Publish Application
```bash
dotnet publish src/DelightfulDessert.API/DelightfulDessert.API.csproj -c Release -o C:\inetpub\delightful-dessert-api
```

#### 2. Configure IIS
1. Open IIS Manager
2. Create new Application Pool:
   - Name: DelightfulDessertPool
   - .NET CLR Version: No Managed Code
3. Create new Website:
   - Site name: DelightfulDessertAPI
   - Application pool: DelightfulDessertPool
   - Physical path: C:\inetpub\delightful-dessert-api
   - Binding: http, port 80

#### 3. Install ASP.NET Core Hosting Bundle
Download and install from: https://dotnet.microsoft.com/download/dotnet/8.0

#### 4. Configure web.config
Already generated by publish, but verify:
```xml
<?xml version="1.0" encoding="utf-8"?>
<configuration>
  <location path="." inheritInChildApplications="false">
    <system.webServer>
      <handlers>
        <add name="aspNetCore" path="*" verb="*" modules="AspNetCoreModuleV2" resourceType="Unspecified" />
      </handlers>
      <aspNetCore processPath="dotnet" arguments=".\DelightfulDessert.API.dll" stdoutLogEnabled="false" stdoutLogFile=".\logs\stdout" hostingModel="inprocess" />
    </system.webServer>
  </location>
</configuration>
```

---

## ?? Security Hardening

### 1. HTTPS Configuration
Update `Program.cs` for production:
```csharp
if (!app.Environment.IsDevelopment())
{
    app.UseHsts();
    app.UseHttpsRedirection();
}
```

### 2. CORS Configuration
Update `appsettings.Production.json`:
```json
{
  "Cors": {
    "Origins": [
      "https://yourdomain.com",
      "https://www.yourdomain.com"
    ]
  }
}
```

### 3. Rate Limiting
Install package:
```bash
dotnet add package AspNetCoreRateLimit
```

Configure in `Program.cs`:
```csharp
builder.Services.AddMemoryCache();
builder.Services.Configure<IpRateLimitOptions>(builder.Configuration.GetSection("IpRateLimiting"));
builder.Services.AddInMemoryRateLimiting();
builder.Services.AddSingleton<IRateLimitConfiguration, RateLimitConfiguration>();

// In middleware
app.UseIpRateLimiting();
```

### 4. API Key Authentication (Optional)
For additional security on admin endpoints.

---

## ?? Monitoring and Logging

### Application Insights (Azure)
```bash
dotnet add package Microsoft.ApplicationInsights.AspNetCore
```

In `Program.cs`:
```csharp
builder.Services.AddApplicationInsightsTelemetry();
```

### Serilog Configuration for Production
Update `appsettings.Production.json`:
```json
{
  "Serilog": {
    "MinimumLevel": {
      "Default": "Warning",
      "Override": {
        "Microsoft": "Warning",
        "System": "Warning"
      }
    },
    "WriteTo": [
      {
        "Name": "File",
        "Args": {
          "path": "/var/log/delightfuldessert/log-.txt",
          "rollingInterval": "Day",
          "retainedFileCountLimit": 30
        }
      }
    ]
  }
}
```

### Health Checks
Already configured in the API. Access at: `/health`

---

## ?? Database Migrations in Production

### Option 1: During Deployment (Automatic)
Already configured in `Program.cs`:
```csharp
await context.Database.MigrateAsync();
```

### Option 2: Manual Migration (Safer)
```bash
# Generate SQL script
dotnet ef migrations script --output migration.sql --idempotent --project src/DelightfulDessert.API

# Review the script
# Apply manually to production database
```

---

## ?? Performance Optimization

### 1. Enable Response Compression
Already configured with GZip compression.

### 2. Database Connection Pooling
Connection pooling is enabled by default in EF Core.

### 3. Caching
Consider adding Redis:
```bash
dotnet add package Microsoft.Extensions.Caching.StackExchangeRedis
```

### 4. Static File Optimization
Configure in `Program.cs`:
```csharp
app.UseStaticFiles(new StaticFileOptions
{
    OnPrepareResponse = ctx =>
    {
        ctx.Context.Response.Headers.Append("Cache-Control", "public,max-age=31536000");
    }
});
```

---

## ?? Post-Deployment Verification

### 1. Health Check
```bash
curl https://api.yourdomain.com/health
```

### 2. API Functionality
```bash
curl https://api.yourdomain.com/api/products
```

### 3. Authentication
```bash
curl -X POST https://api.yourdomain.com/api/auth/login \
  -H "Content-Type: application/json" \
  -d '{"email":"admin@delightfuldessert.com","password":"Admin@123"}'
```

### 4. Swagger Documentation
Visit: `https://api.yourdomain.com/swagger`

---

## ?? Rollback Strategy

### Docker
```bash
# Stop current containers
docker-compose down

# Rollback to previous image
docker tag delightfuldessert-api:latest delightfuldessert-api:backup
docker pull delightfuldessert-api:previous-version
docker tag delightfuldessert-api:previous-version delightfuldessert-api:latest

# Start containers
docker-compose up -d
```

### Database Rollback
```bash
# Revert to previous migration
dotnet ef database update PreviousMigrationName --project src/DelightfulDessert.API
```

---

## ?? Support and Troubleshooting

### Common Issues

**Issue: Database connection timeout**
- Check connection string
- Verify firewall rules
- Check SQL Server is running

**Issue: 502 Bad Gateway**
- Check application logs
- Verify .NET runtime is installed
- Check application pool status (IIS)

**Issue: CORS errors**
- Verify CORS origins in configuration
- Check request headers
- Ensure HTTPS/HTTP protocol matches

---

## ?? Deployment Checklist

- [ ] Update all configuration files
- [ ] Generate strong secrets
- [ ] Configure production database
- [ ] Set up SSL/TLS certificates
- [ ] Configure CORS for production URLs
- [ ] Update Stripe to live keys
- [ ] Test all API endpoints
- [ ] Verify authentication works
- [ ] Check file upload functionality
- [ ] Monitor logs for errors
- [ ] Set up automated backups
- [ ] Configure monitoring/alerts
- [ ] Document deployment process
- [ ] Create rollback plan
- [ ] Train operations team

---

**?? Congratulations!** Your API is now production-ready and deployed!
