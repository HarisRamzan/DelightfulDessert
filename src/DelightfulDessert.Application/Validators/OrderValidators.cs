using DelightfulDessert.Application.DTOs.Order;
using FluentValidation;

namespace DelightfulDessert.Application.Validators;

public class CreateOrderDtoValidator : AbstractValidator<CreateOrderDto>
{
    public CreateOrderDtoValidator()
    {
        RuleFor(x => x.ShippingAddress)
            .NotEmpty().WithMessage("Shipping address is required");

        RuleFor(x => x.ShippingCity)
            .NotEmpty().WithMessage("City is required");

        RuleFor(x => x.ShippingState)
            .NotEmpty().WithMessage("State is required");

        RuleFor(x => x.ShippingZipCode)
            .NotEmpty().WithMessage("Zip code is required");

        RuleFor(x => x.ShippingCountry)
            .NotEmpty().WithMessage("Country is required");

        RuleFor(x => x.PhoneNumber)
            .NotEmpty().WithMessage("Phone number is required");

        RuleFor(x => x.Items)
            .NotEmpty().WithMessage("Order must contain at least one item");

        RuleForEach(x => x.Items).ChildRules(item =>
        {
            item.RuleFor(x => x.ProductId)
                .GreaterThan(0).WithMessage("Invalid product ID");

            item.RuleFor(x => x.Quantity)
                .GreaterThan(0).WithMessage("Quantity must be greater than 0");
        });
    }
}
