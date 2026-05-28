using FamousQuoteQuiz.Domain.Enums;

namespace FamousQuoteQuiz.Domain.Entities;

public class User : BaseEntity
{
    public string Username { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public bool IsActive { get; set; } = true;

    public UserRole Role { get; set; } = UserRole.User;

    // Navigation
    public ICollection<UserGameAnswer> GameAnswers { get; set; } = new List<UserGameAnswer>();
}
