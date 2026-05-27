using FamousQuoteQuiz.Domain.Common;
using FamousQuoteQuiz.Domain.Entities;
using FamousQuoteQuiz.Domain.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace FamousQuoteQuiz.Infrastructure.Repositories;

public class UserGameAnswerRepository : IUserGameAnswerRepository
{
    private readonly Data.AppDbContext _context;

    public UserGameAnswerRepository(Data.AppDbContext context)
    {
        _context = context;
    }

    public async Task<UserGameAnswer?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default)
    {
        return await _context.UserGameAnswers
            .Include(a => a.Quote)
            .FirstOrDefaultAsync(a => a.Id == id, cancellationToken);
    }

    public async Task<IReadOnlyList<UserGameAnswer>> GetByUserIdAsync(Guid userId, CancellationToken cancellationToken = default)
    {
        return await _context.UserGameAnswers
            .Include(a => a.Quote)
            .Where(a => a.UserId == userId)
            .OrderByDescending(a => a.AnsweredAt)
            .ToListAsync(cancellationToken);
    }

    public async Task<IReadOnlyList<UserGameAnswer>> GetByQuoteIdAsync(Guid quoteId, CancellationToken cancellationToken = default)
    {
        return await _context.UserGameAnswers
            .Include(a => a.User)
            .Where(a => a.QuoteId == quoteId)
            .OrderByDescending(a => a.AnsweredAt)
            .ToListAsync(cancellationToken);
    }

    public async Task AddAsync(UserGameAnswer answer, CancellationToken cancellationToken = default)
    {
        await _context.UserGameAnswers.AddAsync(answer, cancellationToken);
    }

    public async Task<IReadOnlyList<Guid>> GetAnsweredQuoteIdsAsync(Guid userId, CancellationToken cancellationToken = default)
    {
        return await _context.UserGameAnswers
            .Where(a => a.UserId == userId)
            .Select(a => a.QuoteId)
            .Distinct()
            .ToListAsync(cancellationToken);
    }

    public async Task<int> GetCountByUserIdAsync(Guid userId, CancellationToken cancellationToken = default)
    {
        return await _context.UserGameAnswers
            .CountAsync(a => a.UserId == userId, cancellationToken);
    }

    public async Task<PagedResult<UserGameAnswer>> GetPagedByUserIdAsync(Guid userId, PaginatedRequest request, CancellationToken cancellationToken = default)
    {
        var query = _context.UserGameAnswers
            .Include(a => a.Quote)
            .Where(a => a.UserId == userId);

        if (!string.IsNullOrWhiteSpace(request.Search))
        {
            var search = request.Search;
            query = query.Where(a =>
                (a.Quote != null && a.Quote.Text.Contains(search)) ||
                (a.Quote != null && a.Quote.Author.Contains(search)) ||
                a.SelectedAnswer.Contains(search));
        }

        query = (request.SortBy?.ToLowerInvariant()) switch
        {
            "iscorrect" => request.SortDir == "asc"
                ? query.OrderBy(a => a.IsCorrect)
                : query.OrderByDescending(a => a.IsCorrect),
            "quotetext" => request.SortDir == "asc"
                ? query.OrderBy(a => a.Quote!.Text)
                : query.OrderByDescending(a => a.Quote!.Text),
            _ => request.SortDir == "asc"
                ? query.OrderBy(a => a.AnsweredAt)
                : query.OrderByDescending(a => a.AnsweredAt),
        };

        var totalCount = await query.CountAsync(cancellationToken);
        var items = await query
            .Skip((request.Page - 1) * request.PageSize)
            .Take(request.PageSize)
            .ToListAsync(cancellationToken);

        return new PagedResult<UserGameAnswer>
        {
            Items = items,
            Page = request.Page,
            PageSize = request.PageSize,
            TotalCount = totalCount
        };
    }
}
