using Ambev.DeveloperEvaluation.Common.Validation;
using Ambev.DeveloperEvaluation.Domain.Common;
using Ambev.DeveloperEvaluation.Domain.Exceptions;
using Ambev.DeveloperEvaluation.Domain.Validation;
using Ambev.DeveloperEvaluation.Domain.ValueObjects;

namespace Ambev.DeveloperEvaluation.Domain.Entities;

public class Sale : BaseEntity
{
    private readonly List<SaleItem> _items = [];

    public string SaleNumber { get; private set; } = string.Empty;
    public DateTime SaleDate { get; private set; }
    public ExternalIdentity Customer { get; private set; } = null!;
    public ExternalIdentity Branch { get; private set; } = null!;
    public decimal TotalAmount { get; private set; }
    public bool Cancelled { get; private set; }
    public DateTime CreatedAt { get; private set; }
    public DateTime? UpdatedAt { get; private set; }
    public IReadOnlyCollection<SaleItem> Items => _items.AsReadOnly();

    private Sale()
    {
    }

    public static Sale Create(
        string saleNumber,
        DateTime saleDate,
        ExternalIdentity customer,
        ExternalIdentity branch,
        IEnumerable<(ExternalIdentity Product, int Quantity, decimal UnitPrice)> items)
    {
        var sale = new Sale
        {
            Id = Guid.NewGuid(),
            SaleNumber = NormalizeSaleNumber(saleNumber),
            SaleDate = NormalizeDate(saleDate),
            Customer = customer,
            Branch = branch,
            CreatedAt = DateTime.UtcNow
        };

        foreach (var item in items)
            sale.AddItem(item.Product, item.Quantity, item.UnitPrice);

        if (sale._items.Count == 0)
            throw new DomainException("Sale must contain at least one item");

        sale.RecalculateTotal();
        return sale;
    }

    public void Update(
        string saleNumber,
        DateTime saleDate,
        ExternalIdentity customer,
        ExternalIdentity branch,
        IEnumerable<(ExternalIdentity Product, int Quantity, decimal UnitPrice)> items)
    {
        EnsureNotCancelled();

        SaleNumber = NormalizeSaleNumber(saleNumber);
        SaleDate = saleDate == default ? SaleDate : NormalizeDate(saleDate);
        Customer = customer;
        Branch = branch;
        UpdatedAt = DateTime.UtcNow;

        _items.Clear();
        foreach (var item in items)
            AddItem(item.Product, item.Quantity, item.UnitPrice);

        if (_items.Count == 0)
            throw new DomainException("Sale must contain at least one item");

        RecalculateTotal();
    }

    public void AddItem(ExternalIdentity product, int quantity, decimal unitPrice)
    {
        EnsureNotCancelled();
        var item = new SaleItem(product, quantity, unitPrice);
        item.AttachToSale(Id);
        _items.Add(item);
        RecalculateTotal();
        UpdatedAt = DateTime.UtcNow;
    }

    public void Cancel()
    {
        if (Cancelled)
            throw new DomainException("Sale is already cancelled");

        Cancelled = true;
        foreach (var item in _items.Where(i => !i.Cancelled))
            item.Cancel();

        RecalculateTotal();
        UpdatedAt = DateTime.UtcNow;
    }

    public SaleItem CancelItem(Guid itemId)
    {
        EnsureNotCancelled();

        var item = _items.FirstOrDefault(i => i.Id == itemId)
            ?? throw new DomainException($"Item {itemId} was not found in this sale");

        item.Cancel();
        RecalculateTotal();
        UpdatedAt = DateTime.UtcNow;

        if (_items.All(i => i.Cancelled))
            Cancelled = true;

        return item;
    }

    public ValidationResultDetail Validate()
    {
        var validator = new SaleValidator();
        var result = validator.Validate(this);
        return new ValidationResultDetail
        {
            IsValid = result.IsValid,
            Errors = result.Errors.Select(o => (ValidationErrorDetail)o)
        };
    }

    private void RecalculateTotal()
    {
        TotalAmount = _items.Where(i => !i.Cancelled).Sum(i => i.TotalAmount);
    }

    private void EnsureNotCancelled()
    {
        if (Cancelled)
            throw new DomainException("Cancelled sale cannot be modified");
    }

    private static string NormalizeSaleNumber(string saleNumber)
    {
        if (!string.IsNullOrWhiteSpace(saleNumber))
            return saleNumber.Trim();

        return $"SALE-{DateTime.UtcNow:yyyyMMddHHmmss}-{Guid.NewGuid().ToString()[..8].ToUpperInvariant()}";
    }

    private static DateTime NormalizeDate(DateTime saleDate)
    {
        if (saleDate == default)
            return DateTime.UtcNow;

        return saleDate.Kind switch
        {
            DateTimeKind.Utc => saleDate,
            DateTimeKind.Local => saleDate.ToUniversalTime(),
            _ => DateTime.SpecifyKind(saleDate, DateTimeKind.Utc)
        };
    }
}
