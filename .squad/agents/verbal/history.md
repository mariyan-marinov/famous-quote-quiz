# Verbal — History

## Project Context
- **Project:** Famous Quote Quiz
- **Stack:** React frontend
- **Architecture:** Clean Architecture, component-based React UI
- **User:** Marinov, Mariyan
- **Description:** A quiz game where users guess the author of famous quotes. Two modes: Binary (Yes/No, default) and Multiple Choice (3 options). Frontend consumes REST API from ASP.NET Core backend.

## Learnings

### 2026-05-27 — Full Frontend Implementation

**Component Architecture:**
- `src/components/`: Header, QuoteCard, BinaryOptions, MultipleChoiceOptions, FeedbackMessage, NextButton, DataTable (generic sortable), Modal, Toast (context-based notifications)
- `src/pages/`: MainPage (quiz), SettingsPage (mode toggle), AdminUsersPage, AdminQuotesPage, AdminAchievementsPage
- `src/context/GameModeContext.tsx`: React Context for game mode with localStorage persistence
- `src/services/`: gameApi.ts, userApi.ts, quoteApi.ts (all wrap the base api.ts)
- `src/styles/App.css`: Single stylesheet with dark header, pink/magenta quote cards, responsive mobile-first design

**Key Patterns:**
- DataTable uses a generic constraint `T extends Record<string, any>` for flexible column definitions with custom render functions
- Toast system uses React Context + auto-dismiss (4s timeout)
- Anonymous user ID `00000000-0000-0000-0000-000000000001` used for quiz submissions (no auth yet)
- Idempotency keys via `crypto.randomUUID()` for answer submissions
- Keyboard support: Enter to advance to next question after answering
- Admin pages all follow same pattern: fetch data, search filter, DataTable, Modal for create/edit

**Routes:**
- `/` — MainPage (quiz)
- `/settings` — SettingsPage
- `/admin/users` — AdminUsersPage
- `/admin/quotes` — AdminQuotesPage
- `/admin/achievements` — AdminAchievementsPage

### 2026-05-27 — Team Update (Cross-Agent)
- Keaton scaffolded full Clean Architecture backend with EF Core + SQLite, Serilog, Swagger, Idempotency
- McManus refined backend: GameQuestionDto no longer leaks author, Binary mode uses SuggestedAuthor, pagination via PagedResult<T>, no-repeat question logic
- API contract: list endpoints return `PagedResult<T>` (not raw arrays), write endpoints require `Idempotency-Key` header
