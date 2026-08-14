using Ambev.DeveloperEvaluation.Domain.Entities;
using Ambev.DeveloperEvaluation.Domain.ValueObjects;
using Bogus;

namespace Ambev.DeveloperEvaluation.Unit.Domain.Entities.TestData;

public static class SaleTestData
{
    public static Sale GenerateValidSale(int quantity = 5, decimal unitPrice = 10m)
    {
        return Sale.Create(
            GenerateSaleNumber(),
            DateTime.UtcNow,
            GenerateCustomer(),
            GenerateBranch(),
            [GenerateItem(quantity, unitPrice)]);
    }

    public static Sale GenerateSaleWithItems(params (int Quantity, decimal UnitPrice)[] items)
    {
        return Sale.Create(
            GenerateSaleNumber(),
            DateTime.UtcNow,
            GenerateCustomer(),
            GenerateBranch(),
            items.Select(item => GenerateItem(item.Quantity, item.UnitPrice)));
    }

    public static (ExternalIdentity Product, int Quantity, decimal UnitPrice) GenerateItem(
        int quantity = 5,
        decimal unitPrice = 10m,
        string? productName = null)
    {
        return (new ExternalIdentity(Guid.NewGuid(), productName ?? new Faker().Commerce.ProductName()), quantity, unitPrice);
    }

    public static ExternalIdentity GenerateCustomer()
    {
        var faker = new Faker();
        return new ExternalIdentity(Guid.NewGuid(), faker.Person.FullName);
    }

    public static ExternalIdentity GenerateBranch()
    {
        var faker = new Faker();
        return new ExternalIdentity(Guid.NewGuid(), faker.Company.CompanyName());
    }

    public static string GenerateSaleNumber()
    {
        return $"SALE-{new Faker().Random.Number(1000, 9999)}";
    }
}
