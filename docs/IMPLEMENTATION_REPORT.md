# BloomLog implementation report

Updated 2026-12-07. Status reflects implementation and evidence from this development run.

## Executive summary

BloomLog is implemented as a Blazor Web App on .NET 10 with Identity, PostgreSQL persistence, private-first journals, derived gardens, a member-only community feed and public member profiles. The complete local MVP flow was exercised against a temporary PostgreSQL 16 cluster: all 19 automated tests passed, including a two-account Playwright run. The application builds and publishes in Release, both migrations apply, and desktop/mobile screenshots are saved in `docs/evidence/`.

The local finals demonstration is ready for the tested flows when supplied a configured PostgreSQL database. The project is **not ready for unrestricted public deployment**: moderation, account recovery, production hosting controls and backup/restore work remain. GitHub Actions was configured but not run. Full solution `dotnet format` hung in this environment; the folder-based whitespace check passed.

## Overall project status

| Phase | Status | Evidence and remaining work |
|---|---|---|
| 1 — Planning and Engineering Foundation | PARTIALLY IMPLEMENTED | Specification/roadmap reviewed; .NET 10, Npgsql, locked packages, two migrations, CI source and setup docs are present. PostgreSQL migration paths and Release build passed; independent clean-clone setup and CI execution remain. |
| 2 — Authentication and Application Shell | PARTIALLY IMPLEMENTED | Registration, login, logout and protected-route behavior passed in the two-account browser flow. Profile settings, CSRF rejection, unsafe return URL, lockout and inactive-account cases need dedicated tests. |
| 3 — Journal and Data Integrity | PARTIALLY IMPLEMENTED | PostgreSQL constraints/migrations, create/edit/delete, ownership checks, private/public transitions and category updates passed. Filter/pagination edges, tampered fields, XSS and browser-level stale-write conflicts remain unverified. |
| 4 — Virtual Garden and Community | PARTIALLY IMPLEMENTED | Garden reflects entries/category/deletion; feed and public-profile visibility changes passed with two accounts. Multi-page, inactive-user, cache-history and broader accessibility cases remain. |
| 5 — Quality Assurance, Deployment and Presentation | PARTIALLY IMPLEMENTED | 19/19 tests, Release build/publish, migration checks, dependency scan and screenshots passed. CI, full formatter, accessibility/load audits, production deployment, backup/restore and a live presentation rehearsal remain. |

## Requirements traceability

| Requirement | Status | Evidence / remaining gap |
|---|---|---|
| FR-01 Registration | VERIFIED | Alice and Bob registered through the production Identity form in isolated browser contexts. Duplicate/weak-password edge cases are not part of the browser run. |
| FR-02 Login/logout | VERIFIED | Login, logout, protected route redirect after logout and login again passed. CSRF-specific negative tests and unsafe return URLs remain. |
| FR-03 Journal CRUD | VERIFIED | Create, read, edit and confirmed delete passed with persistent PostgreSQL storage and owner checks. |
| FR-04 Categories and filters | PARTIALLY IMPLEMENTED | Six categories and category-to-plant behavior are implemented and the edit flow passed; query filters, pagination and invalid-filter cases need dedicated coverage. |
| FR-05 Visibility | VERIFIED | New entries default private; publish/unpublish changed the community response and made a private direct URL return 404. |
| FR-06 Virtual garden | VERIFIED | One derived plant per entry; category update changed the profile/garden plant, and deletion removed the entry/plant. |
| FR-07 Community feed | VERIFIED | Bob saw Alice's public content and not private content; transitions were visible on fresh requests. |
| FR-08 Profiles | PARTIALLY IMPLEMENTED | Public-only member profile behavior passed. Owner display-name settings were implemented but not exercised in the browser flow. |
| FR-09 Dashboard | VERIFIED | PostgreSQL-backed counts, recent entries and plant preview appeared in the captured dashboard. |
| FR-10 UX/accessibility | PARTIALLY IMPLEMENTED | Original responsive styling was visually inspected at 1440 px and 360 px; the mobile page had no horizontal overflow. Tablet, full keyboard, contrast and assistive-technology reviews remain. |
| FR-11 Release readiness | PARTIALLY IMPLEMENTED | Setup docs, PostgreSQL migrations, Release build/publish and local browser flow pass. CI and host-specific startup are unverified. |
| FR-12 Shared-host moderation | NOT IMPLEMENTED | The project is scoped to a supervised/local finals demo. Moderation and reporting are required before unrestricted public posting. |
| NFR-01 Privacy | VERIFIED for tested paths | Server-side owner/public query boundaries, private direct URL and non-owner edit 404, plus publish/unpublish feed behavior passed. Other tampering paths remain. |
| NFR-02 Security | PARTIALLY IMPLEMENTED | Identity hashing/lockout, antiforgery forms, owner checks, EF parameterization and encoding protections are implemented. CSRF negative, XSS, safe-return-url and inactive-account audits remain. |
| NFR-03 Reliability/integrity | PARTIALLY IMPLEMENTED | PostgreSQL constraints/indexes/FK, publication invariants and domain concurrency token passed their tests. End-to-end stale database conflict testing remains. |
| NFR-04 Performance | IMPLEMENTED BUT UNVERIFIED | Bounded pagination and indexes exist; no workload benchmark was run. |
| NFR-05 Accessibility | PARTIALLY IMPLEMENTED | Semantic labels, visible focus and mobile reflow are present; full keyboard and contrast audit remains. |
| NFR-06 Maintainability | VERIFIED for local checks | Locked restore and Release build passed; folder-based whitespace check passed. Full solution style formatter stalled. |
| NFR-07 Recoverability | NOT IMPLEMENTED | Backup/restore was not configured or rehearsed. |
| NFR-08 Deployment | PARTIALLY IMPLEMENTED | Release artifact and environment guidance exist; production host, HTTPS/proxy, persistent key storage and production smoke test remain. |

## Implemented application

- ASP.NET Core Identity registration, login, lockout and antiforgery-protected POST logout; display-name settings.
- Authenticated dashboard, journal list and filters, static SSR entry creation/detail/edit/delete, server validation and private-by-default behavior.
- Six fixed categories, UTC timestamps, publication timestamps, optimistic concurrency token and PostgreSQL constraints/indexes.
- One category-mapped plant per journal entry, derived at read time; owner garden, public garden projection, paged community feed and public member pages.
- Current-user ownership enforcement in scoped services, active-account checks, public-only projections and safe plain-text rendering.
- Original CSS botanical design, responsive navigation/cards/forms, accessible labels/focus states, reduced-motion behavior and a presentation-only Interactive Server plant guide.
- Development-only fictional seed command, unit/domain tests, `WebApplicationFactory` tests, real PostgreSQL migration checks, isolated-context Playwright flow, GitHub Actions source and demo documentation.

## Technology stack and architecture

- ASP.NET Core Blazor Web App, C#, Razor Components and .NET 10 (`net10.0`); SDK 10.0.402/runtime 10.0.13.
- Static SSR for account and journal routes; Interactive Server only for the static garden guide.
- ASP.NET Core Identity; EF Core 10.0.15; Npgsql EF provider 10.0.4; PostgreSQL 16.16 in verification.
- xUnit, `WebApplicationFactory` 10.0.13 and Microsoft Playwright 1.64.1.
- Modular monolith: Razor pages call scoped application services; services derive the authenticated user and enforce owner/public scopes; EF Core persists a single `JournalEntry`. Plants are projections, never separate records.

## Database and migration status

- Migrations: `20261207104915_InitialPostgreSql` and `20261207112444_IdentitySchemaV2` under `src/BloomLog.Web/Data/Migrations/`.
- Fresh and upgrade migrations were applied against disposable PostgreSQL test databases. `bloomlog_test` records both migrations in `__EFMigrationsHistory`; the migration test verified category, visibility and publication constraints, required indexes and owner-delete cascade behavior.
- `dotnet ef migrations has-pending-model-changes` reports no pending model changes.
- PostgreSQL is the application's configured database. No SQLite or in-memory application database is used. The ignored scaffold SQLite file was preserved and unused.
- No pre-existing or production database was modified. The temporary test cluster/database is not a deployment target.

## Build, test and release results

- `dotnet restore BloomLog.slnx --locked-mode`: passed.
- `dotnet build BloomLog.slnx -c Release --no-restore --disable-build-servers -m:1`: passed, 0 warnings and 0 errors.
- `dotnet test tests/BloomLog.Tests/BloomLog.Tests.csproj -c Release --no-build`: **19 passed, 0 failed, 0 skipped**.
- The browser test passed registration, private/public creation, private direct-URL 404, non-owner edit 404, visibility changes, category/plant update, public profile/feed, confirmation delete, mobile garden, interactive guide, logout, protected-route redirect and login again.
- `dotnet ef migrations list` and `__EFMigrationsHistory`: both migrations present/applied; `has-pending-model-changes`: no changes.
- `dotnet format whitespace --folder . --verify-no-changes`: passed. Full solution `dotnet format ... --verify-no-changes` stalled without output and was interrupted; no full-style-pass claim is made.
- `dotnet list BloomLog.slnx package --vulnerable --include-transitive`: no vulnerable packages reported by the active NuGet source.
- `dotnet publish src/BloomLog.Web/BloomLog.Web.csproj -c Release --no-restore -o artifacts/publish`: passed.
- Screenshots: [desktop dashboard](evidence/bloomlog-desktop-dashboard.png), [360 px mobile garden](evidence/bloomlog-mobile-garden.png). Both were reviewed; the mobile test asserted no horizontal overflow.

## Key files

- `src/BloomLog.Web/Program.cs` — service configuration, Identity, middleware and endpoints.
- `src/BloomLog.Web/Domain/JournalEntry.cs` and `PlantRegistry.cs` — entry rules and derived plant mapping.
- `src/BloomLog.Web/Services/JournalService.cs` — owner/public data scopes and journal operations.
- `src/BloomLog.Web/Data/ApplicationDbContext.cs` and `Data/Migrations/` — PostgreSQL model and schema history.
- `tests/BloomLog.Tests/` — domain, HTTP, PostgreSQL and browser tests.
- `docs/test-report.md`, `docs/decisions.md`, `docs/demo-script.md` and `docs/evidence/` — evidence and handoff.

## Startup and finals demonstration

Follow [README.md](../README.md) to configure PostgreSQL and User Secrets, apply migrations and start the app. Use a disposable database and the Development-only fictional seed option or fresh fictional test accounts. The verified browser run used `http://127.0.0.1:5080`; that temporary app is stopped and the URL is not currently served.

For the demo, show the dashboard, My Journal, My Garden, then sign in as a second fictional member to inspect Community and a public member profile. Publish and privatize an entry, demonstrate the direct private URL returning 404, change its category and delete it. See [demo-script.md](demo-script.md). The automated end-to-end flow passed; a live presentation rehearsal was not performed.

## Known limitations and deployment assessment

- FR-12 moderation/reporting, account recovery/email verification, backup/restore and production operations are not implemented or verified.
- CI is configured but GitHub Actions was not run. Full formatter verification, performance/load tests, tablet/a11y audits, production proxy/HTTPS/key persistence and production smoke tests remain outstanding.
- Some roadmap security negatives (CSRF 400, unsafe return URLs, inactive accounts, tampered ownership and browser-level stale database conflicts) need additional tests.

**Final assessment: Local finals-demo flows are verified; unrestricted public deployment is NOT READY.**
