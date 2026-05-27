using FamousQuoteQuiz.Domain.Common;
using FamousQuoteQuiz.Domain.Entities;

namespace FamousQuoteQuiz.Domain.Interfaces;

public interface IUserGameAnswerRepository
{
    Task<UserGameAnswer?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default);
    Task<IReadOnlyList<UserGameAnswer>> GetByUserIdAsync(Guid userId, CancellationToken cancellationToken = default);
    Task<IReadOnlyList<UserGameAnswer>> GetByQuoteIdAsync(Guid quoteId, CancellationToken cancellationToken = default);
    Task AddAsync(UserGameAnswer answer, CancellationToken cancellationToken = default);
    Task<IReadOnlyList<Guid>> GetAnsweredQuoteIdsAsync(Guid userId, CancellationToken cancellationToken = default);
    Task<int> GetCountByUserIdAsync(Guid userId, CancellationToken cancellationToken = default);
    Task<PagedResult<UserGameAnswer>> GetPagedByUserIdAsync(Guid userId, PaginatedRequest request, CancellationToken cancellationToken = default);
}
