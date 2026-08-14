namespace Ambev.DeveloperEvaluation.Application.Sales.Common;

public class SaleResult
{
    public Guid Id { get; set; }
    public string SaleNumber { get; set; } = string.Empty;
    public DateTime SaleDate { get; set; }
    public ExternalIdentityResult Customer { get; set; } = new();
    public ExternalIdentityResult Branch { get; set; } = new();
    public decimal TotalAmount { get; set; }
    public bool Cancelled { get; set; }
    public IReadOnlyList<SaleItemResult> Items { get; set; } = [];
}

public class SaleItemResult
{
    public Guid Id { get; set; }
    public ExternalIdentityResult Product { get; set; } = new();
    public int Quantity { get; set; }
    public decimal UnitPrice { get; set; }
    public decimal Discount { get; set; }
    public decimal TotalAmount { get; set; }
    public bool Cancelled { get; set; }
}

public class ExternalIdentityResult
{
    public Guid Id { get; set; }
    public string Name { get; set; } = string.Empty;
}
