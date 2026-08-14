using Ambev.DeveloperEvaluation.Domain.Services;
using FluentValidation;

namespace Ambev.DeveloperEvaluation.Application.Sales.UpdateSale;

public class UpdateSaleCommandValidator : AbstractValidator<UpdateSaleCommand>
{
    public UpdateSaleCommandValidator()
    {
        RuleFor(sale => sale.Id)
            .NotEmpty();

        RuleFor(sale => sale.SaleNumber)
            .MaximumLength(50);

        RuleFor(sale => sale.CustomerId)
            .NotEmpty();

        RuleFor(sale => sale.CustomerName)
            .NotEmpty()
            .MaximumLength(200);

        RuleFor(sale => sale.BranchId)
            .NotEmpty();

        RuleFor(sale => sale.BranchName)
            .NotEmpty()
            .MaximumLength(200);

        RuleFor(sale => sale.Items)
            .NotEmpty()
            .WithMessage("Sale must contain at least one item");

        RuleForEach(sale => sale.Items).ChildRules(item =>
        {
            item.RuleFor(i => i.ProductId).NotEmpty();
            item.RuleFor(i => i.ProductName).NotEmpty().MaximumLength(200);
            item.RuleFor(i => i.Quantity).GreaterThan(0).LessThanOrEqualTo(QuantityDiscountPolicy.MaxQuantity);
            item.RuleFor(i => i.UnitPrice).GreaterThan(0);
        });
    }
}
