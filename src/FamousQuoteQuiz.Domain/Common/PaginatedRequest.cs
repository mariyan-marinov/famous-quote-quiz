using System.ComponentModel.DataAnnotations;

namespace FamousQuoteQuiz.Domain.Common;

/// <summary>
/// Common pagination, sorting, and filtering parameters.
/// </summary>
public class PaginatedRequest
{
    /// <example>1</example>
    [Range(1, int.MaxValue)]
    public int Page { get; set; } = 1;

    /// <example>10</example>
    [Range(1, 100)]
    public int PageSize { get; set; } = 10;

    /// <example>createdAt</example>
    public string? SortBy { get; set; }

    /// <example>desc</example>
    [RegularExpression("^(asc|desc)$", ErrorMessage = "SortDir must be 'asc' or 'desc'.")]
    public string SortDir { get; set; } = "desc";

    /// <example></example>
    public string? Search { get; set; }
}
