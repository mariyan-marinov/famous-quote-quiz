using FamousQuoteQuiz.Application.DTOs;
using FamousQuoteQuiz.Application.Interfaces;
using FamousQuoteQuiz.Domain.Common;
using Microsoft.AspNetCore.Mvc;
using Swashbuckle.AspNetCore.Annotations;

namespace FamousQuoteQuiz.Api.Controllers;

/// <summary>
/// Game play and user achievement endpoints.
/// </summary>
[ApiController]
[Route("api/[controller]")]
[Produces("application/json")]
public class GameController : ControllerBase
{
    private readonly IGameService _gameService;

    public GameController(IGameService gameService)
    {
        _gameService = gameService;
    }
    
    private bool IsAdmin()
    {
        var role = Request.Headers["X-User-Role"].FirstOrDefault();
        return string.Equals(role, "Admin", StringComparison.OrdinalIgnoreCase);
    }

    /// <summary>
    /// Get the next quiz question for a user.
    /// </summary>
    [HttpGet("question")]
    [SwaggerOperation(Summary = "Get next question", Description = "Returns a random quote with answer options based on game mode. Quotes do not repeat until all have been answered.")]
    [SwaggerResponse(200, "Question retrieved", typeof(GameQuestionDto))]
    [SwaggerResponse(400, "User account is disabled")]
    [SwaggerResponse(404, "User not found")]
    public async Task<ActionResult<GameQuestionDto>> GetNextQuestion(
        [FromQuery] Guid userId,
        [FromQuery] GameMode mode = GameMode.Binary,
        CancellationToken cancellationToken = default)
    {
        var question = await _gameService.GetNextQuestionAsync(userId, mode, cancellationToken);
        return Ok(question);
    }

    /// <summary>
    /// Submit an answer to a quiz question.
    /// </summary>
    [HttpPost("answer")]
    [SwaggerOperation(Summary = "Submit answer", Description = "Submit an answer to a quiz question. Requires Idempotency-Key header.")]
    [SwaggerResponse(200, "Answer processed", typeof(GameAnswerResultDto))]
    [SwaggerResponse(400, "Validation error or missing Idempotency-Key")]
    [SwaggerResponse(404, "User or quote not found")]
    public async Task<ActionResult<GameAnswerResultDto>> SubmitAnswer(
        [FromBody] SubmitAnswerRequest request,
        [FromHeader(Name = "Idempotency-Key")] string idempotencyKey,
        CancellationToken cancellationToken)
    {
        if (string.IsNullOrWhiteSpace(idempotencyKey))
            return BadRequest(new { error = "Idempotency-Key header is required." });

        var result = await _gameService.SubmitAnswerAsync(request, idempotencyKey, cancellationToken);
        return Ok(result);
    }

    /// <summary>
    /// Get a user's game history with pagination, filtering, and sorting.
    /// </summary>
    [HttpGet("history/{userId:guid}")]
    [SwaggerOperation(Summary = "Get user game history", Description = "Returns paginated past answers for a user with optional search and sorting.")]
    [SwaggerResponse(200, "History retrieved", typeof(PagedResult<UserGameAnswerDto>))]
    [SwaggerResponse(404, "User not found")]
    public async Task<ActionResult<PagedResult<UserGameAnswerDto>>> GetHistory(
        Guid userId,
        [FromQuery] PaginatedRequest pagination,
        CancellationToken cancellationToken)
    {
        if (!IsAdmin())
            return Forbid();
        var history = await _gameService.GetUserHistoryAsync(userId, pagination, cancellationToken);
        return Ok(history);
    }

    // Future extension: Add leaderboard endpoint
    // [HttpGet("leaderboard")]
    // public async Task<ActionResult<LeaderboardDto>> GetLeaderboard() { ... }

    // Future extension: Add scoring/streaks endpoint
    // [HttpGet("stats/{userId:guid}")]
    // public async Task<ActionResult<UserStatsDto>> GetUserStats(Guid userId) { ... }
}
