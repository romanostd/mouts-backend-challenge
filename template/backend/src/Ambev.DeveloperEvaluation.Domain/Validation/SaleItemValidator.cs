using Ambev.DeveloperEvaluation.Domain.Entities;
using Ambev.DeveloperEvaluation.Domain.Services;
using FluentValidation;

namespace Ambev.DeveloperEvaluation.Domain.Validation;

public class SaleItemValidator : AbstractValidator<SaleItem>
{
    public SaleItemValidator()
    {
        RuleFor(item => item.Product)
            .NotNull();

        RuleFor(item => item.Product.Id)
            .NotEmpty()
            .When(item => item.Product != null);

        RuleFor(item => item.Product.Name)
            .NotEmpty()
            .MaximumLength(200)
            .When(item => item.Product != null);

        RuleFor(item => item.Quantity)
            .GreaterThan(0)
            .LessThanOrEqualTo(QuantityDiscountPolicy.MaxQuantity);

        RuleFor(item => item.UnitPrice)
            .GreaterThan(0);

        RuleFor(item => item.Discount)
            .GreaterThanOrEqualTo(0)
            .LessThanOrEqualTo(1);
    }
}
