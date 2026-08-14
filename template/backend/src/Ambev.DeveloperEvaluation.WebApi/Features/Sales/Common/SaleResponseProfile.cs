using Ambev.DeveloperEvaluation.Application.Sales.Common;
using AutoMapper;

namespace Ambev.DeveloperEvaluation.WebApi.Features.Sales.Common;

public class SaleResponseProfile : Profile
{
    public SaleResponseProfile()
    {
        CreateMap<ExternalIdentityResult, ExternalIdentityResponse>();
        CreateMap<SaleItemResult, SaleItemResponse>();
        CreateMap<SaleResult, SaleResponse>();
        CreateMap<SaleItemRequest, SaleItemInput>();
    }
}
