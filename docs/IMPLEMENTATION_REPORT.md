# BloomLog implementation report

Updated 2026-12-07. This report distinguishes implementation from runtime verification.

## Executive summary

The five-phase MVP implementation is in the workspace: a .NET 10 Blazor Web App with Identity, PostgreSQL persistence, private-first journal flows, derived garden plants, community pages, tests, CI configuration and setup/demo documentation. The locally verifiable checks pass: locked restore, Release build, formatting, 17 automated tests, migration model-diff check, dependency advisory scan and Release publish. PostgreSQL is unavailable in this environment, so the migration was generated but not applied; database-backed tests and the two-member Playwright flow were skipped. The app is **not yet operationally or deployment ready**.

## Overall status

| Phase | Status | Evidence and remaining verification |
|---|---|---|
| 1 — Planning and Engineering Foundation | PARTIALLY IMPLEMENTED | Specification reviewed; .NET 10/Npgsql stack, solution, locked packages, initial migration, CI and documentation are present. Build/format/model-diff pass. No live PostgreSQL setup or CI run. |
| 2 — Authentication and Application Shell | IMPLEMENTED BUT UNVERIFIED | Registration, login, POST logout, profile settings and responsive shell implemented. HTTP tests and browser inspection verify guest pages and protected-route redirect; account mutations, cookie lifecycle and antiforgery still need the database-backed flow. |
| 3 — Journal and Data Integrity | IMPLEMENTED BUT UNVERIFIED | Domain rules, owner-scoped services, CRUD pages, validation, publication transitions, concurrency and PostgreSQL constraints/migration implemented. Unit/model tests pass; database persistence, actual constraints and Alice/Bob isolation were not executed. |
| 4 — Virtual Garden and Community | IMPLEMENTED BUT UNVERIFIED | Entry-derived plants, owner garden, paged community feed and public member projection implemented. Authenticated rendering and privacy behavior across users remain unverified. |
| 5 — Quality Assurance, Deployment and Presentation | PARTIALLY IMPLEMENTED | Release build, format, 17 automated tests, advisory scan and publish pass; CI and demo instructions are present. PostgreSQL/browser suites, backup restore, production hosting and full demo rehearsal remain outstanding. |

## Requirements traceability

| Requirement | Implementation | Status |
|---|---|---|
| FR-01 Register account | Identity registration, normalized handle, password policy and duplicate handling | IMPLEMENTED BUT UNVERIFIED — registration POST not exercised against PostgreSQL |
| FR-02 Login/logout | Identity cookie login, protected routes and antiforgery-protected POST logout | IMPLEMENTED BUT UNVERIFIED — guest redirect verified; cookie mutation/CSRF flow not run |
| FR-03 Journal CRUD | Static SSR create/read/edit/confirmed delete; current-user ownership in services | IMPLEMENTED BUT UNVERIFIED — database CRUD flow not run |
| FR-04 Categories and filters | Six fixed categories; owner journal filters, stable sorting and pagination | IMPLEMENTED BUT UNVERIFIED — domain/category tests pass; persisted query flow not run |
| FR-05 Visibility | Private default; publish/unpublish transitions; owner/public read scopes | IMPLEMENTED BUT UNVERIFIED — domain transition tests pass; cross-user requests not run |
| FR-06 Garden | One plant view per entry; category mapping; owner/public garden projections | IMPLEMENTED BUT UNVERIFIED — mapping test passes; persisted garden changes not run |
| FR-07 Community feed | Authenticated, paginated public-entry feed | IMPLEMENTED BUT UNVERIFIED — service/browser data flow not run |
| FR-08 Profile | Owner display-name settings and public-only member projection | IMPLEMENTED BUT UNVERIFIED — database-backed profile flows not run |
| FR-09 Dashboard | Owner counts, recent entries, garden preview and create shortcut | IMPLEMENTED BUT UNVERIFIED — requires PostgreSQL-backed user data |
| FR-10 UX and accessibility | Responsive original styles, labels, focus styles, empty/error states and reduced-motion handling | PARTIALLY VERIFIED — guest pages visually inspected on desktop and at 360 px; authenticated layouts, keyboard and contrast audit remain |
| FR-11 Deployment readiness | Setup guide, CI workflow, fictional seed path, generated migration and Release publish | PARTIALLY IMPLEMENTED — migration/app startup and CI have not run with PostgreSQL |
| FR-12 Shared-host moderation | Not included for the documented supervised/local demo scope | NOT IMPLEMENTED — required before unrestricted shared posting |
| NFR-01 Privacy | Server-derived current user, owner-scoped queries and public-only projections | IMPLEMENTED BUT UNVERIFIED — two-user tests skipped |
| NFR-02 Security | Identity, antiforgery pipeline, parameterized EF, output encoding, cookie configuration and no-store for signed-in pages | IMPLEMENTED BUT UNVERIFIED — complete mutation/security regression remains |
| NFR-03 Reliability and integrity | Domain validation, constraints, concurrency token, owner checks and migration | PARTIALLY VERIFIED — domain/model tests pass; PostgreSQL behavior not run |
| NFR-04 Performance | Feed/list/garden pagination and indexes | IMPLEMENTED BUT UNVERIFIED — no seeded workload or latency benchmark run |
| NFR-05 Accessibility | Semantic forms, labels, focus and responsive styles | PARTIALLY VERIFIED — no complete keyboard/contrast audit |
| NFR-06 Maintainability | Locked dependencies, editorconfig, formatting, migration and CI source | PARTIALLY VERIFIED — local checks pass; CI not executed |
| NFR-07 Recoverability | Documentation describes backup expectations | NOT IMPLEMENTED — no hosted database or backup/restore rehearsal |
| NFR-08 Deployment | Release artifact and production configuration guidance | PARTIALLY IMPLEMENTED — publish passes; host, HTTPS/proxy, persistent keys and production smoke tests remain |

## Implemented features

- Handle/password accounts through ASP.NET Core Identity; secure cookie configuration, lockout and POST logout.
- Authenticated dashboard, private-first journal create/read/edit/delete, fixed categories and visibility filters.
- Six category-to-plant mappings and entry-derived owner gardens; no separately persisted plant records.
- Member-only community feed and profiles using public-only entry projections.
- Server-side ownership/active-account checks, optimistic concurrency token, validation, UTC timestamps, PostgreSQL checks/indexes and private no-store response headers for authenticated requests.
- Original CSS-based botanical visual identity, responsive shell, accessible labels/focus treatment and per-component Interactive Server category guide.
- Fictional Development-only Alice/Bob seed option, xUnit/WAF tests, opt-in PostgreSQL migration test, two-context Playwright scenario and PostgreSQL-backed GitHub Actions workflow.

## Technology stack and architecture

- ASP.NET Core Blazor Web App, Razor Components, C#, .NET 10 (`net10.0`), SDK 10.0.402.
- Static SSR for account and data routes; only the static category guide opts into Interactive Server rendering.
- ASP.NET Core Identity; EF Core/Identity EF 10.0.15; Npgsql EF provider 10.0.4; PostgreSQL 16 target.
- xUnit, `WebApplicationFactory` 10.0.13 and Microsoft Playwright 1.64.1.
- Modular monolith: Razor pages call scoped services; services enforce authorization and query projections; EF Core persists one journal record per entry. Plants are derived views.

## Database and migration status

- Generated migration: `20261207104915_InitialPostgreSql` under `src/BloomLog.Web/Data/Migrations/`.
- `dotnet ef migrations has-pending-model-changes` reports no changes since the generated migration.
- The migration has **not** been applied. `localhost:5432` has no responding PostgreSQL server and Docker's daemon is unavailable. The migration list could identify the generated migration but could not query applied status.
- The application's configured provider is PostgreSQL. The scaffold SQLite file was left untouched, is ignored by Git and is not used as an application/test database.

## Build, tests and release evidence

- `dotnet restore BloomLog.slnx --locked-mode`: passed.
- `dotnet build BloomLog.slnx -c Release --no-restore`: passed, 0 warnings and 0 errors.
- `dotnet format BloomLog.slnx --verify-no-changes --no-restore`: passed.
- `dotnet test BloomLog.slnx -c Release --no-build`: 17 passed, 0 failed, 2 skipped. Skips: PostgreSQL migration test and two-member Playwright flow.
- `dotnet ef migrations has-pending-model-changes`: passed; no pending model changes.
- `dotnet list BloomLog.slnx package --vulnerable --include-transitive`: no vulnerable packages reported by the active NuGet source.
- `dotnet publish src/BloomLog.Web/BloomLog.Web.csproj -c Release --no-restore`: passed.
- Browser inspection: landing, register and login rendered; guest access to Community redirected to login. Desktop landing and 360 px registration layouts were captured and reviewed interactively, but not saved as files. No authenticated dashboard/garden screenshot exists.
- PostgreSQL migration application, registration/login mutation, two-user privacy, garden updates, browser CRUD flow, CI execution, backup/restore and production startup were not verified.

## Setup and finals demonstration

Follow [README.md](../README.md) for prerequisites, User Secrets, PostgreSQL setup, migrations, startup, tests and publish commands. Use [demo-script.md](demo-script.md) only with a disposable database and fictional accounts; the full walkthrough needs PostgreSQL and the skipped Playwright/browser flow should be completed before presenting it as rehearsed.

During this run the guest-only preview was available at `http://127.0.0.1:5080/`; it used a placeholder connection string and did not establish a database connection. Do not treat that URL as a functioning journal demo.

## Blockers and deployment assessment

- No PostgreSQL service is running or available locally; the Docker daemon cannot be reached. This blocks migration application, database constraints, account/session persistence, CRUD integration, garden/feed data, two-user privacy verification and the Playwright end-to-end flow.
- The GitHub Actions workflow is implemented but has not been run.
- Account recovery/email verification, FR-12 moderation, production hosting/proxy configuration, persistent Data Protection key storage, backup/restore and production smoke checks are not implemented or verified.

**Deployment readiness: NOT READY.** The code compiles and publishes, but database-backed acceptance and operational safeguards remain unverified or unfinished. Start by providing a disposable PostgreSQL 16 instance, then run the instructions in README and complete CI and the two-user browser flow before the finals demo.
