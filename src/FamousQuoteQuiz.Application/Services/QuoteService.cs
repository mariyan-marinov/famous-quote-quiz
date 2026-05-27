using FamousQuoteQuiz.Application.DTOs;
using FamousQuoteQuiz.Application.Exceptions;
using FamousQuoteQuiz.Application.Interfaces;
using FamousQuoteQuiz.Domain.Common;
using FamousQuoteQuiz.Domain.Entities;
using FamousQuoteQuiz.Domain.Interfaces;
using Microsoft.Extensions.Logging;

namespace FamousQuoteQuiz.Application.Services;

public class QuoteService : IQuoteService
{
    private readonly IQuoteRepository _quoteRepository;
    private readonly IUnitOfWork _unitOfWork;
    private readonly IIdempotencyService _idempotencyService;
    private readonly ILogger<QuoteService> _logger;

    public QuoteService(
        IQuoteRepository quoteRepository,
        IUnitOfWork unitOfWork,
        IIdempotencyService idempotencyService,
        ILogger<QuoteService> logger)
    {
        _quoteRepository = quoteRepository;
        _unitOfWork = unitOfWork;
        _idempotencyService = idempotencyService;
        _logger = logger;
    }

    public async Task<QuoteDto> GetByIdAsync(Guid id, CancellationToken cancellationToken = default)
    {
        var quote = await _quoteRepository.GetByIdAsync(id, cancellationToken)
            ?? throw new NotFoundException(nameof(Quote), id);

        return MapToDto(quote);
    }

    public async Task<PagedResult<QuoteDto>> GetAllAsync(PaginatedRequest request, CancellationToken cancellationToken = default)
    {
        var pagedQuotes = await _quoteRepository.GetPagedAsync(request, cancellationToken);

        return new PagedResult<QuoteDto>
        {
            Items = pagedQuotes.Items.Select(MapToDto).ToList(),
            Page = pagedQuotes.Page,
            PageSize = pagedQuotes.PageSize,
            TotalCount = pagedQuotes.TotalCount
        };
    }

    public async Task<QuoteDto> CreateAsync(CreateQuoteRequest request, string idempotencyKey, CancellationToken cancellationToken = default)
    {
        var existing = await _idempotencyService.GetResultAsync<QuoteDto>(idempotencyKey, cancellationToken);
        if (existing is not null)
        {
            _logger.LogInformation("Idempotent request detected for key {Key}, returning cached result", idempotencyKey);
            return existing;
        }

        var now = DateTime.UtcNow;
        var quote = new Quote
        {
            Id = Guid.NewGuid(),
            Text = request.Text,
            Author = request.Author,
            CreatedAt = now,
            UpdatedAt = now,
            CreatedBy = request.CreatedBy
        };

        await _quoteRepository.AddAsync(quote, cancellationToken);

        var dto = MapToDto(quote);
        await _idempotencyService.SaveResultAsync(idempotencyKey, dto, cancellationToken);
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        _logger.LogInformation("Created quote {QuoteId} by {Author}", quote.Id, quote.Author);
        return dto;
    }

    public async Task<QuoteDto> UpdateAsync(Guid id, UpdateQuoteRequest request, CancellationToken cancellationToken = default)
    {
        var quote = await _quoteRepository.GetByIdAsync(id, cancellationToken)
            ?? throw new NotFoundException(nameof(Quote), id);

        if (request.Text is not null)
            quote.Text = request.Text;

        if (request.Author is not null)
            quote.Author = request.Author;

        quote.UpdatedAt = DateTime.UtcNow;
        _quoteRepository.Update(quote);
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        _logger.LogInformation("Updated quote {QuoteId}", quote.Id);
        return MapToDto(quote);
    }

    public async Task DeleteAsync(Guid id, CancellationToken cancellationToken = default)
    {
        var quote = await _quoteRepository.GetByIdAsync(id, cancellationToken)
            ?? throw new NotFoundException(nameof(Quote), id);

        _quoteRepository.Delete(quote);
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        _logger.LogInformation("Deleted quote {QuoteId}", quote.Id);
    }

    private static QuoteDto MapToDto(Quote quote) => new()
    {
        Id = quote.Id,
        Text = quote.Text,
        Author = quote.Author,
        CreatedAt = quote.CreatedAt,
        UpdatedAt = quote.UpdatedAt,
        CreatedBy = quote.CreatedBy
    };
}
