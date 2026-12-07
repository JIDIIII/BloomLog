# BloomLog

BloomLog is a private-first journal where each entry grows one plant in a personal garden. Public entries are visible to authenticated BloomLog members. Journal content is plain text and all plant views are derived from journal entries.

## Stack and architecture

- ASP.NET Core Blazor Web App on .NET 10 (`net10.0`), C# and Razor Components.
- Static server-side rendering for accounts and journal data. The garden guide is the only Interactive Server component and contains no user or database data.
- ASP.NET Core Identity cookies for accounts and sessions.
- EF Core 10 and Npgsql with PostgreSQL 16. No SQLite or in-memory database is used by the application.
- xUnit and `WebApplicationFactory` for unit/HTTP tests; Playwright for browser scenarios.

The app is a modular monolith: Razor pages call scoped application services, services apply ownership and visibility rules, and EF Core persists to PostgreSQL. A plant is a view of a journal entry, never a separately stored record.

## Requirements

- .NET SDK 10.0.402 or a later patch in the 10.0 feature band.
- PostgreSQL 16, local or hosted. Docker Compose is included for a local development database.
- PowerShell (`pwsh`) and Playwright Chromium only for browser tests.

## Local setup

From the repository root:

```bash
dotnet tool restore
docker compose up -d postgres
dotnet user-secrets init --project src/BloomLog.Web
dotnet user-secrets set "ConnectionStrings:DefaultConnection" "Host=localhost;Port=5432;Database=bloomlog;Username=bloomlog;Password=YOUR_LOCAL_PASSWORD" --project src/BloomLog.Web
dotnet user-secrets set "Demo:Password" "YOUR_STRONG_DEMO_PASSWORD" --project src/BloomLog.Web
dotnet restore --locked-mode
dotnet ef database update --project src/BloomLog.Web --startup-project src/BloomLog.Web
dotnet run --project src/BloomLog.Web
```

Set `BLOOMLOG_DEV_DB_PASSWORD` in the shell before `docker compose up -d postgres`. The app uses `ConnectionStrings:DefaultConnection` from User Secrets in development. It deliberately fails at startup if no connection string is configured. Never put a real connection string or password in `appsettings.json` or Git.

The HTTPS launch profile chooses an available port. Use the URL printed by `dotnet run`. The health endpoint is `/healthz/` and reports process status only; it does not reveal configuration or credentials.

To add or change the schema, install the local EF tool and create a migration before applying it to a database:

```bash
dotnet ef migrations add DescribeTheChange --project src/BloomLog.Web --startup-project src/BloomLog.Web
dotnet ef database update --project src/BloomLog.Web --startup-project src/BloomLog.Web
```

Never reset a database to resolve a migration error. Back up any database with data before applying schema changes.

## Fictional demonstration data

The optional seeder is available only in the Development environment and only when explicitly invoked. It creates fictional Alice and Bob accounts with private/public examples. It requires the `Demo:Password` User Secret above:

```bash
dotnet run --project src/BloomLog.Web -- --seed-demo
```

Use that password to sign in as `alice` or `bob`. Seed data is not added during normal application startup or in Production.

## Tests and checks

```bash
dotnet restore --locked-mode
dotnet build BloomLog.slnx -c Release --no-restore
dotnet format BloomLog.slnx --verify-no-changes --no-restore
dotnet test BloomLog.slnx -c Release --no-build
dotnet ef migrations has-pending-model-changes --project src/BloomLog.Web --startup-project src/BloomLog.Web
dotnet publish src/BloomLog.Web -c Release -o artifacts/publish
```

Unit tests run without a database. Set `BLOOMLOG_TEST_POSTGRES` to a disposable PostgreSQL test connection string whose database name ends in `_test` to run migration/constraint checks; the test refuses to migrate a database with another name. Start the app against a separate test database for full browser verification, then set `BLOOMLOG_BASE_URL` and `BLOOMLOG_E2E_PASSWORD` and install Playwright's Chromium browser:

```bash
dotnet build tests/BloomLog.Tests
pwsh tests/BloomLog.Tests/bin/Debug/net10.0/playwright.ps1 install chromium
dotnet test tests/BloomLog.Tests --filter FullyQualifiedName~BloomLogBrowserFlowTests
```

The Playwright scenario uses two isolated browser contexts and writes screenshots of the fictional dashboard and mobile garden to `docs/evidence/`. Keep the app pointed at a disposable test database. The verified flow covers registration, login/logout, journal create/edit/delete, ownership checks, privacy transitions, community/member views, category-to-plant changes, the interactive plant guide and mobile overflow. CSRF negative cases, browser-level stale database conflicts and the broader accessibility checks in `docs/DEVELOPMENT_PHASES.md` still need separate verification; see `docs/test-report.md` for actual results.

## Production configuration and deployment

Build a release artifact with the publish command above. Configure the host with `ASPNETCORE_ENVIRONMENT=Production`, a PostgreSQL connection via `ConnectionStrings__DefaultConnection`, `DataProtection__KeysPath` on protected persistent storage, and an `AllowedHosts` value for the real host name. The Render image includes Supabase's public `prod-ca-2021.crt`; use `SSL Mode=VerifyFull;Trust Server Certificate=false;Root Certificate=/app/certs/supabase-prod-ca-2021.crt` in the connection string to verify both its CA and hostname. Terminate HTTPS at the ASP.NET Core host or a correctly configured trusted reverse proxy. Restrict database and key-store access, disable detailed errors, back up the database before migrations, and test a restore separately.

BloomLog is currently deployed at https://bloomlog-tmuk.onrender.com for a supervised class demonstration. At the user's request, account creation is currently enabled for this demonstration. The project does not include email verification or account recovery, staff moderation, external abuse reporting, or automated backup/restore, so this is not general production-ready registration. Disable open registration after the demonstration and review those controls before leaving it enabled.

### Render (Docker)

The included `Dockerfile`, `.dockerignore`, and `render.yaml` configure a single free Render web service in Singapore. Connect the private GitHub repository and create the Blueprint from `render.yaml`; set `ConnectionStrings__DefaultConnection` as a Render secret using the Supabase **session pooler** on port `5432`, with `SSL Mode=VerifyFull`, a pool size of 10, and the project-specific pooler username. Keep `ASPNETCORE_ENVIRONMENT=Production`. Account creation is currently enabled (`Registration__Enabled=true`) for the supervised finals demonstration; disable it after the demonstration unless the missing abuse, recovery, and moderation controls have been addressed. The service binds to Render's `PORT` and exposes `/healthz/` for health checks.

The Render free filesystem is ephemeral. BloomLog's application data lives in Supabase, while the default ASP.NET Core Data Protection key ring is process-local. A Render restart may invalidate existing sign-in cookies; users can sign in again and journal data remains in PostgreSQL. Use a durable protected key store before treating the deployment as production-ready.

See [the decisions log](docs/decisions.md), [test report](docs/test-report.md), [demo script](docs/demo-script.md), and [implementation report](docs/IMPLEMENTATION_REPORT.md) for scope, current verification and known limitations.
