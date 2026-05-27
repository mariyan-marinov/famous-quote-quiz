using FamousQuoteQuiz.Application.DTOs;

namespace FamousQuoteQuiz.Application.Interfaces;

public interface IGameService
{
    Task<GameQuestionDto> GetNextQuestionAsync(Guid userId, GameMode mode, CancellationToken cancellationToken = default);
    Task<GameAnswerResultDto> SubmitAnswerAsync(SubmitAnswerRequest request, string idempotencyKey, CancellationToken cancellationToken = default);
    Task<PagedResult<UserGameAnswerDto>> GetUserHistoryAsync(Guid userId, PaginatedRequest pagination, CancellationToken cancellationToken = default);
}
