# PaperTrade API

A REST API for **paper trading** (simulated trading with virtual money) of stocks and futures, built with **ASP.NET Core 10** following Service-Oriented Architecture principles.

- **Live API (Azure):** https://papertrade-api.bravecliff-c9831110.polandcentral.azurecontainerapps.io/swagger
- **Repository:** https://github.com/Vlad90kg/PaperTrade
- **Author:** Vladyslav Rebrov (D00271925), SD4 Service-Oriented Architecture, DkIT 2026-27

Users register, create virtual portfolios with starting cash, and open and close long (Buy) or short (Sell) trades on stocks and futures. The API checks available cash (full price for stocks, margin for futures), calculates profit and loss, and values each portfolio. Admins manage the list of tradable assets.

---

## 1. Design First: Use Cases and Acceptance Criteria

| # | Use case | Acceptance criteria |
|---|---|---|
| UC1 | **Register** | Valid email + password (8+ chars, upper, lower, digit) → `201` + JWT. Duplicate email or weak password → `400` with reasons. |
| UC2 | **Log in** | Correct credentials → `200` + JWT (contains user id and roles). Wrong password **or** unknown email → `401` with the same message (no user enumeration). |
| UC3 | **Browse assets and prices** (public) | `GET /api/assets` → `200`, list with latest price. `?type=future` filters by type. `GET /api/assets/{id}/prices` → last 30 days by default. Unknown id → `404`. |
| UC4 | **Admin manages assets** | Admin `POST` → `201` + Location header. Duplicate symbol → `409`. Normal user → `403`. No token → `401`. Deleting an asset that has trades → `409`. |
| UC5 | **Manage portfolios** | `POST` → `201`, cash balance = starting cash (1,000–10,000,000). `PUT` renames → `200`. `DELETE` → `204` (trades deleted too). Another user's portfolio → `404`. No token → `401`. |
| UC6 | **Open a trade** | Enough cash → `201`; cash reduced by the required amount (stock: price × qty; future: price × qty × multiplier × margin). Not enough cash → `400`, nothing saved. Unknown asset → `404`. |
| UC7 | **Close a trade** | Open trade → `200`; realised P&L = (exit − entry) × qty × multiplier × direction; cash += locked cash + P&L. Closing again → `409`, state unchanged. |
| UC8 | **Cancel a trade** | Open trade → `204`, locked cash refunded. Closed trade → `409` (kept as history). |
| UC9 | **View portfolio value** | `GET /api/portfolios/{id}` → cash, open positions with unrealised P&L, realised P&L, total value, return %. None of these totals are stored; all are calculated. |

---

## 2. Endpoints

| Method | Route | Auth | Description |
|---|---|---|---|
| POST | `/api/auth/register` | – | Register (role User) |
| POST | `/api/auth/login` | – | Log in, returns JWT |
| GET | `/api/auth/me` | User | Current user from token |
| GET | `/api/assets?type=` | – | List assets with latest price |
| GET | `/api/assets/{id}` | – | One asset |
| GET | `/api/assets/{id}/prices?from=&to=` | – | Price history |
| POST | `/api/assets` | Admin | Create asset |
| PUT | `/api/assets/{id}` | Admin | Update asset |
| DELETE | `/api/assets/{id}` | Admin | Delete asset |
| GET | `/api/portfolios` | User | My portfolios |
| GET | `/api/portfolios/{id}` | Owner | Portfolio with valuation |
| POST | `/api/portfolios` | User | Create portfolio |
| PUT | `/api/portfolios/{id}` | Owner | Rename |
| DELETE | `/api/portfolios/{id}` | Owner | Delete |
| GET | `/api/portfolios/{id}/trades?status=` | Owner | Trades of a portfolio |
| POST | `/api/portfolios/{id}/trades` | Owner | Open trade |
| GET | `/api/trades/{id}` | Owner | One trade |
| PUT | `/api/trades/{id}/close` | Owner | Close trade (a second call changes nothing and returns 409) |
| DELETE | `/api/trades/{id}` | Owner | Cancel open trade |

Errors use the standard **ProblemDetails** format: `400` validation, `401` not logged in, `403` wrong role, `404` not found / not yours, `409` conflict.

---

## 3. Architecture

Layered (Clean / Onion style): dependencies point inward, and the Core has no dependencies.

```
PaperTrade.Api            → controllers, JWT, Swagger, Program.cs (composition root)
   │  depends on
   ▼
PaperTrade.Core           → entities, DTOs, interfaces (ports), services (business rules)
   ▲
   │  implements interfaces
PaperTrade.Infrastructure → EF Core DbContext, repositories, Identity, seeding
```

Request flow: `Controller → Service (Core) → IRepository (Core interface) → EF repository (Infrastructure) → PostgreSQL`

### Data model

| Table | Relationship |
|---|---|
| `AssetTypes` | one AssetType → many Assets |
| `Assets` | one Asset → many PriceRecords, many Trades |
| `PriceRecords` | unique (AssetId, Date) |
| `Portfolios` | one User (`AspNetUsers`) → many Portfolios |
| `Trades` | one Portfolio → many Trades |
| `AspNet*` | ASP.NET Core Identity users and roles |

Money uses `decimal` with fixed precision. Enums are stored as strings. Delete rules: Cascade (portfolio → trades), Restrict (asset with trades).

---

## 4. Design Patterns and Principles

- **Repository**: `IAssetRepository`, `IPortfolioRepository`, `ITradeRepository`, `IPriceRepository`; storage is hidden behind interfaces.
- **Unit of Work**: `IUnitOfWork` (implemented by `AppDbContext`). Opening a trade changes cash and adds a trade in one transaction.
- **Decorator**: `CachedPriceRepository` wraps `EfPriceRepository` and adds in-memory caching without changing it.
- **Dependency Injection**: all wiring in `Program.cs`.
- **DTO**: responses differ from storage (asset type as a name, calculated P&L, totals, return %).
- **Service layer**: business rules in `AssetService`, `PortfolioService`, `TradingService`; controllers stay thin.
- **Result pattern**: services return `Result<T>` and controllers map errors to HTTP codes.
- **Options pattern**: `JwtSettings` bound from configuration.
- **SOLID**: single responsibility per class, dependency inversion (Core owns its interfaces), small interfaces per resource.

---

## 5. Security

- ASP.NET Core **Identity** (password hashing, unique emails) + **JWT bearer** tokens (HMAC-SHA256, 2 h expiry).
- **Roles**: `Admin` (manage assets), `User` (own portfolios and trades). An admin account is seeded on startup.
- **Ownership checks**: another user's portfolio or trade returns `404` (OWASP A01: Broken Access Control).
- **Secrets** (connection string, JWT key, admin password) are never in Git: `dotnet user-secrets` locally, Azure Container Apps secrets in the cloud.

---

## 6. Testing

**Unit tests** (xUnit + Moq, `tests/PaperTrade.Tests`, run with `dotnet test`):
- `TradeMathTests`: required cash for stocks and futures, P&L for long and short trades.
- `TradingServiceTests`: cash check, nothing saved on failure, ownership (404), close with profit, `409` on double close.
- `CachedPriceRepositoryTests`: cache hit calls the database once; importing prices clears the cache.

Repositories and Unit of Work are replaced with Moq fakes, so the tests run without a database.

**API use case tests** (`src/PaperTrade.Api/PaperTrade.Api.http`, JetBrains HTTP client, equivalent to Postman): requests for UC1–UC9 against the live Azure API, including error cases (400, 401, 403, 404, 409). The login response saves the token automatically, and each request asserts its expected status code.

---

## 7. Deployment

- Multi-stage **Dockerfile** (SDK build → small ASP.NET runtime image, non-root user, port 8080).
- Image on GitHub Container Registry: `ghcr.io/vlad90kg/papertrade-api`.
- **Azure Container Apps** (external HTTPS) + **Azure Database for PostgreSQL Flexible Server**.
- Connection string, JWT key and admin password stored as Container Apps secrets.
- EF Core migrations and seed data run automatically on startup.

---

## 8. Extra Features (beyond the requirements)

- **Docker containerisation**: multi-stage build, non-root user; deployed as a container to Azure Container Apps with a managed PostgreSQL server
- **Secrets management**: no secrets in Git (`dotnet user-secrets` locally, Azure Container Apps secrets in the cloud)
- **Caching with the Decorator pattern**: `CachedPriceRepository`, with unit tests
- **Trading domain logic beyond CRUD**: futures margin, long/short P&L in one formula, portfolio valuation and return %
- **OWASP-aware security**: ownership checks return 404 (Broken Access Control), identical login errors (no user enumeration)
- **Automatic migrations and seed data**: tables, roles, admin account and demo prices created on first start
- **Automated API use case scripts**: token saved after login, status codes asserted
- **Swagger UI with JWT "Authorize" button**, live on Azure

---

## 9. Run Locally

Requirements: .NET 10 SDK, Docker.

```bash
docker compose up -d     # PostgreSQL 17 on localhost:5432

dotnet user-secrets set "ConnectionStrings:Default" "Host=localhost;Port=5432;Database=papertrade;Username=papertrade;Password=papertrade_dev" --project src/PaperTrade.Api
dotnet user-secrets set "Jwt:Key" "$(openssl rand -base64 48)" --project src/PaperTrade.Api
dotnet user-secrets set "Seed:AdminEmail" "admin@papertrade.local" --project src/PaperTrade.Api
dotnet user-secrets set "Seed:AdminPassword" "Admin12345" --project src/PaperTrade.Api

dotnet run --project src/PaperTrade.Api   # open /swagger
dotnet test                               # unit tests
```

On first start the app creates the tables, the roles, the admin account and about 85 weekdays of demo prices.

---

## 10. Git Workflow

`main` (stable, deployed) ← `develop` ← `feature/*` branches, merged with pull requests:
`feature/entities`, `feature/repositories`, `feature/services-dtos`, `feature/controllers`, `feature/auth`, `feature/deployment`, `feature/tests`, `docs/readme`.

---

## 11. Key Terms

- **ORM**: EF Core maps C# classes to database tables; migrations generate the schema.
- **Route**: the URL pattern a controller action answers, e.g. `[HttpGet("{id:int}")]`.
- **Idempotent**: calling it several times has the same effect as once (GET, PUT, DELETE). POST is not idempotent (each call creates a new resource).
- **DTO**: object shaped for the client, different from the stored entity.

---

## 12. References

- ASP.NET Core Web API: https://learn.microsoft.com/en-us/aspnet/core/web-api/
- EF Core: https://learn.microsoft.com/en-us/ef/core/
- Npgsql EF Core provider: https://www.npgsql.org/efcore/
- ASP.NET Core Identity: https://learn.microsoft.com/en-us/aspnet/core/security/authentication/identity
- Authentication in ASP.NET Core: https://learn.microsoft.com/en-us/aspnet/core/security/authentication/
- Safe storage of app secrets: https://learn.microsoft.com/en-us/aspnet/core/security/app-secrets
- Options pattern: https://learn.microsoft.com/en-us/aspnet/core/fundamentals/configuration/options
- In-memory caching: https://learn.microsoft.com/en-us/aspnet/core/performance/caching/memory
- Swashbuckle: https://github.com/domaindrivendev/Swashbuckle.AspNetCore
- xUnit: https://xunit.net/ · Moq: https://github.com/devlooped/moq
- JetBrains HTTP client: https://www.jetbrains.com/help/rider/Http_client_in__product__code_editor.html
- Docker multi-stage builds: https://docs.docker.com/build/building/multi-stage/
- Azure Container Apps: https://learn.microsoft.com/en-us/azure/container-apps/
- Azure Database for PostgreSQL Flexible Server: https://learn.microsoft.com/en-us/azure/postgresql/flexible-server/
- Repository / Unit of Work (Martin Fowler): https://martinfowler.com/eaaCatalog/repository.html, https://martinfowler.com/eaaCatalog/unitOfWork.html
- Decorator pattern: https://refactoring.guru/design-patterns/decorator
- OWASP A01 Broken Access Control: https://owasp.org/Top10/A01_2021-Broken_Access_Control/
- **AI assistance:** Claude (Anthropic) was used as an assistant for design discussion, README and
PR's descriptions. 