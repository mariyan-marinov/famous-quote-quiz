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

public class GameServiceTests
{
    private readonly Mock<IQuoteRepository> _quoteRepo = new();
    private readonly Mock<IUserRepository> _userRepo = new();
    private readonly Mock<IUserGameAnswerRepository> _answerRepo = new();
    private readonly Mock<IUnitOfWork> _unitOfWork = new();
    private readonly Mock<IIdempotencyService> _idempotencyService = new();
    private readonly GameService _sut;

    public GameServiceTests()
    {
        _sut = new GameService(
            _quoteRepo.Object,
            _userRepo.Object,
            _answerRepo.Object,
            _unitOfWork.Object,
            _idempotencyService.Object,
            NullLogger<GameService>.Instance);
    }

    #region GetNextQuestionAsync

    [Fact]
    public async Task GetNextQuestion_ValidUser_ReturnsQuestion()
    {
        var userId = Guid.NewGuid();
        var quote = new Quote { Id = Guid.NewGuid(), Text = "To be or not to be", Author = "Shakespeare" };

        _userRepo.Setup(r => r.GetByIdAsync(userId, It.IsAny<CancellationToken>()))
            .ReturnsAsync(new User { Id = userId, IsActive = true });
        _answerRepo.Setup(r => r.GetAnsweredQuoteIdsAsync(userId, It.IsAny<CancellationToken>()))
            .ReturnsAsync(new List<Guid>());
        _quoteRepo.Setup(r => r.GetCountAsync(It.IsAny<CancellationToken>()))
            .ReturnsAsync(5);
        _quoteRepo.Setup(r => r.GetRandomExcludingAsync(It.IsAny<IReadOnlyList<Guid>>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync(quote);
        _quoteRepo.Setup(r => r.GetRandomSetAsync(It.IsAny<int>(), It.IsAny<Guid?>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync(new List<Quote>
            {
                new() { Id = Guid.NewGuid(), Author = "Twain" },
                new() { Id = Guid.NewGuid(), Author = "Hemingway" }
            });

        var result = await _sut.GetNextQuestionAsync(userId, GameMode.MultipleChoice, CancellationToken.None);

        result.QuoteId.Should().Be(quote.Id);
        result.QuoteText.Should().Be("To be or not to be");
        result.Options.Should().HaveCount(3);
        result.Options.Should().Contain("Shakespeare");
    }

    [Fact]
    public async Task GetNextQuestion_UserNotFound_ThrowsNotFoundException()
    {
        var userId = Guid.NewGuid();
        _userRepo.Setup(r => r.GetByIdAsync(userId, It.IsAny<CancellationToken>()))
            .ReturnsAsync((User?)null);

        var act = () => _sut.GetNextQuestionAsync(userId, GameMode.Binary, CancellationToken.None);

        await act.Should().ThrowAsync<NotFoundException>();
    }

    [Fact]
    public async Task GetNextQuestion_DisabledUser_ThrowsValidationException()
    {
        var userId = Guid.NewGuid();
        _userRepo.Setup(r => r.GetByIdAsync(userId, It.IsAny<CancellationToken>()))
            .ReturnsAsync(new User { Id = userId, IsActive = false });

        var act = () => _sut.GetNextQuestionAsync(userId, GameMode.Binary, CancellationToken.None);

        await act.Should().ThrowAsync<ValidationException>();
    }

    [Fact]
    public async Task GetNextQuestion_AllQuotesAnswered_ResetsCycle()
    {
        var userId = Guid.NewGuid();
        var answeredIds = new List<Guid> { Guid.NewGuid(), Guid.NewGuid(), Guid.NewGuid() };
        var quote = new Quote { Id = Guid.NewGuid(), Text = "Quote text", Author = "Author" };

        _userRepo.Setup(r => r.GetByIdAsync(userId, It.IsAny<CancellationToken>()))
            .ReturnsAsync(new User { Id = userId, IsActive = true });
        _answerRepo.Setup(r => r.GetAnsweredQuoteIdsAsync(userId, It.IsAny<CancellationToken>()))
            .ReturnsAsync(answeredIds);
        _quoteRepo.Setup(r => r.GetCountAsync(It.IsAny<CancellationToken>()))
            .ReturnsAsync(3); // same as answered count → reset
        _quoteRepo.Setup(r => r.GetRandomExcludingAsync(
                It.Is<IReadOnlyList<Guid>>(ids => ids.Count == 0),
                It.IsAny<CancellationToken>()))
            .ReturnsAsync(quote);
        _quoteRepo.Setup(r => r.GetRandomSetAsync(It.IsAny<int>(), It.IsAny<Guid?>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync(new List<Quote> { new() { Id = Guid.NewGuid(), Author = "Other" } });

        var result = await _sut.GetNextQuestionAsync(userId, GameMode.Binary, CancellationToken.None);

        result.QuoteId.Should().Be(quote.Id);
        _quoteRepo.Verify(r => r.GetRandomExcludingAsync(
            It.Is<IReadOnlyList<Guid>>(ids => ids.Count == 0),
            It.IsAny<CancellationToken>()), Times.Once);
    }

    [Fact]
    public async Task GetNextQuestion_BinaryMode_ReturnsSingleOption()
    {
        var userId = Guid.NewGuid();
        var quote = new Quote { Id = Guid.NewGuid(), Text = "Binary quote", Author = "RealAuthor" };

        _userRepo.Setup(r => r.GetByIdAsync(userId, It.IsAny<CancellationToken>()))
            .ReturnsAsync(new User { Id = userId, IsActive = true });
        _answerRepo.Setup(r => r.GetAnsweredQuoteIdsAsync(userId, It.IsAny<CancellationToken>()))
            .ReturnsAsync(new List<Guid>());
        _quoteRepo.Setup(r => r.GetCountAsync(It.IsAny<CancellationToken>()))
            .ReturnsAsync(10);
        _quoteRepo.Setup(r => r.GetRandomExcludingAsync(It.IsAny<IReadOnlyList<Guid>>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync(quote);
        _quoteRepo.Setup(r => r.GetRandomSetAsync(1, quote.Id, It.IsAny<CancellationToken>()))
            .ReturnsAsync(new List<Quote> { new() { Id = Guid.NewGuid(), Author = "WrongAuthor" } });

        var result = await _sut.GetNextQuestionAsync(userId, GameMode.Binary, CancellationToken.None);

        result.Options.Should().HaveCount(1);
        result.Mode.Should().Be(GameMode.Binary);
    }

    [Fact]
    public async Task GetNextQuestion_MultipleChoiceMode_ReturnsThreeOptions()
    {
        var userId = Guid.NewGuid();
        var quote = new Quote { Id = Guid.NewGuid(), Text = "MC quote", Author = "CorrectAuthor" };

        _userRepo.Setup(r => r.GetByIdAsync(userId, It.IsAny<CancellationToken>()))
            .ReturnsAsync(new User { Id = userId, IsActive = true });
        _answerRepo.Setup(r => r.GetAnsweredQuoteIdsAsync(userId, It.IsAny<CancellationToken>()))
            .ReturnsAsync(new List<Guid>());
        _quoteRepo.Setup(r => r.GetCountAsync(It.IsAny<CancellationToken>()))
            .ReturnsAsync(10);
        _quoteRepo.Setup(r => r.GetRandomExcludingAsync(It.IsAny<IReadOnlyList<Guid>>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync(quote);
        _quoteRepo.Setup(r => r.GetRandomSetAsync(2, quote.Id, It.IsAny<CancellationToken>()))
            .ReturnsAsync(new List<Quote>
            {
                new() { Id = Guid.NewGuid(), Author = "Wrong1" },
                new() { Id = Guid.NewGuid(), Author = "Wrong2" }
            });

        var result = await _sut.GetNextQuestionAsync(userId, GameMode.MultipleChoice, CancellationToken.None);

        result.Options.Should().HaveCount(3);
        result.Options.Should().Contain("CorrectAuthor");
        result.Mode.Should().Be(GameMode.MultipleChoice);
    }

    #endregion

    #region SubmitAnswerAsync

    [Fact]
    public async Task SubmitAnswer_CorrectAnswer_MultipleChoice_ReturnsCorrect()
    {
        var userId = Guid.NewGuid();
        var quoteId = Guid.NewGuid();
        var request = new SubmitAnswerRequest
        {
            UserId = userId,
            QuoteId = quoteId,
            SelectedAnswer = "Shakespeare",
            Mode = GameMode.MultipleChoice
        };

        _idempotencyService.Setup(s => s.GetResultAsync<GameAnswerResultDto>(It.IsAny<string>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync((GameAnswerResultDto?)null);
        _userRepo.Setup(r => r.GetByIdAsync(userId, It.IsAny<CancellationToken>()))
            .ReturnsAsync(new User { Id = userId, IsActive = true });
        _quoteRepo.Setup(r => r.GetByIdAsync(quoteId, It.IsAny<CancellationToken>()))
            .ReturnsAsync(new Quote { Id = quoteId, Text = "To be", Author = "Shakespeare" });

        var result = await _sut.SubmitAnswerAsync(request, "key-1", CancellationToken.None);

        result.IsCorrect.Should().BeTrue();
        result.CorrectAnswer.Should().Be("Shakespeare");
        _answerRepo.Verify(r => r.AddAsync(It.IsAny<UserGameAnswer>(), It.IsAny<CancellationToken>()), Times.Once);
        _unitOfWork.Verify(u => u.SaveChangesAsync(It.IsAny<CancellationToken>()), Times.Once);
    }

    [Fact]
    public async Task SubmitAnswer_WrongAnswer_MultipleChoice_ReturnsIncorrect()
    {
        var userId = Guid.NewGuid();
        var quoteId = Guid.NewGuid();
        var request = new SubmitAnswerRequest
        {
            UserId = userId,
            QuoteId = quoteId,
            SelectedAnswer = "Twain",
            Mode = GameMode.MultipleChoice
        };

        _idempotencyService.Setup(s => s.GetResultAsync<GameAnswerResultDto>(It.IsAny<string>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync((GameAnswerResultDto?)null);
        _userRepo.Setup(r => r.GetByIdAsync(userId, It.IsAny<CancellationToken>()))
            .ReturnsAsync(new User { Id = userId, IsActive = true });
        _quoteRepo.Setup(r => r.GetByIdAsync(quoteId, It.IsAny<CancellationToken>()))
            .ReturnsAsync(new Quote { Id = quoteId, Text = "To be", Author = "Shakespeare" });

        var result = await _sut.SubmitAnswerAsync(request, "key-2", CancellationToken.None);

        result.IsCorrect.Should().BeFalse();
        result.CorrectAnswer.Should().Be("Shakespeare");
    }

    [Fact]
    public async Task SubmitAnswer_BinaryYes_CorrectAuthor_ReturnsCorrect()
    {
        var userId = Guid.NewGuid();
        var quoteId = Guid.NewGuid();
        var request = new SubmitAnswerRequest
        {
            UserId = userId,
            QuoteId = quoteId,
            SelectedAnswer = "Yes",
            Mode = GameMode.Binary,
            SuggestedAuthor = "Shakespeare"
        };

        _idempotencyService.Setup(s => s.GetResultAsync<GameAnswerResultDto>(It.IsAny<string>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync((GameAnswerResultDto?)null);
        _userRepo.Setup(r => r.GetByIdAsync(userId, It.IsAny<CancellationToken>()))
            .ReturnsAsync(new User { Id = userId, IsActive = true });
        _quoteRepo.Setup(r => r.GetByIdAsync(quoteId, It.IsAny<CancellationToken>()))
            .ReturnsAsync(new Quote { Id = quoteId, Text = "To be", Author = "Shakespeare" });

        var result = await _sut.SubmitAnswerAsync(request, "key-3", CancellationToken.None);

        result.IsCorrect.Should().BeTrue();
    }

    [Fact]
    public async Task SubmitAnswer_BinaryNo_WrongAuthor_ReturnsCorrect()
    {
        var userId = Guid.NewGuid();
        var quoteId = Guid.NewGuid();
        var request = new SubmitAnswerRequest
        {
            UserId = userId,
            QuoteId = quoteId,
            SelectedAnswer = "No",
            Mode = GameMode.Binary,
            SuggestedAuthor = "Twain" // wrong author shown, user correctly says "No"
        };

        _idempotencyService.Setup(s => s.GetResultAsync<GameAnswerResultDto>(It.IsAny<string>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync((GameAnswerResultDto?)null);
        _userRepo.Setup(r => r.GetByIdAsync(userId, It.IsAny<CancellationToken>()))
            .ReturnsAsync(new User { Id = userId, IsActive = true });
        _quoteRepo.Setup(r => r.GetByIdAsync(quoteId, It.IsAny<CancellationToken>()))
            .ReturnsAsync(new Quote { Id = quoteId, Text = "To be", Author = "Shakespeare" });

        var result = await _sut.SubmitAnswerAsync(request, "key-4", CancellationToken.None);

        result.IsCorrect.Should().BeTrue();
    }

    [Fact]
    public async Task SubmitAnswer_BinaryYes_WrongAuthor_ReturnsIncorrect()
    {
        var userId = Guid.NewGuid();
        var quoteId = Guid.NewGuid();
        var request = new SubmitAnswerRequest
        {
            UserId = userId,
            QuoteId = quoteId,
            SelectedAnswer = "Yes",
            Mode = GameMode.Binary,
            SuggestedAuthor = "Twain" // wrong author shown, user incorrectly says "Yes"
        };

        _idempotencyService.Setup(s => s.GetResultAsync<GameAnswerResultDto>(It.IsAny<string>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync((GameAnswerResultDto?)null);
        _userRepo.Setup(r => r.GetByIdAsync(userId, It.IsAny<CancellationToken>()))
            .ReturnsAsync(new User { Id = userId, IsActive = true });
        _quoteRepo.Setup(r => r.GetByIdAsync(quoteId, It.IsAny<CancellationToken>()))
            .ReturnsAsync(new Quote { Id = quoteId, Text = "To be", Author = "Shakespeare" });

        var result = await _sut.SubmitAnswerAsync(request, "key-5", CancellationToken.None);

        result.IsCorrect.Should().BeFalse();
    }

    [Fact]
    public async Task SubmitAnswer_IdempotentRequest_ReturnsCached()
    {
        var cached = new GameAnswerResultDto { IsCorrect = true, CorrectAnswer = "Cached", Message = "Cached result" };
        _idempotencyService.Setup(s => s.GetResultAsync<GameAnswerResultDto>("dup-key", It.IsAny<CancellationToken>()))
            .ReturnsAsync(cached);

        var request = new SubmitAnswerRequest
        {
            UserId = Guid.NewGuid(),
            QuoteId = Guid.NewGuid(),
            SelectedAnswer = "Yes",
            Mode = GameMode.Binary
        };

        var result = await _sut.SubmitAnswerAsync(request, "dup-key", CancellationToken.None);

        result.Should().BeSameAs(cached);
        _answerRepo.Verify(r => r.AddAsync(It.IsAny<UserGameAnswer>(), It.IsAny<CancellationToken>()), Times.Never);
    }

    [Fact]
    public async Task SubmitAnswer_UserNotFound_ThrowsNotFoundException()
    {
        var request = new SubmitAnswerRequest
        {
            UserId = Guid.NewGuid(),
            QuoteId = Guid.NewGuid(),
            SelectedAnswer = "Yes",
            Mode = GameMode.Binary
        };

        _idempotencyService.Setup(s => s.GetResultAsync<GameAnswerResultDto>(It.IsAny<string>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync((GameAnswerResultDto?)null);
        _userRepo.Setup(r => r.GetByIdAsync(request.UserId, It.IsAny<CancellationToken>()))
            .ReturnsAsync((User?)null);

        var act = () => _sut.SubmitAnswerAsync(request, "key-6", CancellationToken.None);

        await act.Should().ThrowAsync<NotFoundException>();
    }

    [Fact]
    public async Task SubmitAnswer_QuoteNotFound_ThrowsNotFoundException()
    {
        var userId = Guid.NewGuid();
        var request = new SubmitAnswerRequest
        {
            UserId = userId,
            QuoteId = Guid.NewGuid(),
            SelectedAnswer = "Yes",
            Mode = GameMode.Binary
        };

        _idempotencyService.Setup(s => s.GetResultAsync<GameAnswerResultDto>(It.IsAny<string>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync((GameAnswerResultDto?)null);
        _userRepo.Setup(r => r.GetByIdAsync(userId, It.IsAny<CancellationToken>()))
            .ReturnsAsync(new User { Id = userId, IsActive = true });
        _quoteRepo.Setup(r => r.GetByIdAsync(request.QuoteId, It.IsAny<CancellationToken>()))
            .ReturnsAsync((Quote?)null);

        var act = () => _sut.SubmitAnswerAsync(request, "key-7", CancellationToken.None);

        await act.Should().ThrowAsync<NotFoundException>();
    }

    [Fact]
    public async Task SubmitAnswer_DisabledUser_ThrowsValidationException()
    {
        var userId = Guid.NewGuid();
        var request = new SubmitAnswerRequest
        {
            UserId = userId,
            QuoteId = Guid.NewGuid(),
            SelectedAnswer = "Yes",
            Mode = GameMode.Binary
        };

        _idempotencyService.Setup(s => s.GetResultAsync<GameAnswerResultDto>(It.IsAny<string>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync((GameAnswerResultDto?)null);
        _userRepo.Setup(r => r.GetByIdAsync(userId, It.IsAny<CancellationToken>()))
            .ReturnsAsync(new User { Id = userId, IsActive = false });

        var act = () => _sut.SubmitAnswerAsync(request, "key-8", CancellationToken.None);

        await act.Should().ThrowAsync<ValidationException>();
    }

    #endregion
}
