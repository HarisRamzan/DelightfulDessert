using DelightfulDessert.Application.DTOs.Product;
using DelightfulDessert.Application.Validators;
using FluentValidation.TestHelper;
using Xunit;

namespace DelightfulDessert.Tests.Validators;

public class ProductValidatorTests
{
    private readonly CreateProductDtoValidator _validator;

    public ProductValidatorTests()
    {
        _validator = new CreateProductDtoValidator();
    }

    [Fact]
    public void Should_Have_Error_When_Name_Is_Empty()
    {
        var dto = new CreateProductDto { Name = "" };
        var result = _validator.TestValidate(dto);
        result.ShouldHaveValidationErrorFor(x => x.Name);
    }

    [Fact]
    public void Should_Have_Error_When_Price_Is_Zero()
    {
        var dto = new CreateProductDto { Price = 0 };
        var result = _validator.TestValidate(dto);
        result.ShouldHaveValidationErrorFor(x => x.Price);
    }

    [Fact]
    public void Should_Have_Error_When_DiscountPrice_Greater_Than_Price()
    {
        var dto = new CreateProductDto
        {
            Price = 10,
            DiscountPrice = 20
        };
        var result = _validator.TestValidate(dto);
        result.ShouldHaveValidationErrorFor(x => x.DiscountPrice);
    }

    [Fact]
    public void Should_Not_Have_Error_When_Valid()
    {
        var dto = new CreateProductDto
        {
            Name = "Test Product",
            Description = "Test Description",
            Price = 20,
            DiscountPrice = 15,
            SKU = "TEST-001",
            Stock = 10,
            CategoryId = 1
        };
        var result = _validator.TestValidate(dto);
        result.ShouldNotHaveAnyValidationErrors();
    }
}
