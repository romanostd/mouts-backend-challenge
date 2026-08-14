using Ambev.DeveloperEvaluation.Domain.Entities;
using Ambev.DeveloperEvaluation.Domain.Exceptions;
using Ambev.DeveloperEvaluation.Unit.Domain.Entities.TestData;
using FluentAssertions;
using Xunit;

namespace Ambev.DeveloperEvaluation.Unit.Domain.Entities;

public class SaleTests
{
    [Fact(DisplayName = "Sale with 4 identical items should apply 10% discount and calculate totals")]
    public void Given_FourIdenticalItems_When_CreatingSale_Then_ShouldApplyTenPercentDiscount()
    {
        var sale = SaleTestData.GenerateValidSale(quantity: 4, unitPrice: 10m);

        var item = sale.Items.Single();
        item.Discount.Should().Be(0.10m);
        item.TotalAmount.Should().Be(36m);
        sale.TotalAmount.Should().Be(36m);
        sale.Cancelled.Should().BeFalse();
    }

    [Fact(DisplayName = "Sale with 10 identical items should apply 20% discount")]
    public void Given_TenIdenticalItems_When_CreatingSale_Then_ShouldApplyTwentyPercentDiscount()
    {
        var sale = SaleTestData.GenerateValidSale(quantity: 10, unitPrice: 5.50m);

        var item = sale.Items.Single();
        item.Discount.Should().Be(0.20m);
        item.TotalAmount.Should().Be(44m);
        sale.TotalAmount.Should().Be(44m);
    }

    [Fact(DisplayName = "Sale with quantity below 4 should not apply discount")]
    public void Given_QuantityBelowFour_When_CreatingSale_Then_ShouldNotApplyDiscount()
    {
        var sale = SaleTestData.GenerateValidSale(quantity: 3, unitPrice: 10m);

        var item = sale.Items.Single();
        item.Discount.Should().Be(0m);
        item.TotalAmount.Should().Be(30m);
        sale.TotalAmount.Should().Be(30m);
    }

    [Fact(DisplayName = "Sale with quantity above 20 should throw domain exception")]
    public void Given_QuantityAboveTwenty_When_CreatingSale_Then_ShouldThrowDomainException()
    {
        var act = () => SaleTestData.GenerateValidSale(quantity: 21, unitPrice: 10m);

        act.Should().Throw<DomainException>();
    }

    [Fact(DisplayName = "Sale total should sum only non-cancelled items")]
    public void Given_SaleWithMultipleItems_When_CancellingOneItem_Then_TotalShouldIgnoreCancelledItem()
    {
        var sale = SaleTestData.GenerateSaleWithItems((4, 10m), (10, 20m));
        var firstItem = sale.Items.First();

        sale.CancelItem(firstItem.Id);

        sale.Cancelled.Should().BeFalse();
        sale.TotalAmount.Should().Be(160m);
        firstItem.Cancelled.Should().BeTrue();
        firstItem.TotalAmount.Should().Be(0m);
    }

    [Fact(DisplayName = "Cancelling last remaining item should cancel the sale")]
    public void Given_SaleWithSingleItem_When_CancellingItem_Then_SaleShouldBeCancelled()
    {
        var sale = SaleTestData.GenerateValidSale();
        var item = sale.Items.Single();

        sale.CancelItem(item.Id);

        sale.Cancelled.Should().BeTrue();
        sale.TotalAmount.Should().Be(0m);
    }

    [Fact(DisplayName = "Cancelling a sale should cancel all items")]
    public void Given_ActiveSale_When_Cancelled_Then_AllItemsShouldBeCancelled()
    {
        var sale = SaleTestData.GenerateSaleWithItems((4, 10m), (5, 8m));

        sale.Cancel();

        sale.Cancelled.Should().BeTrue();
        sale.Items.Should().OnlyContain(item => item.Cancelled);
        sale.TotalAmount.Should().Be(0m);
    }

    [Fact(DisplayName = "Cancelled sale cannot be modified")]
    public void Given_CancelledSale_When_Updating_Then_ShouldThrowDomainException()
    {
        var sale = SaleTestData.GenerateValidSale();
        sale.Cancel();

        var act = () => sale.Update(
            sale.SaleNumber,
            sale.SaleDate,
            SaleTestData.GenerateCustomer(),
            SaleTestData.GenerateBranch(),
            [SaleTestData.GenerateItem()]);

        act.Should().Throw<DomainException>()
            .WithMessage("*cannot be modified*");
    }

    [Fact(DisplayName = "Sale without items should throw domain exception")]
    public void Given_NoItems_When_CreatingSale_Then_ShouldThrowDomainException()
    {
        var act = () => Sale.Create(
            SaleTestData.GenerateSaleNumber(),
            DateTime.UtcNow,
            SaleTestData.GenerateCustomer(),
            SaleTestData.GenerateBranch(),
            []);

        act.Should().Throw<DomainException>()
            .WithMessage("*at least one item*");
    }

    [Fact(DisplayName = "Validation should pass for a valid sale")]
    public void Given_ValidSale_When_Validated_Then_ShouldReturnValid()
    {
        var sale = SaleTestData.GenerateValidSale();

        var result = sale.Validate();

        result.IsValid.Should().BeTrue();
        result.Errors.Should().BeEmpty();
    }

    [Fact(DisplayName = "Updating sale should replace items and recalculate totals")]
    public void Given_ActiveSale_When_UpdatingItems_Then_ShouldReplaceItemsAndRecalculateTotal()
    {
        var sale = SaleTestData.GenerateValidSale(quantity: 4, unitPrice: 10m);
        var previousItemId = sale.Items.Single().Id;
        var customer = SaleTestData.GenerateCustomer();
        var branch = SaleTestData.GenerateBranch();

        sale.Update(
            "SALE-UPDATED-001",
            DateTime.UtcNow,
            customer,
            branch,
            [SaleTestData.GenerateItem(quantity: 10, unitPrice: 20m)]);

        sale.SaleNumber.Should().Be("SALE-UPDATED-001");
        sale.Customer.Should().Be(customer);
        sale.Branch.Should().Be(branch);
        sale.Items.Should().HaveCount(1);
        sale.Items.Single().Id.Should().NotBe(previousItemId);
        sale.Items.Single().Discount.Should().Be(0.20m);
        sale.TotalAmount.Should().Be(160m);
    }
}
