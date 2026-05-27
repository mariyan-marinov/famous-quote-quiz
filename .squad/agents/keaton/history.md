# Keaton — History

## Project Context
- **Project:** Famous Quote Quiz
- **Stack:** React frontend, ASP.NET Core backend, Entity Framework Core, SQLite, Web API
- **Architecture:** Clean Architecture, DDD, REST API, Controller-Service-Repository
- **User:** Marinov, Mariyan
- **Description:** A quiz game where users guess the author of famous quotes. Two modes: Binary (Yes/No, default) and Multiple Choice (3 options). Backend includes user management, quote management, and user achievement tracking.

## Learnings

### 2026-05-27 — Architecture Scaffold

**Decisions:**
- Clean Architecture with 4 layers: Domain → Application → Infrastructure → Api (presentation)
- Controller-Service-Repository pattern enforced via DI
- EF Core + SQLite with code-first approach (EnsureCreatedAsync for initial schema)
- Idempotency implemented via DB-backed IdempotencyRecord table (key → JSON result)
- Global exception handler returns RFC 7807 ProblemDetails
- Serilog with Console + File sinks, structured logging throughout
- Unit of Work pattern wraps DbContext.SaveChangesAsync
- CORS configured for React dev server (localhost:5173)

**Key File Paths:**
- Solution: `FamousQuoteQuiz.sln`
- Domain entities: `src/FamousQuoteQuiz.Domain/Entities/`
- Repository interfaces: `src/FamousQuoteQuiz.Domain/Interfaces/`
- Service interfaces: `src/FamousQuoteQuiz.Application/Interfaces/`
- Service implementations: `src/FamousQuoteQuiz.Application/Services/`
- DTOs: `src/FamousQuoteQuiz.Application/DTOs/`
- DbContext: `src/FamousQuoteQuiz.Infrastructure/Data/AppDbContext.cs`
- Repositories: `src/FamousQuoteQuiz.Infrastructure/Repositories/`
- Seed data: `src/FamousQuoteQuiz.Infrastructure/Data/DatabaseSeeder.cs`
- API entry point: `src/FamousQuoteQuiz.Api/Program.cs`
- Controllers: `src/FamousQuoteQuiz.Api/Controllers/`
- Exception middleware: `src/FamousQuoteQuiz.Api/Middleware/GlobalExceptionHandlerMiddleware.cs`
- React scaffold: `src/FamousQuoteQuiz.Web/`
- Tests: `tests/FamousQuoteQuiz.Tests/`

**Patterns:**
- All write endpoints require `Idempotency-Key` header
- Swagger annotations on all DTOs and controller actions
- Custom exceptions (NotFoundException, ConflictException, ValidationException) mapped to HTTP status codes
- Domain enums shared via Application DTOs enum mirror (avoids leaking domain to presentation)
- 15 seed quotes included for immediate gameplay

### 2026-05-27 — Team Update (Cross-Agent)
- McManus refined backend: pagination on all list endpoints, fixed answer leak in GameQuestionDto, added no-repeat question logic, Binary mode SuggestedAuthor
- Verbal implemented full React UI: 5 pages, 9 components, DataTable generic, toast system, GameMode context
- Both `dotnet build` and `npm run build` pass cleanly
