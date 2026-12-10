# What Should I Watch?

A movie and TV discovery and tracking platform: ASP.NET Core 8 Web API, Clean Architecture, EF Core with SQL Server, and a Bootstrap 5 + jQuery frontend. Movie and TV data comes from [TMDB](https://www.themoviedb.org).

This product uses the TMDB API but is not endorsed or certified by TMDB.

## Status: Phase 1 (Foundation) complete

| Area | What exists now |
| --- | --- |
| Solution | 5 projects + xUnit tests, central package versions (`Directory.Packages.props`), .NET 8 |
| Database | Full schema (43 tables incl. Identity), `InitialCreate` migration, seeded content types, TMDB genres, 30 languages, 30 countries |
| Infrastructure | Generic repository + unit of work, UTC audit interceptor, two-level cache (memory + `ApiCache` table), Identity stores |
| TMDB | Typed `HttpClient` with Bearer token (or v3 key), resilience (retry, timeout, honors `Retry-After`), 20 req/s rate limiter, cached GETs |
| API | Thin controllers, `ApiResponse<T>` envelope, ProblemDetails error middleware, Serilog, rate limiting, Swagger, `/api/health`, `/api/lookups` |
| Web | Static site with YARP proxy for `/api`, responsive shell (sidebar / tablet top nav / phone bottom bar), dark/light/system theme, loading/empty/error states |

## Prerequisites

- Visual Studio 2022 (17.8 or later) with the "ASP.NET and web development" workload, or the .NET 8 SDK
- SQL Server LocalDB (installed with Visual Studio) or any SQL Server
- A free TMDB account and API Read Access Token: https://www.themoviedb.org/settings/api

## First run

1. **Set your secrets** (stored on your machine only, never in the repo):

   ```powershell
   cd src/WhatShouldIWatch.API
   dotnet user-secrets set "Tmdb:ReadAccessToken" "<your TMDB API Read Access Token>"
   # Optional: only if you don't use LocalDB
   dotnet user-secrets set "ConnectionStrings:Default" "Server=.;Database=WhatShouldIWatch;Trusted_Connection=True;TrustServerCertificate=True"
   ```

2. **Trust the dev certificate** (once): `dotnet dev-certs https --trust`

3. **Run both projects.** In Visual Studio: right-click the solution > *Configure Startup Projects* > *Multiple startup projects* > set `WhatShouldIWatch.API` and `WhatShouldIWatch.Web` to *Start*. Or from a terminal:

   ```powershell
   dotnet run --project src/WhatShouldIWatch.API --launch-profile https   # https://localhost:7201 (Swagger at /swagger)
   dotnet run --project src/WhatShouldIWatch.Web --launch-profile https   # https://localhost:7200 (open this one)
   ```

   In Development the API applies migrations on startup, so the database is created automatically.

4. Open https://localhost:7200. The **System status** card on Home should show SQL Server and TMDB as *Connected*, and the language and genre chips come from your database.

## Useful commands

```powershell
dotnet build
dotnet test
dotnet tool restore
dotnet ef migrations add <Name> -p src/WhatShouldIWatch.Infrastructure -s src/WhatShouldIWatch.API -o Persistence/Migrations
dotnet ef database update -p src/WhatShouldIWatch.Infrastructure -s src/WhatShouldIWatch.API
```

## Configuration

| Key | Where | Purpose |
| --- | --- | --- |
| `Tmdb:ReadAccessToken` | user-secrets / env var | TMDB v4 read token (preferred) |
| `Tmdb:ApiKey` | user-secrets / env var | TMDB v3 key, used only if no token |
| `ConnectionStrings:Default` | appsettings.Development.json (LocalDB) or user-secrets | SQL Server |
| `Database:MigrateOnStartup` | appsettings | Auto-apply migrations (true in Development) |
| `ReverseProxy:Clusters:api` | Web appsettings | Where the Web project forwards `/api` |

In production use environment variables, for example `Tmdb__ReadAccessToken`.

## Architecture

See the design document for the full architecture, ER diagram, table design, TMDB strategy, endpoint list and roadmap. In short:

- `Domain` has entities, enums and pure rules, with no dependencies.
- `Application` has services, DTOs, validators and interfaces. Business logic lives here.
- `Infrastructure` implements those interfaces: EF Core, repositories, TMDB client, caching, Identity.
- `API` exposes thin controllers; no EF entity is ever returned.
- `Web` is static HTML/CSS/JS and talks to the API with AJAX through a same-origin proxy, so the auth cookie is HttpOnly and the TMDB key never reaches the browser.
