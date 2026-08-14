using Ambev.DeveloperEvaluation.Domain.Entities;
using Ambev.DeveloperEvaluation.Domain.Repositories;
using Microsoft.EntityFrameworkCore;

namespace Ambev.DeveloperEvaluation.ORM.Repositories;

public class SaleRepository : ISaleRepository
{
    private readonly DefaultContext _context;

    public SaleRepository(DefaultContext context)
    {
        _context = context;
    }

    public async Task<Sale> CreateAsync(Sale sale, CancellationToken cancellationToken = default)
    {
        await _context.Sales.AddAsync(sale, cancellationToken);
        await _context.SaveChangesAsync(cancellationToken);
        return sale;
    }

    public async Task<Sale?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default)
    {
        return await _context.Sales
            .Include(sale => sale.Items)
            .FirstOrDefaultAsync(sale => sale.Id == id, cancellationToken);
    }

    public async Task<Sale?> GetBySaleNumberAsync(string saleNumber, CancellationToken cancellationToken = default)
    {
        return await _context.Sales
            .Include(sale => sale.Items)
            .FirstOrDefaultAsync(sale => sale.SaleNumber == saleNumber, cancellationToken);
    }

    public async Task<(IReadOnlyList<Sale> Sales, int TotalCount)> ListAsync(
        SaleListCriteria criteria,
        CancellationToken cancellationToken = default)
    {
        var query = _context.Sales
            .Include(sale => sale.Items)
            .AsQueryable();

        query = ApplyFilters(query, criteria);
        query = ApplyOrdering(query, criteria.Order);

        var totalCount = await query.CountAsync(cancellationToken);
        var page = criteria.Page < 1 ? 1 : criteria.Page;
        var size = criteria.Size < 1 ? 10 : criteria.Size;

        var sales = await query
            .Skip((page - 1) * size)
            .Take(size)
            .ToListAsync(cancellationToken);

        return (sales, totalCount);
    }

    public async Task UpdateAsync(Sale sale, CancellationToken cancellationToken = default)
    {
        await _context.SaleItems
            .Where(item => item.SaleId == sale.Id)
            .ExecuteDeleteAsync(cancellationToken);

        await _context.Sales
            .Where(s => s.Id == sale.Id)
            .ExecuteUpdateAsync(setters => setters
                .SetProperty(s => s.SaleNumber, sale.SaleNumber)
                .SetProperty(s => s.SaleDate, sale.SaleDate)
                .SetProperty(s => s.TotalAmount, sale.TotalAmount)
                .SetProperty(s => s.Cancelled, sale.Cancelled)
                .SetProperty(s => s.UpdatedAt, sale.UpdatedAt)
                .SetProperty(s => s.Customer.Id, sale.Customer.Id)
                .SetProperty(s => s.Customer.Name, sale.Customer.Name)
                .SetProperty(s => s.Branch.Id, sale.Branch.Id)
                .SetProperty(s => s.Branch.Name, sale.Branch.Name),
                cancellationToken);

        _context.ChangeTracker.Clear();

        foreach (var item in sale.Items)
            _context.SaleItems.Add(item);

        await _context.SaveChangesAsync(cancellationToken);
    }

    private static IQueryable<Sale> ApplyFilters(IQueryable<Sale> query, SaleListCriteria criteria)
    {
        if (!string.IsNullOrWhiteSpace(criteria.SaleNumber))
        {
            var (term, mode) = ParseWildcard(criteria.SaleNumber);
            query = mode switch
            {
                WildcardMode.Contains => query.Where(sale => sale.SaleNumber.ToLower().Contains(term)),
                WildcardMode.StartsWith => query.Where(sale => sale.SaleNumber.ToLower().StartsWith(term)),
                WildcardMode.EndsWith => query.Where(sale => sale.SaleNumber.ToLower().EndsWith(term)),
                _ => query.Where(sale => sale.SaleNumber.ToLower() == term)
            };
        }

        if (!string.IsNullOrWhiteSpace(criteria.CustomerName))
        {
            var (term, mode) = ParseWildcard(criteria.CustomerName);
            query = mode switch
            {
                WildcardMode.Contains => query.Where(sale => sale.Customer.Name.ToLower().Contains(term)),
                WildcardMode.StartsWith => query.Where(sale => sale.Customer.Name.ToLower().StartsWith(term)),
                WildcardMode.EndsWith => query.Where(sale => sale.Customer.Name.ToLower().EndsWith(term)),
                _ => query.Where(sale => sale.Customer.Name.ToLower() == term)
            };
        }

        if (!string.IsNullOrWhiteSpace(criteria.BranchName))
        {
            var (term, mode) = ParseWildcard(criteria.BranchName);
            query = mode switch
            {
                WildcardMode.Contains => query.Where(sale => sale.Branch.Name.ToLower().Contains(term)),
                WildcardMode.StartsWith => query.Where(sale => sale.Branch.Name.ToLower().StartsWith(term)),
                WildcardMode.EndsWith => query.Where(sale => sale.Branch.Name.ToLower().EndsWith(term)),
                _ => query.Where(sale => sale.Branch.Name.ToLower() == term)
            };
        }

        if (criteria.Cancelled.HasValue)
            query = query.Where(sale => sale.Cancelled == criteria.Cancelled.Value);

        if (criteria.MinDate.HasValue)
            query = query.Where(sale => sale.SaleDate >= criteria.MinDate.Value);

        if (criteria.MaxDate.HasValue)
            query = query.Where(sale => sale.SaleDate <= criteria.MaxDate.Value);

        if (criteria.MinTotalAmount.HasValue)
            query = query.Where(sale => sale.TotalAmount >= criteria.MinTotalAmount.Value);

        if (criteria.MaxTotalAmount.HasValue)
            query = query.Where(sale => sale.TotalAmount <= criteria.MaxTotalAmount.Value);

        return query;
    }

    private static IQueryable<Sale> ApplyOrdering(IQueryable<Sale> query, string? order)
    {
        if (string.IsNullOrWhiteSpace(order))
            return query.OrderByDescending(sale => sale.SaleDate);

        var segments = order
            .Replace("\"", string.Empty)
            .Split(',', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries);

        IOrderedQueryable<Sale>? orderedQuery = null;

        foreach (var segment in segments)
        {
            var parts = segment.Split(' ', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries);
            var field = parts[0].ToLowerInvariant();
            var descending = parts.Length > 1 && parts[1].Equals("desc", StringComparison.OrdinalIgnoreCase);
            orderedQuery = ApplyOrderSegment(query, orderedQuery, field, descending);
        }

        return orderedQuery ?? query.OrderByDescending(sale => sale.SaleDate);
    }

    private static IOrderedQueryable<Sale> ApplyOrderSegment(
        IQueryable<Sale> query,
        IOrderedQueryable<Sale>? orderedQuery,
        string field,
        bool descending)
    {
        if (orderedQuery == null)
        {
            return field switch
            {
                "salenumber" => descending ? query.OrderByDescending(sale => sale.SaleNumber) : query.OrderBy(sale => sale.SaleNumber),
                "saledate" => descending ? query.OrderByDescending(sale => sale.SaleDate) : query.OrderBy(sale => sale.SaleDate),
                "customername" => descending ? query.OrderByDescending(sale => sale.Customer.Name) : query.OrderBy(sale => sale.Customer.Name),
                "branchname" => descending ? query.OrderByDescending(sale => sale.Branch.Name) : query.OrderBy(sale => sale.Branch.Name),
                "totalamount" => descending ? query.OrderByDescending(sale => sale.TotalAmount) : query.OrderBy(sale => sale.TotalAmount),
                "cancelled" => descending ? query.OrderByDescending(sale => sale.Cancelled) : query.OrderBy(sale => sale.Cancelled),
                _ => query.OrderByDescending(sale => sale.SaleDate)
            };
        }

        return field switch
        {
            "salenumber" => descending ? orderedQuery.ThenByDescending(sale => sale.SaleNumber) : orderedQuery.ThenBy(sale => sale.SaleNumber),
            "saledate" => descending ? orderedQuery.ThenByDescending(sale => sale.SaleDate) : orderedQuery.ThenBy(sale => sale.SaleDate),
            "customername" => descending ? orderedQuery.ThenByDescending(sale => sale.Customer.Name) : orderedQuery.ThenBy(sale => sale.Customer.Name),
            "branchname" => descending ? orderedQuery.ThenByDescending(sale => sale.Branch.Name) : orderedQuery.ThenBy(sale => sale.Branch.Name),
            "totalamount" => descending ? orderedQuery.ThenByDescending(sale => sale.TotalAmount) : orderedQuery.ThenBy(sale => sale.TotalAmount),
            "cancelled" => descending ? orderedQuery.ThenByDescending(sale => sale.Cancelled) : orderedQuery.ThenBy(sale => sale.Cancelled),
            _ => orderedQuery
        };
    }

    private static (string Term, WildcardMode Mode) ParseWildcard(string value)
    {
        var trimmed = value.Trim().ToLowerInvariant();
        var starts = trimmed.StartsWith('*');
        var ends = trimmed.EndsWith('*');
        var term = trimmed.Trim('*');

        if (starts && ends)
            return (term, WildcardMode.Contains);

        if (ends)
            return (term, WildcardMode.StartsWith);

        if (starts)
            return (term, WildcardMode.EndsWith);

        return (term, WildcardMode.Equals);
    }

    private enum WildcardMode
    {
        Equals,
        Contains,
        StartsWith,
        EndsWith
    }
}
