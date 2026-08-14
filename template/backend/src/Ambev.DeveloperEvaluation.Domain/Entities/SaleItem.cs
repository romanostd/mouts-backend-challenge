using Ambev.DeveloperEvaluation.Domain.Common;
using Ambev.DeveloperEvaluation.Domain.Exceptions;
using Ambev.DeveloperEvaluation.Domain.Services;
using Ambev.DeveloperEvaluation.Domain.ValueObjects;

namespace Ambev.DeveloperEvaluation.Domain.Entities;

public class SaleItem : BaseEntity
{
    public Guid SaleId { get; private set; }
    public ExternalIdentity Product { get; private set; } = null!;
    public int Quantity { get; private set; }
    public decimal UnitPrice { get; private set; }
    public decimal Discount { get; private set; }
    public decimal TotalAmount { get; private set; }
    public bool Cancelled { get; private set; }

    private SaleItem()
    {
    }

    internal SaleItem(ExternalIdentity product, int quantity, decimal unitPrice)
    {
        Id = Guid.NewGuid();
        Product = product;
        SetQuantityAndPrice(quantity, unitPrice);
    }

    internal void Update(ExternalIdentity product, int quantity, decimal unitPrice)
    {
        EnsureNotCancelled();
        Product = product;
        SetQuantityAndPrice(quantity, unitPrice);
    }

    internal void Cancel()
    {
        EnsureNotCancelled();
        Cancelled = true;
        TotalAmount = 0m;
    }

    internal void AttachToSale(Guid saleId)
    {
        SaleId = saleId;
    }

    private void SetQuantityAndPrice(int quantity, decimal unitPrice)
    {
        if (unitPrice <= 0)
            throw new DomainException("Unit price must be greater than zero");

        Quantity = quantity;
        UnitPrice = unitPrice;
        Discount = QuantityDiscountPolicy.Calculate(quantity);
        TotalAmount = Math.Round(Quantity * UnitPrice * (1 - Discount), 2, MidpointRounding.AwayFromZero);
    }

    private void EnsureNotCancelled()
    {
        if (Cancelled)
            throw new DomainException("Cancelled item cannot be modified");
    }
}
