using Ambev.DeveloperEvaluation.Domain.Entities;
using FluentValidation;

namespace Ambev.DeveloperEvaluation.Domain.Validation;

public class SaleValidator : AbstractValidator<Sale>
{
    public SaleValidator()
    {
        RuleFor(sale => sale.SaleNumber)
            .NotEmpty()
            .MaximumLength(50);

        RuleFor(sale => sale.SaleDate)
            .NotEqual(default(DateTime));

        RuleFor(sale => sale.Customer)
            .NotNull();

        RuleFor(sale => sale.Customer.Id)
            .NotEmpty()
            .When(sale => sale.Customer != null);

        RuleFor(sale => sale.Customer.Name)
            .NotEmpty()
            .MaximumLength(200)
            .When(sale => sale.Customer != null);

        RuleFor(sale => sale.Branch)
            .NotNull();

        RuleFor(sale => sale.Branch.Id)
            .NotEmpty()
            .When(sale => sale.Branch != null);

        RuleFor(sale => sale.Branch.Name)
            .NotEmpty()
            .MaximumLength(200)
            .When(sale => sale.Branch != null);

        RuleFor(sale => sale.Items)
            .NotEmpty()
            .WithMessage("Sale must contain at least one item");

        RuleForEach(sale => sale.Items).SetValidator(new SaleItemValidator());
    }
}
