using System.ComponentModel.DataAnnotations;

namespace FamousQuoteQuiz.Application.DTOs;

public class QuoteDto
{
    public Guid Id { get; set; }

    public string Text { get; set; } = string.Empty;

    public string Author { get; set; } = string.Empty;

    public DateTime CreatedAt { get; set; }

    public DateTime UpdatedAt { get; set; }

    public string CreatedBy { get; set; } = string.Empty;
}

public class CreateQuoteRequest
{
    /// <example>The only thing we have to fear is fear itself.</example>
    [Required(ErrorMessage = "Quote text is required.")]
    [MaxLength(1000, ErrorMessage = "Quote text cannot exceed 1000 characters.")]
    [MinLength(5, ErrorMessage = "Quote text must be at least 5 characters.")]
    public string Text { get; set; } = string.Empty;

    /// <example>Franklin D. Roosevelt</example>
    [Required(ErrorMessage = "Author is required.")]
    [MaxLength(200, ErrorMessage = "Author cannot exceed 200 characters.")]
    [MinLength(2, ErrorMessage = "Author must be at least 2 characters.")]
    public string Author { get; set; } = string.Empty;

    /// <example>admin</example>
    [MaxLength(100)]
    public string CreatedBy { get; set; } = string.Empty;
}

public class UpdateQuoteRequest
{
    /// <example>To be or not to be, that is the question.</example>
    [MaxLength(1000, ErrorMessage = "Quote text cannot exceed 1000 characters.")]
    [MinLength(5, ErrorMessage = "Quote text must be at least 5 characters.")]
    public string? Text { get; set; }

    /// <example>William Shakespeare</example>
    [MaxLength(200, ErrorMessage = "Author cannot exceed 200 characters.")]
    [MinLength(2, ErrorMessage = "Author must be at least 2 characters.")]
    public string? Author { get; set; }
}
