using Ambev.DeveloperEvaluation.Domain.Specifications;
using Ambev.DeveloperEvaluation.Unit.Domain.Entities.TestData;
using FluentAssertions;
using Xunit;

namespace Ambev.DeveloperEvaluation.Unit.Domain.Specifications;

public class CancelledSaleSpecificationTests
{
    [Fact(DisplayName = "Cancelled sale should satisfy cancelled specification")]
    public void Given_CancelledSale_When_CheckingSpecification_Then_ShouldBeSatisfied()
    {
        var sale = SaleTestData.GenerateValidSale();
        sale.Cancel();
        var specification = new CancelledSaleSpecification();

        specification.IsSatisfiedBy(sale).Should().BeTrue();
    }

    [Fact(DisplayName = "Active sale should not satisfy cancelled specification")]
    public void Given_ActiveSale_When_CheckingSpecification_Then_ShouldNotBeSatisfied()
    {
        var sale = SaleTestData.GenerateValidSale();
        var specification = new CancelledSaleSpecification();

        specification.IsSatisfiedBy(sale).Should().BeFalse();
    }
}
