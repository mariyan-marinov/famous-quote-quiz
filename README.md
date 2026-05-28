# Famous Quote Quiz

A full-stack quiz application where users guess the author of famous quotes. On launch, users select (or create) a profile from a user list before starting the quiz. Supports two game modes — **Binary** (true/false) and **Multiple Choice** (pick from several authors). Includes an admin interface for managing quotes and users.

## Tech Stack

| Layer | Technology |
|-------|-----------|
| Frontend | React 18, MUI 9, React Router 6, TypeScript 5, Vite 5 |
| Backend | ASP.NET Core 8 (.NET 8), C# |
| ORM | Entity Framework Core 8 (SQLite provider) |
| Database | SQLite (file-based, zero-config) |
| Logging | Serilog (Console + Rolling File sinks) |
| API Docs | Swagger / Swashbuckle with annotations |
| Testing | xUnit, Moq, FluentAssertions, ASP.NET Core MVC Testing |

## Architecture

The project follows **Clean Architecture** with clear separation of concerns:

```
┌─────────────────────────────────────────────┐
│              Presentation Layer              │
│         (FamousQuoteQuiz.Api + Web)         │
├─────────────────────────────────────────────┤
│            Application Layer                │
│      (FamousQuoteQuiz.Application)          │
│   Services, DTOs, Interfaces, Exceptions    │
├─────────────────────────────────────────────┤
│              Domain Layer                   │
│        (FamousQuoteQuiz.Domain)             │
│   Entities, Enums, Repository Interfaces   │
├─────────────────────────────────────────────┤
│           Infrastructure Layer              │
│     (FamousQuoteQuiz.Infrastructure)        │
│   EF Core DbContext, Repositories, Data    │
└─────────────────────────────────────────────┘
```

**Pattern:** Controller → Service → Repository (Unit of Work)

- **Domain** — Pure entities and interfaces with no external dependencies
- **Application** — Business logic, DTOs, service interfaces/implementations
- **Infrastructure** — Data access, EF Core context, repository implementations
- **API** — ASP.NET Core controllers, middleware, Swagger configuration
- **Web** — React SPA frontend

## Project Structure

```
famous-quote-quiz/
├── FamousQuoteQuiz.sln
├── src/
│   ├── FamousQuoteQuiz.Api/          # ASP.NET Core Web API
│   │   ├── Controllers/              # GameController, QuotesController, UsersController
│   │   ├── Middleware/               # Global exception handler, Idempotency middleware
│   │   └── Program.cs               # App startup & DI configuration
│   ├── FamousQuoteQuiz.Application/  # Business logic layer
│   │   ├── DTOs/                     # Request/response data transfer objects
│   │   ├── Exceptions/               # Custom exceptions (NotFound, Conflict, Validation)
│   │   ├── Interfaces/               # Service contracts
│   │   └── Services/                 # Service implementations
│   ├── FamousQuoteQuiz.Domain/       # Core domain layer
│   │   ├── Entities/                 # Quote, User, UserGameAnswer, BaseEntity
│   │   ├── Enums/                    # GameMode (Binary, MultipleChoice)
│   │   ├── Common/                   # PagedResult, PaginatedRequest
│   │   └── Interfaces/              # Repository contracts
│   ├── FamousQuoteQuiz.Infrastructure/ # Data access layer
│   │   ├── Data/                     # AppDbContext, DatabaseSeeder, UnitOfWork
│   │   ├── Repositories/            # EF Core repository implementations
│   │   └── Services/                # IdempotencyService
│   └── FamousQuoteQuiz.Web/          # React SPA (Vite + TypeScript)
│       └── src/
│           ├── components/           # Reusable UI components (Header, QuoteCard, DataTable, Toast)
│           ├── context/              # React Contexts (GameModeContext, UserContext)
│           ├── pages/                # Route pages (MainPage, UserSelectPage, Settings, Admin*)
│           ├── services/             # API client layer (fetch wrapper + typed endpoints)
│           ├── styles/               # Global styles
│           ├── types/                # TypeScript interfaces and types
│           └── theme.ts              # MUI theme configuration
└── tests/
    └── FamousQuoteQuiz.Tests/        # Unit tests (xUnit + Moq)
        └── Services/                 # GameServiceTests, QuoteServiceTests, UserServiceTests
```

## Prerequisites

- [.NET 8 SDK](https://dotnet.microsoft.com/download/dotnet/8.0)
- [Node.js 18+](https://nodejs.org/) with npm

## Getting Started

### Backend (API)

```bash
cd src/FamousQuoteQuiz.Api
dotnet run
```

The API will start at `https://localhost:54609` (or `http://localhost:54610`). The SQLite database is automatically created and seeded on first run.

### Frontend (React)

```bash
cd src/FamousQuoteQuiz.Web
npm install
npm run dev
```

The frontend starts at `http://localhost:5173` and proxies API calls to the backend.

### Running Both Together

Open two terminals:

```bash
# Terminal 1 — Backend
cd src/FamousQuoteQuiz.Api
dotnet run

# Terminal 2 — Frontend
cd src/FamousQuoteQuiz.Web
npm run dev
```

## API Documentation

Swagger UI is available in development mode at: **`/swagger`**

### Endpoint Groups

| Group | Base Route | Operations |
|-------|-----------|------------|
| **Game** | `api/game` | Get next question, submit answer, get history |
| **Quotes** | `api/quotes` | List, get, create, update, delete |
| **Users** | `api/users` | List, get, create, update, disable, delete |

All create/mutate endpoints require an `Idempotency-Key` header for safe retries.

## Database

- **Engine:** SQLite — zero-config, file-based (`famousquotequiz.db`)
- **Auto-creation:** `Database.EnsureCreatedAsync()` runs at startup
- **Seed data:** 15 famous quotes and a demo user (`demo_user` / `demo@example.com`) are seeded automatically if the database is empty
- **Migrations:** The project uses `EnsureCreated` for simplicity. For production use, switch to EF Core migrations:

```bash
cd src/FamousQuoteQuiz.Infrastructure
dotnet ef migrations add InitialCreate --startup-project ../FamousQuoteQuiz.Api
dotnet ef database update --startup-project ../FamousQuoteQuiz.Api
```

## Testing

```bash
dotnet test
```

Tests are located in `tests/FamousQuoteQuiz.Tests/` and cover the service layer:

- `GameServiceTests` — Quiz question generation, answer submission, history
- `QuoteServiceTests` — CRUD operations, pagination, validation
- `UserServiceTests` — User management, conflict detection

**Stack:** xUnit + Moq + FluentAssertions

## Key Features

- **User selection at start** — Users pick or create a profile before playing; selection persists in localStorage
- **Two game modes** — Binary (true/false) and Multiple Choice (4 options)
- **No-repeat questions** — Quotes don't repeat until all have been answered
- **Admin CRUD** — Full quote and user management with validation
- **Pagination, sorting & filtering** — All list endpoints support `PagedResult`
- **Idempotency** — Safe retries on create/mutate operations via `Idempotency-Key` header
- **Structured logging** — Serilog with console and rolling file sinks
- **Global error handling** — Centralized exception middleware with consistent error responses
- **Soft delete** — Users can be disabled without permanent deletion
- **Swagger documentation** — Full OpenAPI spec with annotations and XML comments
- **CORS configured** — Frontend origins whitelisted for development

## Frontend Architecture

- **State management** — React Context API (no Redux): `UserContext` (selected user profile, persisted to localStorage) and `GameModeContext` (Binary/MultipleChoice toggle, persisted to localStorage)
- **Styling** — MUI 9 with a custom theme (`theme.ts`); per-component `.styles.ts` co-located files using MUI's `sx` prop patterns
- **Routing** — React Router 6 with protected routes (redirects to `/select-user` if no profile selected)
- **API layer** — Centralized fetch wrapper (`services/api.ts`) with automatic `Content-Type` headers, idempotency key injection, and typed request/response methods
- **Proxy** — Vite dev server proxies `/api` requests to `http://localhost:54610` (no CORS issues in development)
- **Toast notifications** — Context-based toast system for success/error feedback

## Admin Role & Authorization

The application implements **role-based access control** for admin features (user and quote management) using a simple header-based approach:

- **Admin users** can access the admin UI and perform CRUD operations on users and quotes.
- **Regular users** can only play the quiz and view their own history.
- The **frontend** restricts admin navigation and pages to users with the `Admin` role.
- The **backend** enforces admin-only access for protected endpoints by checking the `X-User-Role` HTTP header.

### Why X-User-Role Header?

For simplicity, instead of implementing JWT authentication, the app uses a custom `X-User-Role` header to communicate the user's role from the frontend to the backend. This header is automatically injected into all API requests after a user is selected or created. The backend checks this header to allow or deny access to admin endpoints.

**Note:** This approach is suitable for demo and learning purposes. For production, use JWT or another secure authentication/authorization mechanism.

#### Example

- When an admin user is selected, all API requests include:
    ```http
    X-User-Role: Admin
    ```
- The backend checks this header for endpoints like `/api/users`, `/api/quotes`, and `/api/game/history/{userId}`.

If a non-admin user or a request without the header tries to access an admin endpoint, the backend returns `403 Forbidden`.

## Design Decisions

| Decision | Rationale |
|----------|-----------|
| Clean Architecture | Enforces dependency inversion; domain has zero external dependencies; layers are independently testable |
| SQLite | Zero infrastructure overhead for development; single-file database; easily replaceable with PostgreSQL/SQL Server via EF Core provider swap |
| Idempotency keys | Prevents duplicate game answers and entity creation on network retries; critical for quiz integrity |
| Unit of Work pattern | Ensures transactional consistency across multiple repository operations |
| Global exception middleware | Single place to map domain exceptions to HTTP status codes; keeps controllers thin |
| Idempotency middleware | Request-level deduplication stored in DB; prevents duplicate quiz answers on network retries |
| React Context over Redux | Minimal state (user + game mode); avoids unnecessary complexity for two simple shared values |
| Per-component .styles.ts | Co-located styles avoid CSS naming collisions; keeps MUI `sx` objects out of render logic |
| Vite proxy | Eliminates CORS during development; frontend calls `/api/*` relative paths that proxy to the backend |
| Serilog structured logging | Enables rich querying of logs; rolling file sink for persistence without external infrastructure |

## Future Extensions

- JWT authentication & role-based authorization
- Response caching (IMemoryCache / Redis)
- Leaderboard endpoint with rankings
- Rate limiting per user/IP
- Event-driven architecture (domain events)
- Integration tests with WebApplicationFactory
