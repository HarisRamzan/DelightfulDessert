# Delightful Dessert - E-Commerce Backend API

A production-ready e-commerce backend system built with .NET 8, following Clean Architecture principles and best practices.

## ??? Architecture

This project follows **Clean Architecture** with clear separation of concerns:

```
DelightfulDessert/
??? src/
?   ??? DelightfulDessert.Domain/          # Enterprise business rules
?   ?   ??? Entities/                      # Domain entities
?   ?   ??? Enums/                         # Domain enumerations
?   ?   ??? Common/                        # Base entity classes
?   ?
?   ??? DelightfulDessert.Application/     # Application business rules
?   ?   ??? Common/
?   ?   ?   ??? Interfaces/                # Application interfaces
?   ?   ?   ??? Models/                    # Common models (Result, PaginatedList)
?   ?   ?   ??? Mappings/                  # AutoMapper profiles
?   ?   ??? DTOs/                          # Data Transfer Objects
?   ?   ??? Validators/                    # FluentValidation validators
?   ?
?   ??? DelightfulDessert.Infrastructure/  # External concerns
?   ?   ??? Data/                          # EF Core DbContext, Configurations
?   ?   ??? Repositories/                  # Repository implementations
?   ?   ??? Services/                      # External service implementations
?   ?
?   ??? DelightfulDessert.API/             # Presentation layer
?       ??? Controllers/                   # API endpoints
?       ??? Middleware/                    # Custom middleware
?
??? tests/
?   ??? DelightfulDessert.Tests/           # Unit & Integration tests
?
??? docker-compose.yml                     # Docker orchestration
```

## ?? Tech Stack

### Backend
- **.NET 8** - Latest LTS version
- **ASP.NET Core Web API** - RESTful API framework
- **Entity Framework Core** - ORM with Code-First approach
- **SQL Server** - Relational database
- **AutoMapper** - Object mapping
- **FluentValidation** - Input validation
- **Serilog** - Structured logging

### Authentication & Security
- **JWT Bearer Authentication** - Stateless authentication
- **Google OAuth 2.0** - Social login
- **BCrypt.Net** - Password hashing
- **Role-based Authorization** - Admin/User roles

### Payment Integration
- **Stripe** - Payment processing (Visa/Mastercard)

### DevOps
- **Docker** - Containerization
- **Docker Compose** - Multi-container orchestration

## ?? Features

### Core Features
? User Authentication (Email/Password & Google OAuth)  
? JWT-based Authorization with Refresh Tokens  
? Product Management (CRUD operations)  
? Category & SubCategory Management  
? Multiple Image Upload per Product  
? Shopping Cart (Server-side state)  
? Order Management with Status Tracking  
? Payment Integration with Stripe  
? User Management (Admin)  
? Dashboard Statistics  

### Technical Features
? Clean Architecture  
? Repository & Unit of Work Pattern  
? Global Exception Handling  
? Request/Response Logging  
? Input Validation  
? Pagination, Filtering & Sorting  
? API Documentation (Swagger/OpenAPI)  
? Database Seeding  
? Docker Support  

## ??? Database Schema

### Core Entities

**Users**
- Authentication (Email/Password, Google OAuth)
- Role-based access (Admin/User)
- Account status management

**Categories & SubCategories**
- Hierarchical product organization
- Image support for categories

**Products**
- Complete product information (Name, Description, Price, SKU)
- Discount pricing support
- Stock management
- Multiple images per product
- View counter for analytics

**Orders**
- Complete order lifecycle (Pending ? Processed ? Shipped ? Delivered)
- Shipping information
- Order tracking via TrackingId
- Order status: Pending, Processed, Shipped, Delivered, Overdue, Cancelled

**Payments**
- Stripe integration
- Payment intent tracking
- Multiple payment statuses

## ??? Setup Instructions

### Prerequisites
- .NET 8 SDK ([Download](https://dotnet.microsoft.com/download/dotnet/8.0))
- SQL Server (or Docker)
- Stripe Account ([Get API Keys](https://stripe.com))
- Google OAuth Credentials (Optional - [Setup Guide](https://console.cloud.google.com))

### Option 1: Local Development Setup

#### 1. Clone the Repository
```bash
git clone <repository-url>
cd DelightfulDessert
```

#### 2. Update Configuration
Edit `src/DelightfulDessert.API/appsettings.json`:

```json
{
  "ConnectionStrings": {
    "DefaultConnection": "Server=localhost;Database=DelightfulDessertDb;Integrated Security=true;TrustServerCertificate=True;"
  },
  "Jwt": {
    "Key": "YourSecureKeyHere-MustBeAtLeast32CharactersLong!",
    "Issuer": "DelightfulDessertAPI",
    "Audience": "DelightfulDessertClient"
  },
  "Authentication": {
    "Google": {
      "ClientId": "your-google-client-id.apps.googleusercontent.com"
    }
  },
  "Stripe": {
    "PublishableKey": "pk_test_YOUR_PUBLISHABLE_KEY",
    "SecretKey": "sk_test_YOUR_SECRET_KEY"
  }
}
```

#### 3. Restore Dependencies
```bash
dotnet restore
```

#### 4. Apply Database Migrations
```bash
cd src/DelightfulDessert.API
dotnet ef database update
```

If EF Core tools are not installed:
```bash
dotnet tool install --global dotnet-ef
```

#### 5. Run the Application
```bash
dotnet run --project src/DelightfulDessert.API
```

The API will be available at:
- HTTP: `http://localhost:5000`
- HTTPS: `https://localhost:5001`
- Swagger UI: `http://localhost:5000/swagger`

### Option 2: Docker Setup

#### 1. Start All Services
```bash
docker-compose up -d
```

This will start:
- SQL Server (port 1433)
- API (port 5000)

#### 2. Access the Application
- API: `http://localhost:5000`
- Swagger: `http://localhost:5000/swagger`

#### 3. Stop Services
```bash
docker-compose down
```

#### 4. View Logs
```bash
docker-compose logs -f api
```

## ?? Default Credentials

After database seeding, you can use these credentials:

**Admin User**
- Email: `admin@delightfuldessert.com`
- Password: `Admin@123`

**Regular User**
- Email: `john@example.com`
- Password: `User@123`

## ?? API Documentation

### Authentication Endpoints

```http
POST /api/auth/register
POST /api/auth/login
POST /api/auth/google-login
POST /api/auth/refresh-token
```

### Product Endpoints

```http
GET    /api/products              # Get all products (with filtering)
GET    /api/products/{id}         # Get product by ID
POST   /api/products              # Create product (Admin)
PUT    /api/products/{id}         # Update product (Admin)
DELETE /api/products/{id}         # Delete product (Admin)
POST   /api/products/{id}/upload-images  # Upload images (Admin)
```

### Category Endpoints

```http
GET    /api/categories            # Get all categories
GET    /api/categories/{id}       # Get category by ID
POST   /api/categories            # Create category (Admin)
PUT    /api/categories/{id}       # Update category (Admin)
DELETE /api/categories/{id}       # Delete category (Admin)
POST   /api/categories/{id}/upload-image  # Upload image (Admin)
```

### SubCategory Endpoints

```http
GET    /api/subcategories         # Get all subcategories
GET    /api/subcategories/{id}    # Get subcategory by ID
POST   /api/subcategories         # Create subcategory (Admin)
PUT    /api/subcategories/{id}    # Update subcategory (Admin)
DELETE /api/subcategories/{id}    # Delete subcategory (Admin)
```

### Order Endpoints

```http
GET    /api/orders                # Get user orders
GET    /api/orders/{id}           # Get order by ID
POST   /api/orders                # Create order
PUT    /api/orders/{id}/status    # Update order status (Admin)
GET    /api/orders/tracking/{trackingId}  # Track order by tracking ID
```

### Payment Endpoints

```http
POST   /api/payments/create-intent     # Create payment intent
POST   /api/payments/confirm           # Confirm payment
POST   /api/payments/{id}/cancel       # Cancel payment
POST   /api/payments/{id}/refund       # Refund payment (Admin)
```

### User Management Endpoints (Admin)

```http
GET    /api/users                 # Get all users
GET    /api/users/{id}            # Get user by ID
PUT    /api/users/{id}/status     # Update user status
GET    /api/users/statistics      # Get user statistics
```

### Dashboard Endpoints (Admin)

```http
GET    /api/dashboard/statistics      # Get dashboard stats
GET    /api/dashboard/recent-orders   # Get recent orders
GET    /api/dashboard/top-products    # Get top products
GET    /api/dashboard/revenue-chart   # Get revenue chart data
```

## ?? Testing

### Run Unit Tests
```bash
dotnet test
```

### Run Specific Test Project
```bash
dotnet test tests/DelightfulDessert.Tests
```

### With Coverage
```bash
dotnet test /p:CollectCoverage=true /p:CoverletOutputFormat=opencover
```

## ?? Common Operations

### Add a New Migration
```bash
cd src/DelightfulDessert.API
dotnet ef migrations add MigrationName --project ../DelightfulDessert.Infrastructure
```

### Update Database
```bash
dotnet ef database update --project src/DelightfulDessert.API
```

### Remove Last Migration
```bash
dotnet ef migrations remove --project src/DelightfulDessert.API
```

### Generate SQL Script
```bash
dotnet ef migrations script --project src/DelightfulDessert.API --output migration.sql
```

## ?? Security Best Practices

1. **JWT Configuration**: Change the JWT Key in production to a strong secret
2. **Password Policy**: Minimum 6 characters (extend in validators as needed)
3. **HTTPS**: Always use HTTPS in production
4. **API Keys**: Never commit Stripe keys or Google OAuth credentials
5. **CORS**: Configure appropriate CORS origins for your frontend
6. **Rate Limiting**: Consider adding rate limiting middleware
7. **Input Validation**: FluentValidation is configured for all DTOs

## ?? Deployment

### Environment Variables for Production

```env
ConnectionStrings__DefaultConnection=<your-production-connection-string>
Jwt__Key=<your-secure-jwt-key>
Jwt__Issuer=<your-issuer>
Jwt__Audience=<your-audience>
Authentication__Google__ClientId=<your-google-client-id>
Stripe__PublishableKey=<your-stripe-publishable-key>
Stripe__SecretKey=<your-stripe-secret-key>
```

### Docker Production Build
```bash
docker build -t delightful-dessert-api -f src/DelightfulDessert.API/Dockerfile .
docker run -p 5000:80 -e "ConnectionStrings__DefaultConnection=<connection-string>" delightful-dessert-api
```

## ?? NuGet Packages Used

### Domain Layer
- No external dependencies (pure POCO)

### Application Layer
- AutoMapper (13.0.1)
- FluentValidation (11.9.0)
- MediatR (12.2.0)

### Infrastructure Layer
- Microsoft.EntityFrameworkCore (8.0.0)
- Microsoft.EntityFrameworkCore.SqlServer (8.0.0)
- BCrypt.Net-Next (4.0.3)
- Google.Apis.Auth (1.68.0)
- Stripe.net (44.3.0)

### API Layer
- Swashbuckle.AspNetCore (6.5.0)
- Serilog.AspNetCore (8.0.0)

## ?? Troubleshooting

### Issue: Database Connection Failed
**Solution**: Check SQL Server is running and connection string is correct

### Issue: Migrations Not Applying
**Solution**: Ensure you're in the API project directory and run:
```bash
dotnet ef database update --project src/DelightfulDessert.API
```

### Issue: JWT Token Invalid
**Solution**: Ensure the JWT Key in appsettings.json is at least 32 characters

### Issue: Stripe Payment Fails
**Solution**: Verify Stripe API keys are correctly configured and test mode is enabled

## ?? Support

For issues and questions:
1. Check existing documentation
2. Review Swagger documentation at `/swagger`
3. Check application logs in `logs/` directory

## ?? License

This project is provided as-is for educational and commercial use.

## ?? Future Enhancements

- [ ] Email notifications
- [ ] SMS notifications for order updates
- [ ] Advanced search with Elasticsearch
- [ ] Caching with Redis
- [ ] GraphQL API
- [ ] Webhooks for order events
- [ ] Multi-language support
- [ ] Product reviews and ratings
- [ ] Wishlist functionality
- [ ] Inventory management
- [ ] Analytics dashboard
