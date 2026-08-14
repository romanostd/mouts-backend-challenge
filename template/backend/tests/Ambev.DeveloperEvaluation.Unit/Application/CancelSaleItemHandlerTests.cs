using Ambev.DeveloperEvaluation.Application.Sales.CancelSaleItem;
using Ambev.DeveloperEvaluation.Application.Sales.Common;
using Ambev.DeveloperEvaluation.Domain.Repositories;
using Ambev.DeveloperEvaluation.Unit.Domain.Entities.TestData;
using AutoMapper;
using FluentAssertions;
using NSubstitute;
using Xunit;

namespace Ambev.DeveloperEvaluation.Unit.Application;

public class CancelSaleItemHandlerTests
{
    private readonly ISaleRepository _saleRepository;
    private readonly ISaleEventPublisher _eventPublisher;
    private readonly IMapper _mapper;
    private readonly CancelSaleItemHandler _handler;

    public CancelSaleItemHandlerTests()
    {
        _saleRepository = Substitute.For<ISaleRepository>();
        _eventPublisher = Substitute.For<ISaleEventPublisher>();
        _mapper = Substitute.For<IMapper>();
        _handler = new CancelSaleItemHandler(_saleRepository, _eventPublisher, _mapper);
    }

    [Fact(DisplayName = "Given sale with one item When cancelling item Then publishes item and sale cancelled")]
    public async Task Handle_LastItem_PublishesItemAndSaleCancelled()
    {
        var sale = SaleTestData.GenerateValidSale();
        var item = sale.Items.Single();
        _saleRepository.GetByIdAsync(sale.Id, Arg.Any<CancellationToken>()).Returns(sale);
        _mapper.Map<SaleResult>(sale).Returns(new SaleResult { Id = sale.Id, Cancelled = true });

        await _handler.Handle(new CancelSaleItemCommand(sale.Id, item.Id), CancellationToken.None);

        sale.Cancelled.Should().BeTrue();
        await _eventPublisher.Received(1).PublishItemCancelledAsync(sale, item, Arg.Any<CancellationToken>());
        await _eventPublisher.Received(1).PublishSaleCancelledAsync(sale, Arg.Any<CancellationToken>());
    }
}
