namespace FamousQuoteQuiz.Infrastructure.Data;

/// <summary>
/// Stores idempotency keys and their associated results.
/// </summary>
public class IdempotencyRecord
{
    public string Key { get; set; } = string.Empty;
    public string ResultJson { get; set; } = string.Empty;
    public DateTime CreatedAt { get; set; }
}
