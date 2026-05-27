using FamousQuoteQuiz.Application.DTOs;
using FamousQuoteQuiz.Application.Exceptions;
using FamousQuoteQuiz.Application.Interfaces;
using FamousQuoteQuiz.Domain.Common;
using FamousQuoteQuiz.Domain.Entities;
using FamousQuoteQuiz.Domain.Interfaces;
using Microsoft.Extensions.Logging;
using DomainGameMode = FamousQuoteQuiz.Domain.Enums.GameMode;

namespace FamousQuoteQuiz.Application.Services;

public class GameService : IGameService
{
    private readonly IQuoteRepository _quoteRepository;
    private readonly IUserRepository _userRepository;
    private readonly IUserGameAnswerRepository _answerRepository;
    private readonly IUnitOfWork _unitOfWork;
    private readonly IIdempotencyService _idempotencyService;
    private readonly ILogger<GameService> _logger;

    public GameService(
        IQuoteRepository quoteRepository,
        IUserRepository userRepository,
        IUserGameAnswerRepository answerRepository,
        IUnitOfWork unitOfWork,
        IIdempotencyService idempotencyService,
        ILogger<GameService> logger)
    {
        _quoteRepository = quoteRepository;
        _userRepository = userRepository;
        _answerRepository = answerRepository;
        _unitOfWork = unitOfWork;
        _idempotencyService = idempotencyService;
        _logger = logger;
    }

    public async Task<GameQuestionDto> GetNextQuestionAsync(Guid userId, GameMode mode, CancellationToken cancellationToken = default)
    {
        var user = await _userRepository.GetByIdAsync(userId, cancellationToken)
            ?? throw new NotFoundException(nameof(User), userId);

        if (!user.IsActive)
            throw new Exceptions.ValidationException("UserId", "User account is disabled.");

        // No-repeat logic: exclude quotes already answered until all are exhausted
        var answeredIds = await _answerRepository.GetAnsweredQuoteIdsAsync(userId, cancellationToken);
        var totalQuotes = await _quoteRepository.GetCountAsync(cancellationToken);

        IReadOnlyList<Guid> excludeIds = answeredIds;
        if (answeredIds.Count >= totalQuotes)
        {
            _logger.LogInformation("User {UserId} exhausted all {Total} quotes, resetting cycle", userId, totalQuotes);
            excludeIds = Array.Empty<Guid>();
        }

        var quote = await _quoteRepository.GetRandomExcludingAsync(excludeIds, cancellationToken)
            ?? await _quoteRepository.GetRandomAsync(cancellationToken);

        var options = new List<string>();

        if (mode == GameMode.Binary)
        {
            // In binary mode, show either the correct author or a random wrong one.
            // The user answers "Yes" or "No" to "Is this the author?"
            bool showCorrect = Random.Shared.Next(2) == 0;
            if (showCorrect)
            {
                options.Add(quote.Author);
            }
            else
            {
                var wrongQuotes = await _quoteRepository.GetRandomSetAsync(1, quote.Id, cancellationToken);
                options.Add(wrongQuotes.FirstOrDefault()?.Author ?? quote.Author);
            }
        }
        else
        {
            // Multiple choice: correct + 2 wrong answers
            var wrongQuotes = await _quoteRepository.GetRandomSetAsync(2, quote.Id, cancellationToken);
            options.Add(quote.Author);
            options.AddRange(wrongQuotes.Select(q => q.Author));

            // Shuffle options using Fisher-Yates
            for (int i = options.Count - 1; i > 0; i--)
            {
                int j = Random.Shared.Next(i + 1);
                (options[i], options[j]) = (options[j], options[i]);
            }
        }

        _logger.LogInformation("Generated {Mode} question for user {UserId}, quote {QuoteId}", mode, userId, quote.Id);

        return new GameQuestionDto
        {
            QuoteId = quote.Id,
            QuoteText = quote.Text,
            Options = options,
            Mode = mode
        };
    }

    public async Task<GameAnswerResultDto> SubmitAnswerAsync(SubmitAnswerRequest request, string idempotencyKey, CancellationToken cancellationToken = default)
    {
        var existing = await _idempotencyService.GetResultAsync<GameAnswerResultDto>(idempotencyKey, cancellationToken);
        if (existing is not null)
        {
            _logger.LogInformation("Idempotent game answer for key {Key}", idempotencyKey);
            return existing;
        }

        var user = await _userRepository.GetByIdAsync(request.UserId, cancellationToken)
            ?? throw new NotFoundException(nameof(User), request.UserId);

        if (!user.IsActive)
            throw new Exceptions.ValidationException("UserId", "User account is disabled.");

        var quote = await _quoteRepository.GetByIdAsync(request.QuoteId, cancellationToken)
            ?? throw new NotFoundException(nameof(Quote), request.QuoteId);

        bool isCorrect;
        if (request.Mode == GameMode.Binary)
        {
            // In binary mode, user answers "Yes" or "No".
            // SuggestedAuthor tells us which author was shown to the user.
            var suggestedAuthor = request.SuggestedAuthor ?? string.Empty;
            var userSaidYes = string.Equals(request.SelectedAnswer, "Yes", StringComparison.OrdinalIgnoreCase);
            var suggestedIsCorrect = string.Equals(suggestedAuthor, quote.Author, StringComparison.OrdinalIgnoreCase);

            isCorrect = (userSaidYes && suggestedIsCorrect) || (!userSaidYes && !suggestedIsCorrect);
        }
        else
        {
            isCorrect = string.Equals(request.SelectedAnswer, quote.Author, StringComparison.OrdinalIgnoreCase);
        }

        var now = DateTime.UtcNow;
        var answer = new UserGameAnswer
        {
            Id = Guid.NewGuid(),
            UserId = request.UserId,
            QuoteId = request.QuoteId,
            SelectedAnswer = request.SelectedAnswer,
            IsCorrect = isCorrect,
            AnsweredAt = now,
            Mode = (DomainGameMode)(int)request.Mode,
            CreatedAt = now,
            UpdatedAt = now
        };

        await _answerRepository.AddAsync(answer, cancellationToken);

        var result = new GameAnswerResultDto
        {
            IsCorrect = isCorrect,
            CorrectAnswer = quote.Author,
            Message = isCorrect
                ? $"Correct! The author is: {quote.Author}"
                : $"Wrong! The correct author is: {quote.Author}"
        };

        await _idempotencyService.SaveResultAsync(idempotencyKey, result, cancellationToken);
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        _logger.LogInformation("User {UserId} answered quote {QuoteId} — Correct: {IsCorrect}", request.UserId, request.QuoteId, isCorrect);
        return result;
    }

    public async Task<PagedResult<UserGameAnswerDto>> GetUserHistoryAsync(Guid userId, PaginatedRequest pagination, CancellationToken cancellationToken = default)
    {
        if (!await _userRepository.ExistsAsync(userId, cancellationToken))
            throw new NotFoundException(nameof(User), userId);

        var pagedAnswers = await _answerRepository.GetPagedByUserIdAsync(userId, pagination, cancellationToken);

        var items = pagedAnswers.Items.Select(a => new UserGameAnswerDto
        {
            Id = a.Id,
            QuoteId = a.QuoteId,
            QuoteText = a.Quote?.Text ?? string.Empty,
            SelectedAnswer = a.SelectedAnswer,
            CorrectAnswer = a.Quote?.Author ?? string.Empty,
            IsCorrect = a.IsCorrect,
            AnsweredAt = a.AnsweredAt,
            Mode = (GameMode)(int)a.Mode
        }).ToList();

        return new PagedResult<UserGameAnswerDto>
        {
            Items = items,
            Page = pagedAnswers.Page,
            PageSize = pagedAnswers.PageSize,
            TotalCount = pagedAnswers.TotalCount
        };
    }

    // Future extension: Event-driven architecture could publish GameAnswerSubmitted events
    // for leaderboard updates, achievement unlocks, and analytics pipelines.

    // Future extension: Leaderboard system would aggregate correct answers per user
    // and expose a GET /api/game/leaderboard endpoint with ranking.
}
