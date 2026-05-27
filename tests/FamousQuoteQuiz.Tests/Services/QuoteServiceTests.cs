using FluentAssertions;
using Microsoft.Extensions.Logging.Abstractions;
using Moq;
using FamousQuoteQuiz.Application.DTOs;
using FamousQuoteQuiz.Application.Exceptions;
using FamousQuoteQuiz.Application.Interfaces;
using FamousQuoteQuiz.Application.Services;
using FamousQuoteQuiz.Domain.Common;
using FamousQuoteQuiz.Domain.Entities;
using FamousQuoteQuiz.Domain.Interfaces;

namespace FamousQuoteQuiz.Tests.Services;

public class QuoteServiceTests
{
    private readonly Mock<IQuoteRepository> _quoteRepo = new();
    private readonly Mock<IUnitOfWork> _unitOfWork = new();
    private readonly Mock<IIdempotencyService> _idempotencyService = new();
    private readonly QuoteService _sut;

    public QuoteServiceTests()
    {
        _sut = new QuoteService(
            _quoteRepo.Object,
            _unitOfWork.Object,
            _idempotencyService.Object,
            NullLogger<QuoteService>.Instance);
    }

    #region GetByIdAsync

    [Fact]
    public async Task GetById_ExistingQuote_ReturnsDto()
    {
        var quote = new Quote
        {
            Id = Guid.NewGuid(),
            Text = "To be or not to be",
            Author = "Shakespeare",
            CreatedAt = DateTime.UtcNow,
            UpdatedAt = DateTime.UtcNow
        };

        _quoteRepo.Setup(r => r.GetByIdAsync(quote.Id, It.IsAny<CancellationToken>()))
            .ReturnsAsync(quote);

        var result = await _sut.GetByIdAsync(quote.Id, CancellationToken.None);

        result.Id.Should().Be(quote.Id);
        result.Text.Should().Be("To be or not to be");
        result.Author.Should().Be("Shakespeare");
    }

    [Fact]
    public async Task GetById_NonExistent_ThrowsNotFoundException()
    {
        var id = Guid.NewGuid();
        _quoteRepo.Setup(r => r.GetByIdAsync(id, It.IsAny<CancellationToken>()))
            .ReturnsAsync((Quote?)null);

        var act = () => _sut.GetByIdAsync(id, CancellationToken.None);

        await act.Should().ThrowAsync<NotFoundException>();
    }

    #endregion

    #region GetAllAsync

    [Fact]
    public async Task GetAll_WithSearch_FiltersResults()
    {
        var quotes = new List<Quote>
        {
            new() { Id = Guid.NewGuid(), Text = "To be or not to be", Author = "Shakespeare", CreatedAt = DateTime.UtcNow },
        };

        _quoteRepo.Setup(r => r.GetPagedAsync(It.IsAny<PaginatedRequest>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync(new PagedResult<Quote>
            {
                Items = quotes,
                Page = 1,
                PageSize = 10,
                TotalCount = 1
            });

        var request = new PaginatedRequest { Search = "Shakespeare", Page = 1, PageSize = 10 };
        var result = await _sut.GetAllAsync(request, CancellationToken.None);

        result.Items.Should().HaveCount(1);
        result.Items[0].Author.Should().Be("Shakespeare");
    }

    [Fact]
    public async Task GetAll_WithSorting_ReturnsSorted()
    {
        var quotes = new List<Quote>
        {
            new() { Id = Guid.NewGuid(), Text = "A quote", Author = "Alpha", CreatedAt = DateTime.UtcNow },
            new() { Id = Guid.NewGuid(), Text = "B quote", Author = "Beta", CreatedAt = DateTime.UtcNow },
            new() { Id = Guid.NewGuid(), Text = "C quote", Author = "Charlie", CreatedAt = DateTime.UtcNow }
        };

        _quoteRepo.Setup(r => r.GetPagedAsync(It.IsAny<PaginatedRequest>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync(new PagedResult<Quote>
            {
                Items = quotes,
                Page = 1,
                PageSize = 10,
                TotalCount = 3
            });

        var request = new PaginatedRequest { SortBy = "author", SortDir = "asc", Page = 1, PageSize = 10 };
        var result = await _sut.GetAllAsync(request, CancellationToken.None);

        result.Items.Should().HaveCount(3);
        result.Items[0].Author.Should().Be("Alpha");
        result.Items[1].Author.Should().Be("Beta");
        result.Items[2].Author.Should().Be("Charlie");
    }

    #endregion

    #region CreateAsync

    [Fact]
    public async Task Create_ValidRequest_CreatesQuote()
    {
        var request = new CreateQuoteRequest { Text = "New quote", Author = "New Author" };

        _idempotencyService.Setup(s => s.GetResultAsync<QuoteDto>(It.IsAny<string>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync((QuoteDto?)null);

        var result = await _sut.CreateAsync(request, "create-key", CancellationToken.None);

        result.Text.Should().Be("New quote");
        result.Author.Should().Be("New Author");
        _quoteRepo.Verify(r => r.AddAsync(It.IsAny<Quote>(), It.IsAny<CancellationToken>()), Times.Once);
        _unitOfWork.Verify(u => u.SaveChangesAsync(It.IsAny<CancellationToken>()), Times.Once);
    }

    [Fact]
    public async Task Create_Idempotent_ReturnsCached()
    {
        var cached = new QuoteDto { Id = Guid.NewGuid(), Text = "Cached", Author = "Cached Author" };
        _idempotencyService.Setup(s => s.GetResultAsync<QuoteDto>("dup-key", It.IsAny<CancellationToken>()))
            .ReturnsAsync(cached);

        var request = new CreateQuoteRequest { Text = "Whatever", Author = "Whoever" };
        var result = await _sut.CreateAsync(request, "dup-key", CancellationToken.None);

        result.Should().BeSameAs(cached);
        _quoteRepo.Verify(r => r.AddAsync(It.IsAny<Quote>(), It.IsAny<CancellationToken>()), Times.Never);
    }

    #endregion

    #region UpdateAsync

    [Fact]
    public async Task Update_ValidRequest_UpdatesQuote()
    {
        var quoteId = Guid.NewGuid();
        var quote = new Quote { Id = quoteId, Text = "Old text", Author = "Old Author", UpdatedAt = DateTime.UtcNow };

        _quoteRepo.Setup(r => r.GetByIdAsync(quoteId, It.IsAny<CancellationToken>()))
            .ReturnsAsync(quote);

        var request = new UpdateQuoteRequest { Text = "New text", Author = "New Author" };
        var result = await _sut.UpdateAsync(quoteId, request, CancellationToken.None);

        result.Text.Should().Be("New text");
        result.Author.Should().Be("New Author");
        _quoteRepo.Verify(r => r.Update(quote), Times.Once);
        _unitOfWork.Verify(u => u.SaveChangesAsync(It.IsAny<CancellationToken>()), Times.Once);
    }

    [Fact]
    public async Task Update_NonExistent_ThrowsNotFoundException()
    {
        var id = Guid.NewGuid();
        _quoteRepo.Setup(r => r.GetByIdAsync(id, It.IsAny<CancellationToken>()))
            .ReturnsAsync((Quote?)null);

        var act = () => _sut.UpdateAsync(id, new UpdateQuoteRequest { Text = "x" }, CancellationToken.None);

        await act.Should().ThrowAsync<NotFoundException>();
    }

    #endregion

    #region DeleteAsync

    [Fact]
    public async Task Delete_ExistingQuote_Deletes()
    {
        var quoteId = Guid.NewGuid();
        var quote = new Quote { Id = quoteId, Text = "To delete", Author = "Author" };

        _quoteRepo.Setup(r => r.GetByIdAsync(quoteId, It.IsAny<CancellationToken>()))
            .ReturnsAsync(quote);

        await _sut.DeleteAsync(quoteId, CancellationToken.None);

        _quoteRepo.Verify(r => r.Delete(quote), Times.Once);
        _unitOfWork.Verify(u => u.SaveChangesAsync(It.IsAny<CancellationToken>()), Times.Once);
    }

    [Fact]
    public async Task Delete_NonExistent_ThrowsNotFoundException()
    {
        var id = Guid.NewGuid();
        _quoteRepo.Setup(r => r.GetByIdAsync(id, It.IsAny<CancellationToken>()))
            .ReturnsAsync((Quote?)null);

        var act = () => _sut.DeleteAsync(id, CancellationToken.None);

        await act.Should().ThrowAsync<NotFoundException>();
    }

    #endregion
}
