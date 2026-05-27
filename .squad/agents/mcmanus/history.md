# McManus — History

## Project Context
- **Project:** Famous Quote Quiz
- **Stack:** ASP.NET Core, Entity Framework Core, SQLite, Web API
- **Architecture:** Clean Architecture, DDD, Controller-Service-Repository
- **User:** Marinov, Mariyan
- **Description:** A quiz game backend providing REST API for quote delivery, user management, and achievement tracking. SQLite for lightweight persistence.

## Learnings

### 2026-05-27 — Production-Quality Backend Refinement

**Files modified:**
- `src/FamousQuoteQuiz.Application/DTOs/PaginationDtos.cs` (NEW) — PagedResult<T> and PaginatedRequest
- `src/FamousQuoteQuiz.Application/DTOs/GameDtos.cs` — Fixed answer leak (removed QuoteDto, expose only QuoteText), added validation attributes, added SuggestedAuthor for Binary mode
- `src/FamousQuoteQuiz.Application/DTOs/UserDtos.cs` — Added [Required], [MaxLength], [MinLength], [EmailAddress] validation
- `src/FamousQuoteQuiz.Application/DTOs/QuoteDtos.cs` — Added validation attributes
- `src/FamousQuoteQuiz.Application/Interfaces/IUserService.cs` — GetAllAsync now accepts PaginatedRequest
- `src/FamousQuoteQuiz.Application/Interfaces/IQuoteService.cs` — GetAllAsync now accepts PaginatedRequest
- `src/FamousQuoteQuiz.Application/Interfaces/IGameService.cs` — GetUserHistoryAsync now accepts PaginatedRequest
- `src/FamousQuoteQuiz.Application/Services/GameService.cs` — No-repeat logic, proper binary mode (Yes/No + SuggestedAuthor), paginated history
- `src/FamousQuoteQuiz.Application/Services/UserService.cs` — Pagination/filtering/sorting
- `src/FamousQuoteQuiz.Application/Services/QuoteService.cs` — Pagination/filtering/sorting
- `src/FamousQuoteQuiz.Domain/Interfaces/IQuoteRepository.cs` — Added GetRandomExcludingAsync
- `src/FamousQuoteQuiz.Domain/Interfaces/IUserGameAnswerRepository.cs` — Added GetAnsweredQuoteIdsAsync, GetCountByUserIdAsync
- `src/FamousQuoteQuiz.Infrastructure/Repositories/QuoteRepository.cs` — Implemented GetRandomExcludingAsync, replaced `new Random()` with `Random.Shared`
- `src/FamousQuoteQuiz.Infrastructure/Repositories/UserGameAnswerRepository.cs` — Implemented new methods
- `src/FamousQuoteQuiz.Infrastructure/Data/AppDbContext.cs` — Added indexes on User.IsActive and Quote.Author
- `src/FamousQuoteQuiz.Api/Controllers/UsersController.cs` — Pagination support, extension comments
- `src/FamousQuoteQuiz.Api/Controllers/QuotesController.cs` — Pagination support, extension comments
- `src/FamousQuoteQuiz.Api/Controllers/GameController.cs` — Pagination for history, enhanced Swagger responses

**Key decisions:**
- GameQuestionDto no longer leaks the correct author — only QuoteText and QuoteId are returned
- Binary mode uses SuggestedAuthor field to track which author was shown; user responds Yes/No
- No-repeat mechanism: track answered quote IDs per user, exclude them until all exhausted, then reset cycle
- Pagination uses in-memory filtering/sorting over repository results (sufficient for SQLite scale)
- Used Random.Shared instead of `new Random()` for thread-safety
- Added extension notes as comments for JWT auth, caching, event-driven architecture, and leaderboard

**Patterns:**
- PagedResult<T> wrapper with TotalCount/TotalPages/HasNextPage for consistent API pagination
- Fisher-Yates shuffle for randomizing multiple-choice options
- Idempotency keys required on all POST endpoints (validated in controllers)

### 2026-05-27 — Team Update (Cross-Agent)
- Keaton scaffolded full solution: 5 .NET projects + React/Vite, Clean Architecture, infra (Serilog, Swagger, Idempotency, EF Core + SQLite)
- Verbal implemented full React UI consuming all API endpoints; uses anonymous user UUID, idempotency keys via crypto.randomUUID()
- Frontend sends `__no__` for Binary mode "No" answers — backend must handle this correctly
