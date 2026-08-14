using Ambev.DeveloperEvaluation.Application.Sales.Common;
using Ambev.DeveloperEvaluation.Domain.Repositories;
using AutoMapper;
using FluentValidation;
using MediatR;

namespace Ambev.DeveloperEvaluation.Application.Sales.ListSales;

public class ListSalesHandler : IRequestHandler<ListSalesCommand, ListSalesResult>
{
    private readonly ISaleRepository _saleRepository;
    private readonly IMapper _mapper;

    public ListSalesHandler(ISaleRepository saleRepository, IMapper mapper)
    {
        _saleRepository = saleRepository;
        _mapper = mapper;
    }

    public async Task<ListSalesResult> Handle(ListSalesCommand request, CancellationToken cancellationToken)
    {
        var validator = new ListSalesValidator();
        var validationResult = await validator.ValidateAsync(request, cancellationToken);

        if (!validationResult.IsValid)
            throw new ValidationException(validationResult.Errors);

        var criteria = new SaleListCriteria
        {
            Page = request.Page,
            Size = request.Size,
            Order = request.Order,
            SaleNumber = request.SaleNumber,
            CustomerName = request.CustomerName,
            BranchName = request.BranchName,
            Cancelled = request.Cancelled,
            MinDate = request.MinDate,
            MaxDate = request.MaxDate,
            MinTotalAmount = request.MinTotalAmount,
            MaxTotalAmount = request.MaxTotalAmount
        };

        var (sales, totalCount) = await _saleRepository.ListAsync(criteria, cancellationToken);

        return new ListSalesResult
        {
            Data = _mapper.Map<IReadOnlyList<SaleResult>>(sales),
            TotalItems = totalCount,
            CurrentPage = request.Page,
            TotalPages = (int)Math.Ceiling(totalCount / (double)request.Size)
        };
    }
}
