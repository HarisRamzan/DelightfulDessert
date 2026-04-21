using DelightfulDessert.Domain.Entities;
using DelightfulDessert.Domain.Enums;
using Microsoft.EntityFrameworkCore;

namespace DelightfulDessert.Infrastructure.Data;

public static class ApplicationDbContextSeed
{
    public static async Task SeedAsync(ApplicationDbContext context)
    {
        if (!context.Users.Any())
        {
            var adminUser = new User
            {
                Name = "Admin User",
                Email = "admin@delightfuldessert.com",
                PasswordHash = BCrypt.Net.BCrypt.HashPassword("Admin@123"),
                Role = UserRole.Admin,
                IsActive = true,
                CreatedAt = DateTime.UtcNow
            };

            var normalUser = new User
            {
                Name = "John Doe",
                Email = "john@example.com",
                PasswordHash = BCrypt.Net.BCrypt.HashPassword("User@123"),
                Role = UserRole.User,
                IsActive = true,
                CreatedAt = DateTime.UtcNow
            };

            context.Users.AddRange(adminUser, normalUser);
            await context.SaveChangesAsync();
        }

        if (!context.Categories.Any())
        {
            var categories = new[]
            {
                new Category
                {
                    Name = "Cakes",
                    Description = "Delicious cakes for all occasions",
                    ImageUrl = "/images/categories/cakes.jpg",
                    IsActive = true,
                    CreatedAt = DateTime.UtcNow
                },
                new Category
                {
                    Name = "Cookies",
                    Description = "Freshly baked cookies",
                    ImageUrl = "/images/categories/cookies.jpg",
                    IsActive = true,
                    CreatedAt = DateTime.UtcNow
                },
                new Category
                {
                    Name = "Pastries",
                    Description = "French-style pastries",
                    ImageUrl = "/images/categories/pastries.jpg",
                    IsActive = true,
                    CreatedAt = DateTime.UtcNow
                },
                new Category
                {
                    Name = "Ice Cream",
                    Description = "Homemade ice cream varieties",
                    ImageUrl = "/images/categories/icecream.jpg",
                    IsActive = true,
                    CreatedAt = DateTime.UtcNow
                }
            };

            context.Categories.AddRange(categories);
            await context.SaveChangesAsync();
        }

        if (!context.SubCategories.Any())
        {
            var cakeCategory = await context.Categories.FirstAsync(c => c.Name == "Cakes");
            var cookieCategory = await context.Categories.FirstAsync(c => c.Name == "Cookies");

            var subCategories = new[]
            {
                new SubCategory
                {
                    Name = "Chocolate Cakes",
                    Description = "Rich chocolate cakes",
                    CategoryId = cakeCategory.Id,
                    IsActive = true,
                    CreatedAt = DateTime.UtcNow
                },
                new SubCategory
                {
                    Name = "Vanilla Cakes",
                    Description = "Classic vanilla cakes",
                    CategoryId = cakeCategory.Id,
                    IsActive = true,
                    CreatedAt = DateTime.UtcNow
                },
                new SubCategory
                {
                    Name = "Chocolate Chip Cookies",
                    Description = "Classic chocolate chip cookies",
                    CategoryId = cookieCategory.Id,
                    IsActive = true,
                    CreatedAt = DateTime.UtcNow
                },
                new SubCategory
                {
                    Name = "Oatmeal Cookies",
                    Description = "Healthy oatmeal cookies",
                    CategoryId = cookieCategory.Id,
                    IsActive = true,
                    CreatedAt = DateTime.UtcNow
                }
            };

            context.SubCategories.AddRange(subCategories);
            await context.SaveChangesAsync();
        }

        if (!context.Products.Any())
        {
            var cakeCategory = await context.Categories.FirstAsync(c => c.Name == "Cakes");
            var chocolateCakeSubCategory = await context.SubCategories.FirstAsync(sc => sc.Name == "Chocolate Cakes");
            var cookieCategory = await context.Categories.FirstAsync(c => c.Name == "Cookies");

            var products = new[]
            {
                new Product
                {
                    Name = "Dark Chocolate Fudge Cake",
                    Description = "Rich and moist dark chocolate cake with fudge frosting",
                    Price = 45.99m,
                    DiscountPrice = 39.99m,
                    SKU = "CAKE-CHOC-001",
                    Stock = 20,
                    CategoryId = cakeCategory.Id,
                    SubCategoryId = chocolateCakeSubCategory.Id,
                    IsActive = true,
                    CreatedAt = DateTime.UtcNow
                },
                new Product
                {
                    Name = "Red Velvet Cake",
                    Description = "Classic red velvet with cream cheese frosting",
                    Price = 42.99m,
                    DiscountPrice = null,
                    SKU = "CAKE-REDV-001",
                    Stock = 15,
                    CategoryId = cakeCategory.Id,
                    SubCategoryId = null,
                    IsActive = true,
                    CreatedAt = DateTime.UtcNow
                },
                new Product
                {
                    Name = "Chocolate Chip Cookie Box (12 pcs)",
                    Description = "Freshly baked chocolate chip cookies - box of 12",
                    Price = 18.99m,
                    DiscountPrice = 15.99m,
                    SKU = "COOK-CHOC-001",
                    Stock = 50,
                    CategoryId = cookieCategory.Id,
                    SubCategoryId = null,
                    IsActive = true,
                    CreatedAt = DateTime.UtcNow
                },
                new Product
                {
                    Name = "Tiramisu",
                    Description = "Italian coffee-flavored dessert",
                    Price = 38.99m,
                    DiscountPrice = null,
                    SKU = "CAKE-TIRA-001",
                    Stock = 10,
                    CategoryId = cakeCategory.Id,
                    SubCategoryId = null,
                    IsActive = true,
                    CreatedAt = DateTime.UtcNow
                },
                new Product
                {
                    Name = "Strawberry Shortcake",
                    Description = "Light and fluffy cake with fresh strawberries",
                    Price = 40.99m,
                    DiscountPrice = 35.99m,
                    SKU = "CAKE-STRA-001",
                    Stock = 12,
                    CategoryId = cakeCategory.Id,
                    SubCategoryId = null,
                    IsActive = true,
                    CreatedAt = DateTime.UtcNow
                }
            };

            context.Products.AddRange(products);
            await context.SaveChangesAsync();

            var darkChocolateCake = await context.Products.FirstAsync(p => p.SKU == "CAKE-CHOC-001");
            var productImages = new[]
            {
                new ProductImage
                {
                    ProductId = darkChocolateCake.Id,
                    ImageUrl = "/images/products/dark-chocolate-cake-1.jpg",
                    IsPrimary = true,
                    DisplayOrder = 1,
                    CreatedAt = DateTime.UtcNow
                },
                new ProductImage
                {
                    ProductId = darkChocolateCake.Id,
                    ImageUrl = "/images/products/dark-chocolate-cake-2.jpg",
                    IsPrimary = false,
                    DisplayOrder = 2,
                    CreatedAt = DateTime.UtcNow
                }
            };

            context.ProductImages.AddRange(productImages);
            await context.SaveChangesAsync();
        }
    }
}
