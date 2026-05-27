# Hockney — History

## Project Context
- **Project:** Famous Quote Quiz
- **Stack:** React + ASP.NET Core + EF Core + SQLite
- **Architecture:** Clean Architecture, DDD, Controller-Service-Repository
- **User:** Marinov, Mariyan
- **Description:** A quiz game. Testing covers: quiz modes (Binary/Multiple Choice), answer feedback, navigation, CRUD for users/quotes, achievement tracking, sorting/filtering.

## Learnings

### 2026-05-27 — Unit Test Suite (Services Layer)
- Created 40 unit tests across 3 service test files: GameServiceTests (15), UserServiceTests (15), QuoteServiceTests (10).
- `NullLogger<T>.Instance` from `Microsoft.Extensions.Logging.Abstractions` works cleanly — no need to mock ILogger.
- Moq `ReturnsAsync((Type?)null)` requires explicit cast to disambiguate nullable returns.
- Binary mode logic uses SuggestedAuthor + SelectedAnswer ("Yes"/"No") — important to test all four combinations (yes+correct, yes+wrong, no+correct, no+wrong).
- The "reset cycle" path in GameService is triggered when `answeredIds.Count >= totalQuotes` — verified via Moq `It.Is<>` constraint on empty exclusion list.
- FluentAssertions `.Should().ThrowAsync<T>()` works well for async exception testing without needing try/catch.
- Pagination tests: generating 25 items and requesting page 2 with size 10 is a solid boundary verification pattern.
- All tests pass in <1 second total execution time — good baseline for CI.
