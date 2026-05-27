using FamousQuoteQuiz.Domain.Enums;

namespace FamousQuoteQuiz.Domain.Entities;

public class UserGameAnswer : BaseEntity
{
    public Guid UserId { get; set; }
    public Guid QuoteId { get; set; }
    public string SelectedAnswer { get; set; } = string.Empty;
    public bool IsCorrect { get; set; }
    public DateTime AnsweredAt { get; set; }
    public GameMode Mode { get; set; }

    // Navigation
    public User User { get; set; } = null!;
    public Quote Quote { get; set; } = null!;
}
