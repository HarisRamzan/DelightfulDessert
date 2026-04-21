# ?? Project Structure

Complete file and folder structure of the Delightful Dessert E-Commerce API.

```
DelightfulDessert/
?
??? ?? DelightfulDessert.sln                      # Visual Studio Solution file
??? ?? README.md                                   # Main documentation
??? ?? QUICKSTART.md                              # Quick setup guide
??? ?? API_TESTING_GUIDE.md                       # API endpoint documentation
??? ?? DEPLOYMENT.md                              # Production deployment guide
??? ?? PROJECT_STRUCTURE.md                       # This file
??? ?? .gitignore                                 # Git ignore rules
??? ?? docker-compose.yml                         # Docker orchestration
??? ?? setup.ps1                                  # Windows setup script
??? ?? setup.sh                                   # Linux/Mac setup script
?
??? ?? src/                                       # Source code
?   ?
?   ??? ?? DelightfulDessert.Domain/             # Domain Layer (Enterprise Business Rules)
?   ?   ??? ?? DelightfulDessert.Domain.csproj
?   ?   ?
?   ?   ??? ?? Common/                           # Shared domain code
?   ?   ?   ??? ?? BaseEntity.cs                # Base entity class
?   ?   ?
?   ?   ??? ?? Entities/                        # Domain entities
?   ?   ?   ??? ?? User.cs                      # User entity
?   ?   ?   ??? ?? Category.cs                  # Category entity
?   ?   ?   ??? ?? SubCategory.cs               # SubCategory entity
?   ?   ?   ??? ?? Product.cs                   # Product entity
?   ?   ?   ??? ?? ProductImage.cs              # ProductImage entity
?   ?   ?   ??? ?? Order.cs                     # Order entity
?   ?   ?   ??? ?? OrderItem.cs                 # OrderItem entity
?   ?   ?   ??? ?? Payment.cs                   # Payment entity
?   ?   ?
?   ?   ??? ?? Enums/                           # Domain enumerations
?   ?       ??? ?? UserRole.cs                  # User, Admin
?   ?       ??? ?? OrderStatus.cs               # Pending, Processed, etc.
?   ?       ??? ?? PaymentStatus.cs             # Payment status enum
?   ?
?   ??? ?? DelightfulDessert.Application/        # Application Layer (Use Cases)
?   ?   ??? ?? DelightfulDessert.Application.csproj
?   ?   ??? ?? DependencyInjection.cs           # Service registration
?   ?   ?
?   ?   ??? ?? Common/                          # Shared application code
?   ?   ?   ?
?   ?   ?   ??? ?? Interfaces/                  # Application interfaces
?   ?   ?   ?   ??? ?? IApplicationDbContext.cs
?   ?   ?   ?   ??? ?? IRepository.cs          # Generic repository
?   ?   ?   ?   ??? ?? IUnitOfWork.cs          # Unit of Work pattern
?   ?   ?   ?   ??? ?? IAuthService.cs         # Authentication service
?   ?   ?   ?   ??? ?? IPaymentService.cs      # Payment service
?   ?   ?   ?   ??? ?? IFileStorageService.cs  # File storage service
?   ?   ?   ?
?   ?   ?   ??? ?? Models/                      # Common models
?   ?   ?   ?   ??? ?? Result.cs               # Result pattern
?   ?   ?   ?   ??? ?? PaginatedList.cs        # Pagination wrapper
?   ?   ?   ?
?   ?   ?   ??? ?? Mappings/                    # AutoMapper profiles
?   ?   ?       ??? ?? MappingProfile.cs        # Entity to DTO mappings
?   ?   ?
?   ?   ??? ?? DTOs/                            # Data Transfer Objects
?   ?   ?   ??? ?? Auth/
?   ?   ?   ?   ??? ?? AuthDtos.cs             # Login, Register DTOs
?   ?   ?   ??? ?? User/
?   ?   ?   ?   ??? ?? UserDtos.cs             # User DTOs
?   ?   ?   ??? ?? Category/
?   ?   ?   ?   ??? ?? CategoryDtos.cs         # Category DTOs
?   ?   ?   ??? ?? Product/
?   ?   ?   ?   ??? ?? ProductDtos.cs          # Product DTOs
?   ?   ?   ??? ?? Order/
?   ?   ?   ?   ??? ?? OrderDtos.cs            # Order DTOs
?   ?   ?   ??? ?? Payment/
?   ?   ?       ??? ?? PaymentDtos.cs          # Payment DTOs
?   ?   ?
?   ?   ??? ?? Validators/                      # FluentValidation validators
?   ?       ??? ?? AuthValidators.cs            # Auth validation rules
?   ?       ??? ?? ProductValidators.cs         # Product validation rules
?   ?       ??? ?? OrderValidators.cs           # Order validation rules
?   ?
?   ??? ?? DelightfulDessert.Infrastructure/     # Infrastructure Layer (External Concerns)
?   ?   ??? ?? DelightfulDessert.Infrastructure.csproj
?   ?   ??? ?? DependencyInjection.cs           # Infrastructure services registration
?   ?   ?
?   ?   ??? ?? Data/                            # Database concerns
?   ?   ?   ??? ?? ApplicationDbContext.cs      # EF Core DbContext
?   ?   ?   ??? ?? ApplicationDbContextSeed.cs  # Database seeding
?   ?   ?   ?
?   ?   ?   ??? ?? Configurations/              # EF Core entity configurations
?   ?   ?       ??? ?? UserConfiguration.cs
?   ?   ?       ??? ?? ProductConfiguration.cs
?   ?   ?       ??? ?? OrderConfiguration.cs
?   ?   ?
?   ?   ??? ?? Repositories/                    # Repository implementations
?   ?   ?   ??? ?? Repository.cs                # Generic repository implementation
?   ?   ?   ??? ?? UnitOfWork.cs                # Unit of Work implementation
?   ?   ?
?   ?   ??? ?? Services/                        # External service implementations
?   ?       ??? ?? AuthService.cs               # JWT & Google OAuth
?   ?       ??? ?? PaymentService.cs            # Stripe integration
?   ?       ??? ?? FileStorageService.cs        # File upload/storage
?   ?
?   ??? ?? DelightfulDessert.API/                # Presentation Layer (API)
?       ??? ?? DelightfulDessert.API.csproj
?       ??? ?? Program.cs                        # Application entry point
?       ??? ?? appsettings.json                  # Configuration
?       ??? ?? appsettings.Development.json      # Development config
?       ??? ?? Dockerfile                        # Docker image definition
?       ?
?       ??? ?? Controllers/                      # API Controllers
?       ?   ??? ?? AuthController.cs            # Authentication endpoints
?       ?   ??? ?? CategoriesController.cs      # Category management
?       ?   ??? ?? SubCategoriesController.cs   # SubCategory management
?       ?   ??? ?? ProductsController.cs        # Product management
?       ?   ??? ?? OrdersController.cs          # Order management
?       ?   ??? ?? PaymentsController.cs        # Payment processing
?       ?   ??? ?? UsersController.cs           # User management (Admin)
?       ?   ??? ?? DashboardController.cs       # Dashboard statistics (Admin)
?       ?
?       ??? ?? Middleware/                       # Custom middleware
?       ?   ??? ?? ExceptionHandlingMiddleware.cs
?       ?
?       ??? ?? wwwroot/                         # Static files
?       ?   ??? ?? uploads/                     # Uploaded files (created at runtime)
?       ?       ??? ?? categories/
?       ?       ??? ?? products/
?       ?       ??? ?? users/
?       ?
?       ??? ?? logs/                            # Application logs (created at runtime)
?
??? ?? tests/                                    # Test projects
?   ?
?   ??? ?? DelightfulDessert.Tests/             # Unit & Integration tests
?       ??? ?? DelightfulDessert.Tests.csproj
?       ?
?       ??? ?? Validators/                      # Validator tests
?           ??? ?? ProductValidatorTests.cs
?
??? ?? docs/                                     # Additional documentation (optional)
    ??? ?? Architecture.md
    ??? ?? Database_Schema.md
    ??? ?? API_Versioning.md

```

---

## ?? Layer Responsibilities

### ?? Domain Layer
**Purpose:** Core business logic and entities  
**Dependencies:** None (pure C# code)  
**Contains:**
- Business entities
- Domain enums
- Domain logic
- Value objects

**Key Principle:** This layer should have NO external dependencies

---

### ?? Application Layer
**Purpose:** Application business rules and orchestration  
**Dependencies:** Domain Layer  
**Contains:**
- DTOs (Data Transfer Objects)
- Application interfaces
- Validators (FluentValidation)
- Mapping profiles (AutoMapper)
- Use case implementations

**Key Principle:** Defines interfaces that Infrastructure implements

---

### ?? Infrastructure Layer
**Purpose:** External concerns and implementations  
**Dependencies:** Application, Domain  
**Contains:**
- Database context (EF Core)
- Repository implementations
- External service implementations (Auth, Payment, File Storage)
- Entity configurations
- Migrations

**Key Principle:** Implements interfaces defined in Application layer

---

### ?? API Layer
**Purpose:** User interface / API endpoints  
**Dependencies:** Application, Infrastructure  
**Contains:**
- Controllers
- Middleware
- Configuration
- Dependency Injection setup
- Swagger/OpenAPI setup

**Key Principle:** Thin layer that delegates to Application services

---

## ?? Request Flow

```
1. HTTP Request
   ?
2. API Controller
   ?
3. Validator (FluentValidation)
   ?
4. Application Service / Use Case
   ?
5. Repository (via Unit of Work)
   ?
6. Database (EF Core)
   ?
7. Response (mapped via AutoMapper)
   ?
8. HTTP Response
```

---

## ?? Database Migrations

Location: `src/DelightfulDessert.Infrastructure/Migrations/` (generated)

To add a new migration:
```bash
cd src/DelightfulDessert.API
dotnet ef migrations add MigrationName --project ../DelightfulDessert.Infrastructure
```

---

## ?? Configuration Files

### appsettings.json
- Connection strings
- JWT configuration
- External service keys (Stripe, Google)
- CORS settings
- Logging configuration

### appsettings.Development.json
- Development-specific overrides
- Verbose logging

### appsettings.Production.json (create for production)
- Production connection strings
- Production service keys
- Restricted logging

---

## ?? Key Files Explained

### Program.cs
- Application entry point
- Service configuration
- Middleware pipeline
- Database migration and seeding
- Logging setup

### DependencyInjection.cs (per layer)
- Registers services for dependency injection
- Follows SOLID principles
- Clean separation of concerns

### ApplicationDbContext.cs
- EF Core DbContext
- Entity configurations
- Database sets
- Automatic UpdatedAt handling

### UnitOfWork.cs
- Implements Repository pattern
- Transaction management
- Coordinated saves across repositories

### ExceptionHandlingMiddleware.cs
- Global exception handling
- Consistent error responses
- Error logging

---

## ?? Testing Structure

### Unit Tests
- Validator tests
- Service logic tests
- Repository tests (with in-memory database)

### Integration Tests
- API endpoint tests
- Database integration tests
- Authentication flow tests

---

## ?? Additional Resources

- **Clean Architecture**: https://blog.cleancoder.com/uncle-bob/2012/08/13/the-clean-architecture.html
- **Repository Pattern**: https://docs.microsoft.com/en-us/dotnet/architecture/microservices/microservice-ddd-cqrs-patterns/infrastructure-persistence-layer-design
- **SOLID Principles**: https://www.digitalocean.com/community/conceptual_articles/s-o-l-i-d-the-first-five-principles-of-object-oriented-design

---

## ?? Design Patterns Used

1. **Repository Pattern** - Data access abstraction
2. **Unit of Work Pattern** - Transaction management
3. **Dependency Injection** - Loose coupling
4. **Options Pattern** - Configuration
5. **Result Pattern** - Error handling
6. **Factory Pattern** - Object creation
7. **Strategy Pattern** - Payment/Auth services

---

**Last Updated:** 2024  
**Version:** 1.0.0
