# BloomLog — Project Specification & Development Standards

| Document field | Value |
|---|---|
| Project | BloomLog (working title) |
| Version | 2.0 — Blazor-required baseline |
| Status | Ready for team review; not an implemented system |
| Product type | Responsive web application |
| Release target | Finals-project MVP |
| Companion document | [DEVELOPMENT_PHASES.md](DEVELOPMENT_PHASES.md) |

> This document is the requirements baseline. The companion roadmap defines the order of implementation and its completion gates. Requirements marked MUST are release requirements; SHOULD items can be deferred with a recorded reason; COULD items are optional. Blazor is mandatory per the project requirement. Other technical decisions are proposed defaults to validate in Phase 1; do not switch to a non-Blazor UI framework.

## 1. Product definition

BloomLog is a digital journal inspired by Substack's publishing experience, Letterboxd's activity logging, and Forest's plant-based visual motivation. Users document daily life, movies, books, games, hobbies, and other experiences. Each saved entry contributes a plant to a personal digital garden. Entries are private by default but can be shared with other users.

**Product promise:** Every memory you record becomes something that grows.

### 1.1 Goals

- Give users a straightforward place to record and revisit their experiences.
- Combine written journaling and a visually meaningful activity history.
- Let users control what they share without accidentally exposing private content.
- Deliver an end-to-end, database-backed web application that the group can explain, maintain, test, and demonstrate during finals.

### 1.2 Audience and assumptions

Target users are students, hobbyists, and anyone who wants a personal activity journal. The initial release assumes a small classroom/demo audience, one language (English), and one device-independent website. No evidence of an existing user base or real deployment is assumed. Blazor is required. Deadline, team size, grading rubric, hosting budget, and any additional mandated technologies have not been supplied.

## 2. Scope and priorities

| Priority | Feature | Release boundary |
|---|---|---|
| MUST | Account registration, login, logout | Username/password; ASP.NET Core Identity authentication cookies |
| MUST | Personal dashboard and journal | Create, read, edit, delete, list and filter own entries |
| MUST | Entry categories | Six fixed categories; no custom categories in MVP |
| MUST | Private/public visibility | Per-entry control; private by default |
| MUST | Personal garden | Exactly one derived plant per saved entry |
| MUST | Community feed | Chronological public entries from members; paginated |
| MUST | Member profiles | Handle, display name, public entries and public-only garden; owner has private dashboard |
| MUST | Responsive layouts and accessible controls | Mobile and desktop; keyboard usability |
| MUST | Tests, setup guide, demo data and release documentation | Reproducible installation and demonstration |
| SHOULD | Basic moderation, rate limiting and abuse prevention | Minimum staff hide action and login/register throttling required for a shared online deployment; local demo may use documented manual controls |
| COULD | Search users, follow/unfollow, likes, comments, ratings, custom plants, streaks, image uploads | Separate backlog; no dependency from MVP |

**Explicitly excluded:** external movie/book/game catalog integrations; AI-generated entries or recommendations; chat; payments; subscriptions; real-time notifications; mobile apps; collaborative journals; rich HTML editor; timed plant growth; email publishing; full moderation portal; email verification/password recovery workflows. The latter account recovery features must be reconsidered before a real public launch; a supervised class demo may use staff-assisted reset.

The MVP does not copy the complete feature sets, branding, artwork, or UI of its inspiration products. Use original or properly licensed assets.

## 3. Roles and visibility contract

| Capability | Guest | Member (not owner) | Entry owner | Staff |
|---|---|---|---|---|
| View landing page / sign in / register | Yes | Yes (redirect where useful) | Yes | Yes |
| View public feed/profile/entry | No | Yes | Yes | Yes |
| View private entry or its plant | No | No | Yes | No through ordinary app views |
| Create entries | No | Own only | Own only | Own only |
| Edit/delete another member's entry | No | No | No | No through ordinary app views |
| Hide reported public content | No | No | No | If moderation enabled |

**Public** means visible to all authenticated members, not the open internet. This is a proposed MVP interpretation of the original public/private idea. Explain it next to the visibility control. **Private** means visible only to the owner in normal application use. It does not mean end-to-end encryption or protection from authorized database operators; communicate this distinction and restrict operator access. Staff admin access must be limited and must not be presented as a normal way to inspect journals.

### 3.1 Authorization rules (mandatory)

- Server checks authentication and ownership on every protected operation; hiding a button is not authorization.
- Read rule: authenticated AND (owner OR (public AND not hidden, if moderation is enabled)). For MVP without moderation, omit the hidden predicate.
- Write rule: authenticated AND owner. Derive author from the authenticated session, never from a submitted field.
- An authenticated non-owner accessing a private, hidden, or nonexistent entry receives the same 404 response. Unauthorized edit/delete requests also return 404. Unauthenticated protected requests redirect to login on a new HTTP request.
- Feed, member profiles, plant lists, counts, filters, pagination and metadata must apply the same visibility rules. On member-profile pages use public, non-hidden data even when the owner visits their own community profile. Private history is available in My Journal/My Garden only.
- Changing a public entry to private removes it from subsequent community requests immediately after commit. It cannot retract information another person previously viewed or copied. Do not use shared caching for protected pages; emit private/no-store cache controls for entry, garden and profile responses.

## 4. Functional requirements and acceptance criteria

| ID | Requirement | Acceptance criteria |
|---|---|---|
| FR-01 | Register account | Valid unique normalized handle and strong password create one account; duplicate/invalid input fails clearly; password is hashed. |
| FR-02 | Login/logout | Valid credentials establish a session; invalid credentials do not; logout uses antiforgery-protected POST and clears the current authentication cookie; protected pages require login. |
| FR-03 | Manage journal entries | Member can create, view, update and confirm deletion of own entries; invalid submissions retain safe field values and cause no unintended writes. |
| FR-04 | Category and filters | Exactly one valid category per entry; own journal filters by category and visibility; results are deterministic and paginated. |
| FR-05 | Visibility | New entries default to private; owner can explicitly publish/unpublish; authorization holds on direct URLs and forged requests. |
| FR-06 | Garden | Each saved entry corresponds to one plant; category edits change plant type; text edits do not add plants; deletion removes it; community garden shows only public visible entries. |
| FR-07 | Community feed | Authenticated members see visible public entries, newest publication first, with author, category, excerpt and entry link; empty and pagination states work. |
| FR-08 | Profile | Member can update own display name; public handle is immutable in MVP; community profile exposes only approved public fields and eligible entries/plants. |
| FR-09 | Dashboard | Owner sees own recent entries, private/public counts, garden preview and create-entry shortcut; totals match database. |
| FR-10 | UX and accessibility | All core flows work at 360 px and desktop widths, by keyboard, with labeled inputs, visible focus and readable text; errors and empty states are meaningful. |
| FR-11 | Deployment readiness | New setup from docs works; migrations apply; demo data uses fictional identities; checks and tests pass; no secrets tracked. |
| FR-12 | Optional shared-host moderation | Staff can hide/restore an entry without editing its text; hidden items disappear from all community surfaces; owner can still access and delete own entry. Restoration never makes a private entry public. Staff action is restricted and logged. |

FR-12 is mandatory only if a shared online release enables posting by people outside the supervised demo group. It is not a substitute for a reporting process and safety policy in a real public launch.

## 5. Business rules

### 5.1 Entry fields and validation

| Field | Rule |
|---|---|
| Title | Required; trim; 1–120 characters |
| Body | Required plain text; non-whitespace; maximum 10,000 characters |
| Category | Required; one of six controlled values |
| Visibility | PRIVATE or PUBLIC; default PRIVATE on the server |
| Author | Assigned server-side; immutable |
| Dates | Server-generated timezone-aware UTC timestamps; display in the agreed demo timezone or user-local time consistently |

Use plain text for MVP. Escape all user-provided text when rendering, including titles, excerpts, display names and errors. Preserve line breaks safely; never interpret body text as executable HTML. Validate using server-side input DTOs and domain rules even if client-side validation is present. Razor encodes ordinary strings; never render user content as `MarkupString` or raw HTML. No attachments or image URLs are accepted in the MVP.

### 5.2 Publication and deletion

- First save as public sets `published_at` to server time; private saves leave it null.
- Private → public sets a new publication timestamp. Public → public edits preserve it. Public → private clears it.
- Community feed sorts by `published_at DESC, id DESC`; My Journal and My Garden sort by `created_at DESC, id DESC`. Use stable ordering with the ID as a tie-breaker.
- Delete requires an explicit confirmation and a CSRF-protected POST. Entry deletion is permanent in the live database and removes the derived plant. Backups may retain historical copies until expiration. No soft delete or restore feature in MVP.
- Duplicate submission mitigation: disable submit while pending where supported and use POST/Redirect/GET on static SSR forms. Two separately accepted create requests represent two entries; exactly-once network retry semantics are outside MVP.

### 5.3 Plant representation

| Category value | Label | Plant key |
|---|---|---|
| PERSONAL | Personal Journal | seedling |
| MOVIE | Movies | sunflower |
| BOOK | Books | fern |
| GAME | Games | cactus |
| HOBBY | Hobbies | tulip |
| OTHER | Others | clover |

A plant is a **derived view of a journal entry**, not a separate collectible or database record. Plant identity is the entry UUID. Maintain a single category-to-plant mapping. This eliminates synchronization bugs and duplicate plants caused by creating a separate plant record. No random assignment, timers, points, watering, death, or penalizing inactivity. Show a responsive paginated garden (e.g., 24 plants/page) with text labels and links to accessible entries. A deleted or inaccessible entry must never leave a ghost plant.

## 6. Required Blazor architecture

Use a single ASP.NET Core **Blazor Web App** with C# Razor components (`.razor`), server-side execution, EF Core and PostgreSQL. Blazor is mandatory; the following versions and render-mode choices are recommended defaults. No separate JavaScript frontend, WebAssembly client, REST API, or microservice is needed for the MVP.

| Layer | Baseline |
|---|---|
| Language / runtime | C# / .NET 10 LTS (`net10.0`); pin a supported SDK patch in `global.json` |
| UI / host | ASP.NET Core Blazor Web App; Razor components, HTML5, CSS isolation, minimal JavaScript only if necessary |
| Render modes | Static server-side rendering (SSR) for account, journal, dashboard, garden and community routes; per-component `InteractiveServer` for the garden legend/help toggle (no sensitive state) |
| Data access | EF Core 10 with `Npgsql.EntityFrameworkCore.PostgreSQL` 10.x, compatible exact versions pinned |
| Database | PostgreSQL 16 (or supported compatible version agreed in Phase 1) |
| Authentication | ASP.NET Core Identity, cookie authentication, `UserManager`, `SignInManager`, password hashing, lockout |
| Tests | xUnit, `WebApplicationFactory` HTTP integration tests, Playwright browser tests, optional bUnit for isolated interactive components |
| CI | .NET CLI, locked NuGet restore, PostgreSQL service, migration and regression checks |
| Deployment | Single ASP.NET Core/Kestrel process + persistent PostgreSQL, HTTPS reverse proxy if hosted; local fallback |

.NET 10 is a supported LTS baseline; verify the instructor's required SDK and installed tools before scaffolding. Keep EF Core, Identity packages, Npgsql provider and `dotnet-ef` on compatible versions. Record exact versions rather than assuming every latest package is compatible.

```mermaid
flowchart LR
    B[Browser] -->|HTTPS forms and navigation| W[ASP.NET Core Blazor Web App]
    B <-->|SignalR: presentation only| I[Interactive Server legend]
    W --> A[Identity and cookie authentication]
    W --> J[Journal service and access policies]
    W --> G[Garden and community projections]
    G --> J
    A --> E[EF Core ApplicationDbContext]
    J --> E
    E --> D[(PostgreSQL)]
```

### 6.1 Module boundaries

- `Components/Account`: template Identity components, adapted for username login/register and profile settings.
- `Components/Pages`: routable Razor components for landing, dashboard, journal, garden, community and members.
- `Components/Shared` and `Components/Layout`: reusable forms, entry cards, plant tiles, pagination, layout and validation UI.
- `Domain`: `JournalEntry`, category/visibility enums and publication invariants.
- `Services`: `JournalService`, `JournalQueries`, `GardenService`, `CommunityService`, `CurrentUser` and profile logic. Accept explicit input DTOs; derive user identity on the server. Never trust a user ID from a form.
- `Data`: `ApplicationUser`, `ApplicationDbContext`, EF configuration and migrations. Query projections use `AsNoTracking`, async I/O, bounded pagination and cancellation tokens where practical.
- Keep dependencies simple: components -> services -> EF Core; no generic repository abstraction or separate API required. Use dependency injection and testable services rather than embedding business logic in `.razor` markup.

### 6.2 Blazor render-mode and lifecycle contract

- Scaffold a Blazor Web App with Individual Accounts, Server interactivity and **per-page/component** interactivity (not global interactivity). Keep `Routes` static by default. Enable interactive server services/endpoints but opt in explicitly with `@rendermode InteractiveServer` on presentation-only components. Do not add a `.Client` project.
- Identity account components MUST stay static SSR; sign-in, registration, sign-out and cookie changes occur in normal HTTP request/response flows. Retain the template's cookie and Identity endpoint setup; adapt deliberately rather than reinventing authentication.
- All sensitive reads and writes are static SSR requests in MVP. Forms use `EditForm`, unique `FormName`, `[SupplyParameterFromForm]` input models, `DataAnnotationsValidator`, and server-side validation. Configure `UseAntiforgery`; raw HTML POST forms must include `AntiforgeryToken`. Never perform writes in component initialization or prerendering.
- Use `[Authorize]` on protected routable components, plus server-side resource checks inside services; `AuthorizeView` is presentation only. Use authenticated claims and verify active account status. Define consistent 404 behavior for inaccessible entries before the response starts; use `NavigationManager.NotFound()` in .NET 10 static SSR and verify actual HTTP status with integration tests. Disable streaming rendering for protected detail/forms if it would commit headers early.
- Use request-scoped `ApplicationDbContext` for static SSR and template Identity. The small interactive legend must not query the database, accept private data, or change journal state. If approved later, interactive database operations need a factory-created context per operation (`IDbContextFactory<T>`), fresh authorization and a pending-operation guard; never share a long-lived circuit-scoped context across event handlers.
- For authenticated/sensitive navigation use fresh server requests; disable enhanced navigation/form handling where needed for reliable logout, auth redirects, no stale DOM, and HTTP status handling. Test browser back/forward and separate tabs; disable shared caching, clear sensitive component state when leaving protected routes, and do not promise retraction of already rendered content.
- Interactive UI must tolerate reconnect failure and fall back to readable static legend labels. If the instructor mandates full Interactive Server CRUD, revise the access, circuit revalidation, DbContext lifetime, and acceptance tests before implementing it; never merely turn on global interactivity.

### 6.3 API and configuration policy

No separate REST API in MVP. Data stays on the server; form endpoints and Razor component routes constitute the application interface. Use `appsettings.json` for non-secret defaults, .NET User Secrets locally, `ConnectionStrings__DefaultConnection` and other environment/host secrets in deployment. Use the template's middleware ordering for authentication, authorization and antiforgery. Disable detailed errors and EF sensitive-data logging outside local synthetic-data debugging. Persistent ASP.NET Core Data Protection keys must be protected and survive hosted restarts. Do not create custom session tokens or store credentials in browser storage.

## 7. Data model

```mermaid
erDiagram
    USER ||--o{ JOURNAL_ENTRY : owns
    USER {
        string id PK
        string username UK
        string normalized_username UK
        string password_hash
        string display_name
        boolean is_active
        datetime created_at
    }
    JOURNAL_ENTRY {
        uuid id PK
        string author_id FK
        string title
        text body
        string category
        string visibility
        datetime created_at
        datetime updated_at
        datetime published_at
        uuid version
    }
```

### 7.1 User

Create `ApplicationUser : IdentityUser` before the initial migration; keep the default string Identity primary key and configure `ApplicationDbContext : IdentityDbContext<ApplicationUser>`. The ER diagram is logical; Identity also creates its standard tables for roles, claims, logins, tokens, etc. Keep `UserName`/`NormalizedUserName`, `PasswordHash`, security stamp and lockout behavior managed by Identity. Add `DisplayName`, `IsActive` (default true) and `CreatedAt` UTC. Enforce inactive-account rejection on login and protected requests. Username: lowercase ASCII letters/digits/underscore, 3–30 characters, normalized consistently on registration/login. Identity's unique normalized username index prevents duplicate registration races; handle `IdentityResult` errors and constraint conflicts without exposing details. `DisplayName`: optional, trimmed, max 60; fallback to username. No email requirement in this supervised MVP; adapt generated email-based registration/login components and disable confirmed-email requirement only for the demo, remove unusable email/recovery links, and never fabricate an email delivery service. Do not expose security fields. Provide staff-assisted data removal; public deployment requires an account recovery and verification plan.

### 7.2 JournalEntry

| Column | Type / constraints |
|---|---|
| id | UUID primary key, generated server-side |
| author_id | Identity string key, NOT NULL foreign key to AspNetUsers.Id; cascade on deliberate account deletion |
| title | VARCHAR(120), NOT NULL |
| body | TEXT, NOT NULL; application length/blank validation |
| category | VARCHAR(16), NOT NULL; check against allowed values |
| visibility | VARCHAR(8), NOT NULL; default PRIVATE; check allowed values |
| created_at / updated_at | PostgreSQL `timestamptz`, NOT NULL; UTC `DateTimeOffset` (offset zero) or UTC `DateTime` |
| published_at | Nullable `timestamptz`; check PUBLIC iff non-null |
| version | UUID concurrency token; required; regenerated on mutation |
| is_hidden (conditional FR-12) | Boolean default false; staff-managed only |

Use database constraints for enum values and publication consistency. Implement visibility transitions in a single write/transaction; do not permit bulk updates or staff edits that bypass the publication rule. Use an explicit application-managed concurrency token (`Guid Version`) configured with EF Core `IsConcurrencyToken()`. Include it in edit/delete DTOs, compare on submit and update on each mutation. Handle `DbUpdateConcurrencyException` with a safe reload/retry message; stale edits must not silently overwrite newer changes. Apply owner-scoped lookup and concurrency condition to every mutation. Use enum-to-string conversion with explicit stable values and database check constraints; C# enum parsing alone is not validation. No draft state other than private; no separate Category, Plant or FeedEntry table is needed for fixed categories. If FR-12 is enabled, use restricted staff actions and record moderation events with actor, entry ID, action and timestamp; avoid storing journal text in audit logs.

**Indexes:** `(author_id, created_at, id)` for owner list; `(visibility, published_at, id)` for feed; `(author_id, visibility, published_at, id)` for public profile queries. Use FK/default indexes where adequate; add indexes after measuring query needs. Apply deterministic sort and pagination. Project required author fields with a SQL join via LINQ; avoid lazy loading/N+1. For moderation, add a separate minimal audit entity and transactionally persist its event with the visibility change.

**Migration policy:** commit migrations with model changes, never reset shared data to fix a migration, test from an empty database and prior phase, and back up before destructive changes. Document any irreversible change.

## 8. Routes and interaction contract

Blazor static SSR component routes are the MVP interface; a separate JSON API is not required. Use `@page` and route constraints; account URLs below are template-aligned, and any aliases must preserve the template POST/antiforgery behavior.

| Method | Route | Responsibility / access |
|---|---|---|
| GET | `/` | Landing; guest-accessible |
| GET, POST | `/Account/Register`, `/Account/Login` | Register/authenticate; safe redirects only |
| POST | `/Account/Logout` | End session |
| GET | `/dashboard/` | Owner-only dashboard |
| GET | `/journal/` | Owner list; `category`, `visibility`, `page` query parameters |
| GET, POST | `/journal/new/` | Create own entry |
| GET | `/entries/{id:guid}` | Owner or eligible public entry |
| GET, POST | `/entries/{id:guid}/edit` | Owner only |
| GET, POST | `/entries/{id:guid}/delete` | Owner confirmation / deletion |
| GET | `/garden/` | Owner garden; `page` and optional category filter |
| GET | `/community/` | Member-only feed; `page`, optional category filter |
| GET | `/members/{username}` | Member-only public projection; entries and paginated public garden |
| GET, POST | `/Account/Manage` | Edit own display name |
| GET | `/healthz/` | Minimal status, no sensitive configuration; suitable for host health probe |

For successful static SSR form POSTs, redirect to the relevant detail/list page with a success message (using safe local navigation and stopping further processing). For invalid forms render field errors without writing. Missing/inaccessible resources return 404; antiforgery rejection returns the framework HTTP 400 response; unsupported methods return 405. Unauthenticated protected requests redirect to a safe same-origin login destination. Invalid filters produce a documented 400 or normalized default consistently; out-of-range pages show a controlled empty/404 state. Centralize route/link construction where practical. Use `NavLink` for navigation and test route constraints, form names and query binding (`[SupplyParameterFromQuery]`).

## 9. UI/UX requirements

| Page | Primary components |
|---|---|
| Landing | Product explanation, original garden visual, register/login CTA |
| Login/register | Labeled inputs, password guidance, validation messages |
| Dashboard | Welcome, create button, total/private/public counts, recent entries, garden preview |
| My Journal | Entry list, category/visibility filter, edit/delete actions, empty state |
| Entry form/detail | Title, body, category, visible privacy selector; owner actions only |
| My Garden | Plant grid, category legend, accessible entry links, empty state |
| Community feed | Public cards, author and category, excerpt, pagination |
| Member profile | Display name/handle, eligible public entries and plants only |
| Settings | Own display-name form, logout access, concise privacy explanation |

Visual direction: calm garden aesthetic, soft natural palette, high-contrast readable typography, consistent spacing, restrained animation. Use text labels alongside plant/color indicators. Navigation: Dashboard, My Journal, My Garden, Community, Profile/Settings. On mobile, avoid horizontal overflow; maintain touch-friendly targets. Include keyboard focus, semantic headings, form error association, meaningful alternative text, reduced-motion support if animated, and contrast checks (aim for WCAG 2.2 AA). Provide empty, error, successful submission and not-found states. No external font/CDN is required to make the demo work.

## 10. Non-functional and security requirements

| ID | Requirement and verification target |
|---|---|
| NFR-01 | Privacy: two-user integration tests verify no private body, title, plant, count or excerpt leaks on community pages, direct URLs or tampered requests. |
| NFR-02 | Security: use password hashing, CSRF tokens on every mutation, secure production cookies, HTTPS, output escaping and ORM parameterization; no passwords or journal text in application logs. |
| NFR-03 | Reliability: valid create/edit/delete operations preserve invariants; invalid requests leave database unchanged. Use atomic writes and DB constraints. |
| NFR-04 | Performance: lists limited to 20 entries/page, gardens to 24/page; target <2 seconds server response at p95 on the agreed demo environment for seeded 1,000-entry read workloads, 10 concurrent sessions. This is a target to measure, not a benchmark claim. |
| NFR-05 | Accessibility: core workflows usable via keyboard; no critical contrast or unlabeled control failures in manual checks; not a claim of full WCAG certification. |
| NFR-06 | Maintainability: pinned dependencies, documented setup, committed migrations, reviewed changes, lint and test checks; no unnecessary architecture. |
| NFR-07 | Recoverability: for hosted demo, create DB backup and restore to a separate database at least once; keep backup restricted, define retention and delete demo data after assessment as agreed. |
| NFR-08 | Deployment: production sets `ASPNETCORE_ENVIRONMENT=Production`, disables detailed errors, configures allowed hosts, HTTPS/proxy trust, static assets, secrets, secure Identity cookies and persistent Data Protection keys; run deployment smoke checks. |

### 10.1 Threat model and controls

| Risk | Required mitigation |
|---|---|
| Broken object-level authorization / ID guessing | Owner/public scoped lookups; test direct requests; UUID is not authorization. |
| XSS / malicious journal content | Plain text and Razor encoding; no `MarkupString` or raw HTML rendering of user input; no executable rich text. |
| CSRF / destructive GET | CSRF protection and POST-only mutations. |
| Credential stuffing / spam | Generic login errors; Identity password validators, failed-attempt lockout (`lockoutOnFailure: true`), rate limits for account POSTs at app/host edge for shared deployment; no custom password algorithm. |
| Secret or privacy leaks | Environment configuration and User Secrets; `.env` ignored; no shared response cache; redacted logs; fictional test data; restricted DB access. |
| Abuse of public publishing | Supervised demo accounts or FR-12 staff hide action with a manual reporting/contact channel; disable open signups outside demo scope. |
| Open redirect | Framework-approved same-host redirect validation; test malicious `next` values. |

Do not claim production-grade privacy or legal compliance based on this document. If opening the site to real users, review applicable privacy requirements, account recovery, consent/notice, moderation, rate limits, retention, user data rights and incident response first.

## 11. Repository and engineering conventions

```text
bloomlog/
  BloomLog.sln (or SDK-generated .slnx)
  global.json
  .config/dotnet-tools.json
  .editorconfig
  src/BloomLog.Web/
    BloomLog.Web.csproj
    Program.cs
    appsettings.json
    Components/
      Account/              # template Identity components/endpoints
      Layout/
      Pages/                # Dashboard, Journal, Garden, Community, Members
      Shared/               # cards, forms, plant tiles, legend, pagination
      App.razor
      Routes.razor
      _Imports.razor
    Domain/
    Data/                   # ApplicationDbContext, Identity user, migrations
    Services/               # validation, commands and scoped queries
    wwwroot/                # CSS and original/licensed plant assets
  tests/
    BloomLog.Tests/         # xUnit domain and HTTP/database integration tests
    BloomLog.E2E/           # Playwright browser scenarios
  docs/
    PROJECT_SPECIFICATION.md
    DEVELOPMENT_PHASES.md
    decisions.md
    test-report.md
    demo-script.md
  .gitignore
  README.md
```

Use nullable reference types, async EF calls, PascalCase types/members, camelCase locals, explicit DTOs, constructor injection, narrow component responsibilities and CSS isolation. Avoid static mutable user state, `async void`, sync-over-async, or logging sensitive data. Configure `.editorconfig`, `dotnet format`, analyzers and agreed warnings policy. Commit migrations, NuGet lock files and local `dotnet-ef` tool manifest; exclude `bin/`, `obj/`, `.vs/`, credentials, real personal data and dumps. Use short feature branches, reviewed PRs, and license attribution. Keep connection strings out of committed settings; use User Secrets and deployment secret store. Fail startup safely when required database configuration is missing.

### 11.1 Bootstrap and reproducible commands

Illustrative commands from repository root for a new project; confirm options with the installed SDK's `dotnet new blazor --help`. Do not overwrite an existing project. The stock template may use another database provider: replace its provider with Npgsql **before** generating/applying the first real migration. Remove only un-applied template migrations and regenerate for PostgreSQL; never delete applied migration history.

```bash
dotnet new sln -n BloomLog
dotnet new blazor -n BloomLog.Web -o src/BloomLog.Web --auth Individual --interactivity Server
dotnet sln add src/BloomLog.Web/BloomLog.Web.csproj
dotnet new xunit -n BloomLog.Tests -o tests/BloomLog.Tests
dotnet sln add tests/BloomLog.Tests/BloomLog.Tests.csproj
dotnet new tool-manifest
# Install dotnet-ef at the exact EF Core 10-compatible version selected in Phase 1.
# Add Npgsql EF provider, EF design package and test dependencies at pinned compatible versions.
# Replace provider registration with UseNpgsql and configure ApplicationUser before migrations.
dotnet user-secrets init --project src/BloomLog.Web
# Set ConnectionStrings:DefaultConnection via User Secrets (local PostgreSQL only).
dotnet tool restore
dotnet ef migrations add InitialIdentity --project src/BloomLog.Web --startup-project src/BloomLog.Web
dotnet ef database update --project src/BloomLog.Web --startup-project src/BloomLog.Web
dotnet run --project src/BloomLog.Web
```

Initialize test references, `Microsoft.AspNetCore.Mvc.Testing`, package locks and Playwright project in Phase 1. Commit the tested setup commands and document platform-specific PostgreSQL and dev HTTPS certificate setup. For hosted releases use a reviewed migration script/bundle or explicit migration job, not uncontrolled migration at web startup.

## 12. Test strategy and release evidence

| Suite | Required cases |
|---|---|
| Domain / input DTO | Boundary lengths, whitespace, invalid enums, handle normalization/duplicates, password validation, publication invariant and timestamps |
| Auth | Register/login/logout, duplicate handles, bad credentials, protected routes, unsafe redirect rejection |
| Ownership | Owner CRUD; non-owner GET/POST edit/delete; author injection; nonexistent IDs; guest access |
| Privacy | Public → private, private → public, mixed visibility profile/garden/feed/counts, hidden-entry behavior if enabled, pagination and filters |
| Plant consistency | One plant per entry, text-only edit, category edit, delete, private/public change, empty garden |
| Security | Missing/invalid antiforgery token with real middleware enabled, XSS payload rendered as text, no debug traces/secrets, safe caching behavior |
| UX / E2E | Two users, full create/publish/unpublish/delete workflow, mobile/desktop, keyboard, friendly errors |
| Operations | Clean install, migrations, CI, production configuration check, backup/restore when hosted, smoke test |

Use PostgreSQL (not EF Core InMemory) for relational integration tests, including constraints, uniqueness, concurrent updates and migrations. Use xUnit for domain rules and `WebApplicationFactory<Program>` with isolated test configuration/database, real authentication cookies and antiforgery flows; expose a partial `Program` for tests if needed. Use Playwright with two separate browser contexts for UI/auth tests, including browser back/forward, new-tab logout behavior and the interactive legend's disconnected/static fallback. Optional bUnit tests may cover presentation components, but cannot replace HTTP access-control tests. Verify stale edit/delete token conflicts, double submit behavior, and no duplicate plants. Avoid testing only mocked services.

CI baseline (after tool/package locks and test configuration exist):

```bash
dotnet tool restore
dotnet restore --locked-mode
dotnet build -c Release --no-restore
dotnet format --verify-no-changes --no-restore
dotnet ef migrations has-pending-model-changes --project src/BloomLog.Web --startup-project src/BloomLog.Web
dotnet ef database update --project src/BloomLog.Web --startup-project src/BloomLog.Web
dotnet test -c Release --no-build --logger trx
dotnet publish src/BloomLog.Web -c Release -o artifacts/publish
```

Run against a dedicated disposable CI database, never production. Install Playwright browsers using the generated setup script for the test project's build output before running browser tests; start the test host with isolated settings. Run a package vulnerability review (`dotnet list package --vulnerable --include-transitive` or SDK equivalent). Verify production configuration, HTTPS/cookies, Data Protection key persistence, and deployment smoke flows on the actual host. Deployment verification is an explicit checklist, not a single framework command. Record expected/actual results, environment, commit, tester, date and unresolved issues; never mark tests passed until run.

## 13. Release and change control

MVP release requires FR-01–FR-11 accepted, relevant FR-12 controls if hosting outside the demo group, no open critical/high security or data-loss defect, all required automated tests passing, reproducible setup, a tested demo path, and a documented limitation list. A missing optional feature is not a blocker; a privacy defect is.

Before Phase 1, confirm project name, instructor requirements, deadline, team roles, SDK/package compatibility, hosting environment, public visibility semantics, categories and original plant art direction. Record decisions and scope changes in `docs/decisions.md`. Any added feature must state its benefit, acceptance criteria, security impact, owner and effect on deadline. Keep it out of the release unless it fits without jeopardizing core gates.

### Open decisions

- Blazor is mandatory. Instructor's exact .NET version, other stack constraints, rubric, deliverable format, team size and deadline: unknown.
- Deployment: local demonstration versus restricted hosted demo; choose during Phase 1.
- Brand, logo, plant assets and final product name: provisional.
- Optional social features: deferred until all core phase gates pass.

### Technical references

Official documentation for the proposed Blazor stack (consult the .NET 10 version):

- .NET lifecycle: https://learn.microsoft.com/en-us/lifecycle/products/microsoft-net-and-net-core
- Blazor render modes: https://learn.microsoft.com/en-us/aspnet/core/blazor/components/render-modes?view=aspnetcore-10.0
- Blazor authentication and authorization: https://learn.microsoft.com/en-us/aspnet/core/blazor/security/?view=aspnetcore-10.0
- Blazor forms: https://learn.microsoft.com/en-us/aspnet/core/blazor/forms/?view=aspnetcore-10.0
- Blazor navigation and Not Found: https://learn.microsoft.com/en-us/aspnet/core/blazor/fundamentals/navigation?view=aspnetcore-10.0
- Blazor and EF Core: https://learn.microsoft.com/en-us/aspnet/core/blazor/blazor-ef-core?view=aspnetcore-10.0
- EF migration tools: https://learn.microsoft.com/en-us/ef/core/cli/dotnet
- Npgsql EF Core provider: https://www.npgsql.org/efcore/
