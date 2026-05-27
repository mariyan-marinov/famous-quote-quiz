using System.ComponentModel.DataAnnotations;

namespace FamousQuoteQuiz.Application.DTOs;

public enum GameMode
{
    Binary = 0,
    MultipleChoice = 1
}

public class GameQuestionDto
{
    public Guid QuoteId { get; set; }

    public string QuoteText { get; set; } = string.Empty;

    public List<string> Options { get; set; } = new();

    public GameMode Mode { get; set; }
}

public class SubmitAnswerRequest
{
    /// <example>550e8400-e29b-41d4-a716-446655440000</example>
    [Required(ErrorMessage = "UserId is required.")]
    public Guid UserId { get; set; }

    /// <example>660e8400-e29b-41d4-a716-446655440001</example>
    [Required(ErrorMessage = "QuoteId is required.")]
    public Guid QuoteId { get; set; }

    /// <example>Albert Einstein</example>
    [Required(ErrorMessage = "SelectedAnswer is required.")]
    [MaxLength(200, ErrorMessage = "SelectedAnswer cannot exceed 200 characters.")]
    public string SelectedAnswer { get; set; } = string.Empty;

    public GameMode Mode { get; set; }

    public string? SuggestedAuthor { get; set; }
}

public class GameAnswerResultDto
{
    public bool IsCorrect { get; set; }

    public string CorrectAnswer { get; set; } = string.Empty;

    public string Message { get; set; } = string.Empty;
}

public class UserGameAnswerDto
{
    public Guid Id { get; set; }
    public Guid QuoteId { get; set; }
    public string QuoteText { get; set; } = string.Empty;
    public string SelectedAnswer { get; set; } = string.Empty;
    public string CorrectAnswer { get; set; } = string.Empty;
    public bool IsCorrect { get; set; }
    public DateTime AnsweredAt { get; set; }
    public GameMode Mode { get; set; }
}
