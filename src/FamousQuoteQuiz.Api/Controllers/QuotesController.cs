using FamousQuoteQuiz.Application.DTOs;
using FamousQuoteQuiz.Application.Interfaces;
using FamousQuoteQuiz.Domain.Common;
using Microsoft.AspNetCore.Mvc;
using Swashbuckle.AspNetCore.Annotations;

namespace FamousQuoteQuiz.Api.Controllers;

/// <summary>
/// Quote management endpoints.
/// </summary>
[ApiController]
[Route("api/[controller]")]
[Produces("application/json")]

public class QuotesController : ControllerBase
{
    private readonly IQuoteService _quoteService;

    public QuotesController(IQuoteService quoteService)
    {
        _quoteService = quoteService;
    }

    private bool IsAdmin()
    {
        var role = Request.Headers["X-User-Role"].FirstOrDefault();
        return string.Equals(role, "Admin", StringComparison.OrdinalIgnoreCase);
    }

    /// <summary>
    /// Get all quotes with pagination, filtering, and sorting.
    /// </summary>
    [HttpGet]
    [SwaggerOperation(Summary = "List quotes", Description = "Returns paginated list of quotes with optional search, sort, and filter.")]
    [SwaggerResponse(200, "Paginated list of quotes", typeof(PagedResult<QuoteDto>))]
    public async Task<ActionResult<PagedResult<QuoteDto>>> GetAll([FromQuery] PaginatedRequest request, CancellationToken cancellationToken)
    {
        if (!IsAdmin())
            return Forbid();
        var result = await _quoteService.GetAllAsync(request, cancellationToken);
        return Ok(result);
    }

    /// <summary>
    /// Get a quote by ID.
    /// </summary>
    [HttpGet("{id:guid}")]
    [SwaggerOperation(Summary = "Get quote by ID")]
    [SwaggerResponse(200, "Quote found", typeof(QuoteDto))]
    [SwaggerResponse(404, "Quote not found")]
    public async Task<ActionResult<QuoteDto>> GetById(Guid id, CancellationToken cancellationToken)
    {
        if (!IsAdmin())
            return Forbid();
        var quote = await _quoteService.GetByIdAsync(id, cancellationToken);
        return Ok(quote);
    }

    /// <summary>
    /// Create a new quote.
    /// </summary>
    [HttpPost]
    [SwaggerOperation(Summary = "Create a new quote", Description = "Requires Idempotency-Key header.")]
    [SwaggerResponse(201, "Quote created", typeof(QuoteDto))]
    [SwaggerResponse(400, "Validation error")]
    public async Task<ActionResult<QuoteDto>> Create(
        [FromBody] CreateQuoteRequest request,
        [FromHeader(Name = "Idempotency-Key")] string idempotencyKey,
        CancellationToken cancellationToken)
    {
        if (!IsAdmin())
            return Forbid();
        if (string.IsNullOrWhiteSpace(idempotencyKey))
            return BadRequest(new { error = "Idempotency-Key header is required." });

        var quote = await _quoteService.CreateAsync(request, idempotencyKey, cancellationToken);
        return CreatedAtAction(nameof(GetById), new { id = quote.Id }, quote);
    }

    /// <summary>
    /// Update an existing quote.
    /// </summary>
    [HttpPut("{id:guid}")]
    [SwaggerOperation(Summary = "Update quote")]
    [SwaggerResponse(200, "Quote updated", typeof(QuoteDto))]
    [SwaggerResponse(400, "Validation error")]
    [SwaggerResponse(404, "Quote not found")]
    public async Task<ActionResult<QuoteDto>> Update(Guid id, [FromBody] UpdateQuoteRequest request, CancellationToken cancellationToken)
    {
        if (!IsAdmin())
            return Forbid();
        var quote = await _quoteService.UpdateAsync(id, request, cancellationToken);
        return Ok(quote);
    }

    /// <summary>
    /// Delete a quote.
    /// </summary>
    [HttpDelete("{id:guid}")]
    [SwaggerOperation(Summary = "Delete quote")]
    [SwaggerResponse(204, "Quote deleted")]
    [SwaggerResponse(404, "Quote not found")]
    public async Task<IActionResult> Delete(Guid id, CancellationToken cancellationToken)
    {
        if (!IsAdmin())
            return Forbid();
        await _quoteService.DeleteAsync(id, cancellationToken);
        return NoContent();
    }

    // Future extension: Caching with IMemoryCache or distributed cache (Redis)
    // would greatly improve performance for quote listings, especially read-heavy workloads.
}
