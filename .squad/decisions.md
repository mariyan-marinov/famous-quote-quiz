# Squad Decisions

## Active Decisions

### 2026-05-27: User directives — technical requirements
**By:** Marinov, Mariyan (via Copilot)  
**Status:** Accepted  
- Swagger integrated with example inputs on all endpoints
- SOLID principles followed throughout
- Idempotency on write operations
- Resiliency patterns (retry, circuit breaker where appropriate)
- Proper error handling (global exception handling, problem details)
- Structured logging (Serilog or similar)

### 2026-05-27: Architecture scaffold — Clean Architecture + React/Vite
**By:** Keaton (Lead)  
**Status:** Accepted  
- 4-layer Clean Architecture: Domain → Application → Infrastructure → Api
- React + Vite + TypeScript frontend (`FamousQuoteQuiz.Web`)
- Controller-Service-Repository pattern; Unit of Work for transactions
- DB-backed Idempotency via `Idempotency-Key` header
- Global exception handler → RFC 7807 ProblemDetails
- Serilog structured logging; Swagger/OpenAPI with examples
- .NET 8, EF Core 8 + SQLite, xUnit + Moq + FluentAssertions

### 2026-05-27: Backend implementation refinements
**By:** McManus (Backend Dev)  
**Status:** Implemented  
- GameQuestionDto no longer exposes Author (prevents cheating)
- Binary mode uses SuggestedAuthor field for validation
- No-repeat question logic (cycle resets after all quotes answered)
- Paginated list endpoints with `PagedResult<T>` wrapper
- Validation attributes on request DTOs

### 2026-05-27: Frontend implementation approach
**By:** Verbal (Frontend Dev)  
**Status:** Implemented  
- Single CSS file with BEM-like naming (app is small)
- React Context for GameMode state + localStorage persistence
- Lightweight toast notification via Context (no external deps)
- Generic `DataTable<T>` component for admin pages
- Hardcoded anonymous user UUID (auth not yet implemented)
- Binary mode "No" sends `__no__` as answer

## Governance

- All meaningful changes require team consensus
- Document architectural decisions here
- Keep history focused on work, decisions focused on direction
