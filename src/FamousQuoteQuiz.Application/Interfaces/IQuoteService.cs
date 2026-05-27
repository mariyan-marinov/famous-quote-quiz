using FamousQuoteQuiz.Application.DTOs;

namespace FamousQuoteQuiz.Application.Interfaces;

public interface IQuoteService
{
    Task<QuoteDto> GetByIdAsync(Guid id, CancellationToken cancellationToken = default);
    Task<PagedResult<QuoteDto>> GetAllAsync(PaginatedRequest request, CancellationToken cancellationToken = default);
    Task<QuoteDto> CreateAsync(CreateQuoteRequest request, string idempotencyKey, CancellationToken cancellationToken = default);
    Task<QuoteDto> UpdateAsync(Guid id, UpdateQuoteRequest request, CancellationToken cancellationToken = default);
    Task DeleteAsync(Guid id, CancellationToken cancellationToken = default);
}
