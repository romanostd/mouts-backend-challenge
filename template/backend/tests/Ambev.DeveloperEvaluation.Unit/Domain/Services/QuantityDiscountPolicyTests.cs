using Ambev.DeveloperEvaluation.Domain.Exceptions;
using Ambev.DeveloperEvaluation.Domain.Services;
using FluentAssertions;
using Xunit;

namespace Ambev.DeveloperEvaluation.Unit.Domain.Services;

public class QuantityDiscountPolicyTests
{
    [Theory(DisplayName = "Quantities below 4 should not receive discount")]
    [InlineData(1)]
    [InlineData(2)]
    [InlineData(3)]
    public void Given_QuantityBelowFour_When_CalculatingDiscount_Then_ShouldBeZero(int quantity)
    {
        var discount = QuantityDiscountPolicy.Calculate(quantity);

        discount.Should().Be(0m);
    }

    [Theory(DisplayName = "Quantities between 4 and 9 should receive 10% discount")]
    [InlineData(4)]
    [InlineData(5)]
    [InlineData(9)]
    public void Given_QuantityBetweenFourAndNine_When_CalculatingDiscount_Then_ShouldBeTenPercent(int quantity)
    {
        var discount = QuantityDiscountPolicy.Calculate(quantity);

        discount.Should().Be(0.10m);
    }

    [Theory(DisplayName = "Quantities between 10 and 20 should receive 20% discount")]
    [InlineData(10)]
    [InlineData(15)]
    [InlineData(20)]
    public void Given_QuantityBetweenTenAndTwenty_When_CalculatingDiscount_Then_ShouldBeTwentyPercent(int quantity)
    {
        var discount = QuantityDiscountPolicy.Calculate(quantity);

        discount.Should().Be(0.20m);
    }

    [Fact(DisplayName = "Quantity above 20 should throw domain exception")]
    public void Given_QuantityAboveTwenty_When_CalculatingDiscount_Then_ShouldThrowDomainException()
    {
        var act = () => QuantityDiscountPolicy.Calculate(21);

        act.Should().Throw<DomainException>()
            .WithMessage("*more than 20 identical items*");
    }

    [Fact(DisplayName = "Quantity below 1 should throw domain exception")]
    public void Given_QuantityBelowOne_When_CalculatingDiscount_Then_ShouldThrowDomainException()
    {
        var act = () => QuantityDiscountPolicy.Calculate(0);

        act.Should().Throw<DomainException>()
            .WithMessage("*at least 1*");
    }
}
