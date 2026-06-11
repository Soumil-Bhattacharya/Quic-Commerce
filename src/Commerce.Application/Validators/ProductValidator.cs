using FluentValidation;
using Commerce.Application.DTOs;

namespace Commerce.Application.Validators;

public class ProductValidator : AbstractValidator<ProductDto>
{
    private readonly string[] categories =
        { "Electronics", "Clothing", "Books", "Home", "Sports" };

    public ProductValidator()
    {
        RuleFor(x => x.Name)
            .NotEmpty()
            .WithMessage("Name is Required")
            .Length(3, 100)
            .WithMessage("Name must be between 3 and 100 characters")
            .Matches("^[a-zA-Z0-9\\s-]+$")
            .WithMessage("Name can only contain letters, numbers, spaces and hyphens");

        RuleFor(x => x.Description)
            .MaximumLength(500)
            .WithMessage("Description cannot exceed 500 characters");

        RuleFor(x => x.Price)
            .GreaterThan(0)
            .WithMessage("Price must be greater than 0")
            .PrecisionScale(18, 2, ignoreTrailingZeros: true)
            .WithMessage("Price can have at most 2 decimal places");

        RuleFor(x => x.Category)
            .Must(c => categories.Contains(c))
            .WithMessage("Category must be one of: Electronics, Clothing, Books, Home, Sports");

        RuleFor(x => x.StockQuantity)
            .GreaterThanOrEqualTo(0)
            .WithMessage("Stock quantity cannot be negative");
    }
}
