using Commerce.Application.DTOs;
using Commerce.Application.Validators;
using FluentAssertions;
using FluentValidation.Results;

namespace Commerce.Tests.Validators;

public class ProductValidatorTests
{
    [Fact]
    public void Should_Fail_When_Category_Invalid()
    {
        var validator = new ProductValidator();

        var dto = new ProductDto
        {
            Name = "Item",
            Price = 10,
            Category = "InvalidCategory",
            StockQuantity = 1
        };

        ValidationResult result = validator.Validate(dto);

        result.IsValid.Should().BeFalse();
    }
}
