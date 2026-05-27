using FamousQuoteQuiz.Domain.Common;
using FamousQuoteQuiz.Domain.Entities;
using FamousQuoteQuiz.Domain.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace FamousQuoteQuiz.Infrastructure.Repositories;

public class QuoteRepository : IQuoteRepository
{
    private readonly Data.AppDbContext _context;

    public QuoteRepository(Data.AppDbContext context)
    {
        _context = context;
    }

    public async Task<Quote?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default)
    {
        return await _context.Quotes.FindAsync(new object[] { id }, cancellationToken);
    }

    public async Task<IReadOnlyList<Quote>> GetAllAsync(CancellationToken cancellationToken = default)
    {
        return await _context.Quotes.OrderBy(q => q.Author).ToListAsync(cancellationToken);
    }

    public async Task<Quote> GetRandomAsync(CancellationToken cancellationToken = default)
    {
        var count = await _context.Quotes.CountAsync(cancellationToken);
        var skip = Random.Shared.Next(count);
        return await _context.Quotes.Skip(skip).FirstAsync(cancellationToken);
    }

    public async Task<Quote?> GetRandomExcludingAsync(IReadOnlyList<Guid> excludeIds, CancellationToken cancellationToken = default)
    {
        var query = _context.Quotes.AsQueryable();

        if (excludeIds.Count > 0)
            query = query.Where(q => !excludeIds.Contains(q.Id));

        var count = await query.CountAsync(cancellationToken);
        if (count == 0)
            return null;

        var skip = Random.Shared.Next(count);
        return await query.Skip(skip).FirstAsync(cancellationToken);
    }

    public async Task<IReadOnlyList<Quote>> GetRandomSetAsync(int count, Guid? excludeId = null, CancellationToken cancellationToken = default)
    {
        var query = _context.Quotes.AsQueryable();

        if (excludeId.HasValue)
            query = query.Where(q => q.Id != excludeId.Value);

        // SQLite-compatible random ordering
        return await query
            .OrderBy(q => EF.Functions.Random())
            .Take(count)
            .ToListAsync(cancellationToken);
    }

    public async Task AddAsync(Quote quote, CancellationToken cancellationToken = default)
    {
        await _context.Quotes.AddAsync(quote, cancellationToken);
    }

    public void Update(Quote quote)
    {
        _context.Quotes.Update(quote);
    }

    public void Delete(Quote quote)
    {
        _context.Quotes.Remove(quote);
    }

    public async Task<int> GetCountAsync(CancellationToken cancellationToken = default)
    {
        return await _context.Quotes.CountAsync(cancellationToken);
    }

    public async Task<PagedResult<Quote>> GetPagedAsync(PaginatedRequest request, CancellationToken cancellationToken = default)
    {
        var query = _context.Quotes.AsQueryable();

        if (!string.IsNullOrWhiteSpace(request.Search))
        {
            var search = request.Search;
            query = query.Where(q =>
                q.Text.Contains(search) ||
                q.Author.Contains(search));
        }

        query = (request.SortBy?.ToLowerInvariant()) switch
        {
            "text" => request.SortDir == "asc"
                ? query.OrderBy(q => q.Text)
                : query.OrderByDescending(q => q.Text),
            "author" => request.SortDir == "asc"
                ? query.OrderBy(q => q.Author)
                : query.OrderByDescending(q => q.Author),
            _ => request.SortDir == "asc"
                ? query.OrderBy(q => q.CreatedAt)
                : query.OrderByDescending(q => q.CreatedAt),
        };

        var totalCount = await query.CountAsync(cancellationToken);
        var items = await query
            .Skip((request.Page - 1) * request.PageSize)
            .Take(request.PageSize)
            .ToListAsync(cancellationToken);

        return new PagedResult<Quote>
        {
            Items = items,
            Page = request.Page,
            PageSize = request.PageSize,
            TotalCount = totalCount
        };
    }
}
