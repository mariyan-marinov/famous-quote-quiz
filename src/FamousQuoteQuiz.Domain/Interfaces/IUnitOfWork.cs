namespace FamousQuoteQuiz.Domain.Interfaces;

/// <summary>
/// Unit of Work pattern for transactional consistency.
/// </summary>
public interface IUnitOfWork
{
    Task<int> SaveChangesAsync(CancellationToken cancellationToken = default);
}
