namespace FamousQuoteQuiz.Domain.Entities;

public class User : BaseEntity
{
    public string Username { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public bool IsActive { get; set; } = true;

    // Navigation
    public ICollection<UserGameAnswer> GameAnswers { get; set; } = new List<UserGameAnswer>();
}
