using Ambev.DeveloperEvaluation.Application.Sales.Common;
using Ambev.DeveloperEvaluation.Application.Sales.UpdateSale;
using Ambev.DeveloperEvaluation.Domain.Entities;
using Ambev.DeveloperEvaluation.Domain.Repositories;
using Ambev.DeveloperEvaluation.Unit.Domain.Entities.TestData;
using AutoMapper;
using FluentAssertions;
using NSubstitute;
using Xunit;

namespace Ambev.DeveloperEvaluation.Unit.Application;

public class UpdateSaleHandlerTests
{
    private readonly ISaleRepository _saleRepository;
    private readonly ISaleEventPublisher _eventPublisher;
    private readonly IMapper _mapper;
    private readonly UpdateSaleHandler _handler;

    public UpdateSaleHandlerTests()
    {
        _saleRepository = Substitute.For<ISaleRepository>();
        _eventPublisher = Substitute.For<ISaleEventPublisher>();
        _mapper = Substitute.For<IMapper>();
        _handler = new UpdateSaleHandler(_saleRepository, _eventPublisher, _mapper);
    }

    [Fact(DisplayName = "Given existing sale When updating Then publishes SaleModified")]
    public async Task Handle_ExistingSale_UpdatesAndPublishesEvent()
    {
        var sale = SaleTestData.GenerateValidSale(quantity: 4, unitPrice: 10m);
        var command = new UpdateSaleCommand
        {
            Id = sale.Id,
            SaleNumber = sale.SaleNumber,
            SaleDate = sale.SaleDate,
            CustomerId = sale.Customer.Id,
            CustomerName = sale.Customer.Name,
            BranchId = sale.Branch.Id,
            BranchName = sale.Branch.Name,
            Items =
            [
                new SaleItemInput
                {
                    ProductId = Guid.NewGuid(),
                    ProductName = "Updated Product",
                    Quantity = 10,
                    UnitPrice = 20m
                }
            ]
        };

        _saleRepository.GetByIdAsync(sale.Id, Arg.Any<CancellationToken>()).Returns(sale);
        _mapper.Map<SaleResult>(Arg.Any<Sale>()).Returns(callInfo => new SaleResult
        {
            Id = callInfo.Arg<Sale>().Id,
            TotalAmount = callInfo.Arg<Sale>().TotalAmount
        });

        var result = await _handler.Handle(command, CancellationToken.None);

        result.TotalAmount.Should().Be(160m);
        await _saleRepository.Received(1).UpdateAsync(sale, Arg.Any<CancellationToken>());
        await _eventPublisher.Received(1).PublishSaleModifiedAsync(sale, Arg.Any<CancellationToken>());
    }

    [Fact(DisplayName = "Given unknown sale When updating Then throws not found")]
    public async Task Handle_UnknownSale_ThrowsKeyNotFoundException()
    {
        var command = new UpdateSaleCommand
        {
            Id = Guid.NewGuid(),
            CustomerId = Guid.NewGuid(),
            CustomerName = "Customer",
            BranchId = Guid.NewGuid(),
            BranchName = "Branch",
            Items =
            [
                new SaleItemInput
                {
                    ProductId = Guid.NewGuid(),
                    ProductName = "Product",
                    Quantity = 4,
                    UnitPrice = 10m
                }
            ]
        };
        _saleRepository.GetByIdAsync(command.Id, Arg.Any<CancellationToken>()).Returns((Sale?)null);

        var act = () => _handler.Handle(command, CancellationToken.None);

        await act.Should().ThrowAsync<KeyNotFoundException>();
    }
}
