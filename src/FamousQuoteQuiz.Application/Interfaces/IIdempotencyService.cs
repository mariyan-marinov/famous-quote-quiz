namespace FamousQuoteQuiz.Application.Interfaces;

/// <summary>
/// Service for checking idempotency keys to prevent duplicate operations.
/// </summary>
public interface IIdempotencyService
{
    Task<bool> ExistsAsync(string key, CancellationToken cancellationToken = default);
    Task<T?> GetResultAsync<T>(string key, CancellationToken cancellationToken = default) where T : class;
    Task SaveResultAsync<T>(string key, T result, CancellationToken cancellationToken = default) where T : class;
}
