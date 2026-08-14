using Ambev.DeveloperEvaluation.Domain.Entities;

namespace Ambev.DeveloperEvaluation.Application.Sales.Common;

public interface ISaleEventPublisher
{
    Task PublishSaleCreatedAsync(Sale sale, CancellationToken cancellationToken = default);
    Task PublishSaleModifiedAsync(Sale sale, CancellationToken cancellationToken = default);
    Task PublishSaleCancelledAsync(Sale sale, CancellationToken cancellationToken = default);
    Task PublishItemCancelledAsync(Sale sale, SaleItem item, CancellationToken cancellationToken = default);
}
