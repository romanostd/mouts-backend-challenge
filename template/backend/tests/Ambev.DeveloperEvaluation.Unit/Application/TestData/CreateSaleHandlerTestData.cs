using Ambev.DeveloperEvaluation.Application.Sales.Common;
using Ambev.DeveloperEvaluation.Application.Sales.CreateSale;
using Bogus;

namespace Ambev.DeveloperEvaluation.Unit.Domain;

public static class CreateSaleHandlerTestData
{
    public static CreateSaleCommand GenerateValidCommand(int quantity = 5, decimal unitPrice = 10m)
    {
        var faker = new Faker();
        return new CreateSaleCommand
        {
            SaleNumber = $"SALE-{faker.Random.Number(1000, 9999)}",
            SaleDate = DateTime.UtcNow,
            CustomerId = Guid.NewGuid(),
            CustomerName = faker.Person.FullName,
            BranchId = Guid.NewGuid(),
            BranchName = faker.Company.CompanyName(),
            Items =
            [
                new SaleItemInput
                {
                    ProductId = Guid.NewGuid(),
                    ProductName = faker.Commerce.ProductName(),
                    Quantity = quantity,
                    UnitPrice = unitPrice
                }
            ]
        };
    }
}
