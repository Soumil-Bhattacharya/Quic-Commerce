using FluentValidation;
using Commerce.Application.DTOs;

namespace Commerce.Application.Validators;

public class ProductValidator : AbstractValidator<CreateProductDto>
{
    private readonly string[] categories =
        { "Electronics", "Clothing", "Books", "Home", "Sports" };

    public ProductValidator()
    {
        RuleFor(x => x.Name)
            .NotEmpty()
            .Length(3, 100)
            .Matches("^[a-zA-Z0-9\\s-]+$");

        RuleFor(x => x.Description)
            .MaximumLength(500);

        RuleFor(x => x.Price)
            .GreaterThan(0);

        RuleFor(x => x.Category)
            .Must(c => categories.Contains(c))
            .WithMessage("Invalid category");

        RuleFor(x => x.StockQuantity)
            .GreaterThanOrEqualTo(0);
    }
}
