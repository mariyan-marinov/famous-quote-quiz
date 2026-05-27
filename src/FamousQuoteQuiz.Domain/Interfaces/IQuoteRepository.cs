using FamousQuoteQuiz.Domain.Common;
using FamousQuoteQuiz.Domain.Entities;

namespace FamousQuoteQuiz.Domain.Interfaces;

public interface IQuoteRepository
{
    Task<Quote?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default);
    Task<IReadOnlyList<Quote>> GetAllAsync(CancellationToken cancellationToken = default);
    Task<Quote> GetRandomAsync(CancellationToken cancellationToken = default);
    Task<Quote?> GetRandomExcludingAsync(IReadOnlyList<Guid> excludeIds, CancellationToken cancellationToken = default);
    Task<IReadOnlyList<Quote>> GetRandomSetAsync(int count, Guid? excludeId = null, CancellationToken cancellationToken = default);
    Task AddAsync(Quote quote, CancellationToken cancellationToken = default);
    void Update(Quote quote);
    void Delete(Quote quote);
    Task<int> GetCountAsync(CancellationToken cancellationToken = default);
    Task<PagedResult<Quote>> GetPagedAsync(PaginatedRequest request, CancellationToken cancellationToken = default);
}
