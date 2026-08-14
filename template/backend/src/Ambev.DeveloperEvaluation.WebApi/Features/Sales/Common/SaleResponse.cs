namespace Ambev.DeveloperEvaluation.WebApi.Features.Sales.Common;

public class SaleResponse
{
    public Guid Id { get; set; }
    public string SaleNumber { get; set; } = string.Empty;
    public DateTime SaleDate { get; set; }
    public ExternalIdentityResponse Customer { get; set; } = new();
    public ExternalIdentityResponse Branch { get; set; } = new();
    public decimal TotalAmount { get; set; }
    public bool Cancelled { get; set; }
    public IReadOnlyList<SaleItemResponse> Items { get; set; } = [];
}

public class SaleItemResponse
{
    public Guid Id { get; set; }
    public ExternalIdentityResponse Product { get; set; } = new();
    public int Quantity { get; set; }
    public decimal UnitPrice { get; set; }
    public decimal Discount { get; set; }
    public decimal TotalAmount { get; set; }
    public bool Cancelled { get; set; }
}

public class ExternalIdentityResponse
{
    public Guid Id { get; set; }
    public string Name { get; set; } = string.Empty;
}
