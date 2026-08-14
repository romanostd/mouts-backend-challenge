using Ambev.DeveloperEvaluation.Domain.Entities;
using Microsoft.Extensions.Logging;

namespace Ambev.DeveloperEvaluation.Application.Sales.Common;

public class LoggingSaleEventPublisher : ISaleEventPublisher
{
    private readonly ILogger<LoggingSaleEventPublisher> _logger;

    public LoggingSaleEventPublisher(ILogger<LoggingSaleEventPublisher> logger)
    {
        _logger = logger;
    }

    public Task PublishSaleCreatedAsync(Sale sale, CancellationToken cancellationToken = default)
    {
        _logger.LogInformation(
            "SaleCreated | SaleId: {SaleId} | SaleNumber: {SaleNumber} | Customer: {CustomerName} | TotalAmount: {TotalAmount}",
            sale.Id,
            sale.SaleNumber,
            sale.Customer.Name,
            sale.TotalAmount);
        return Task.CompletedTask;
    }

    public Task PublishSaleModifiedAsync(Sale sale, CancellationToken cancellationToken = default)
    {
        _logger.LogInformation(
            "SaleModified | SaleId: {SaleId} | SaleNumber: {SaleNumber} | TotalAmount: {TotalAmount}",
            sale.Id,
            sale.SaleNumber,
            sale.TotalAmount);
        return Task.CompletedTask;
    }

    public Task PublishSaleCancelledAsync(Sale sale, CancellationToken cancellationToken = default)
    {
        _logger.LogInformation(
            "SaleCancelled | SaleId: {SaleId} | SaleNumber: {SaleNumber}",
            sale.Id,
            sale.SaleNumber);
        return Task.CompletedTask;
    }

    public Task PublishItemCancelledAsync(Sale sale, SaleItem item, CancellationToken cancellationToken = default)
    {
        _logger.LogInformation(
            "ItemCancelled | SaleId: {SaleId} | ItemId: {ItemId} | Product: {ProductName} | SaleCancelled: {SaleCancelled}",
            sale.Id,
            item.Id,
            item.Product.Name,
            sale.Cancelled);
        return Task.CompletedTask;
    }
}
