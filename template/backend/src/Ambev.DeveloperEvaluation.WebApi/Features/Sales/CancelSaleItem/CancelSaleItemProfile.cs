using AutoMapper;

namespace Ambev.DeveloperEvaluation.WebApi.Features.Sales.CancelSaleItem;

public class CancelSaleItemProfile : Profile
{
    public CancelSaleItemProfile()
    {
        CreateMap<CancelSaleItemRequest, Application.Sales.CancelSaleItem.CancelSaleItemCommand>()
            .ConstructUsing(request => new Application.Sales.CancelSaleItem.CancelSaleItemCommand(request.SaleId, request.ItemId));
    }
}
