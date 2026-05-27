namespace FamousQuoteQuiz.Domain.Entities;

public class Quote : BaseEntity
{
    public string Text { get; set; } = string.Empty;
    public string Author { get; set; } = string.Empty;

    // Navigation
    public ICollection<UserGameAnswer> GameAnswers { get; set; } = new List<UserGameAnswer>();
}
