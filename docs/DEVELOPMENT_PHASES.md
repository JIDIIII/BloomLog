# BloomLog — Five-Phase Development Roadmap

| Document field | Value |
|---|---|
| Project | BloomLog (working title) |
| Version | 2.0 — Blazor-required plan |
| Status | Local PostgreSQL-backed MVP flows verified; all five exit gates remain open for remaining criteria |
| Requirements baseline | [PROJECT_SPECIFICATION.md](PROJECT_SPECIFICATION.md) |
| Release | Finals-project MVP |

## 1. How to use this roadmap

The project is intentionally divided into exactly five implementation phases. Each phase has a defined objective, dependencies, deliverables, test requirements and exit gate. A phase is complete only when its acceptance evidence is recorded; writing code alone does not count. Requirement IDs refer to the companion specification. If requirements conflict, update the specification and decision log before implementation.

Blazor is mandatory. Use the companion specification’s .NET 10 LTS Blazor Web App, C#, ASP.NET Core Identity, EF Core 10 and PostgreSQL baseline. Use static SSR for account and sensitive data routes, and per-component Interactive Server for a presentation-only garden legend. Confirm SDK/provider compatibility and any additional instructor constraints in Phase 1; do not substitute a different frontend framework.

### Autonomous run update — 2026-12-07

| Area | Current status | Evidence / blocker |
|---|---|---|
| Specification and repository inspection | VERIFIED | Both source-of-truth documents were read in full. The starting repository contained only `docs/`; no prior app code or Git repository existed. |
| Environment | VERIFIED for local tests | .NET SDK 10.0.402/runtime 10.0.13 and PostgreSQL 16.16 verified. A temporary cluster and two disposable test databases supported the integration/browser run; Docker daemon is unavailable. |
| Locked dependency restore | VERIFIED | `dotnet restore BloomLog.slnx --locked-mode` succeeded for both projects. |
| Phase 1 foundation | PARTIALLY IMPLEMENTED | Blazor/.NET 10 solution, locked dependencies, PostgreSQL migrations, CI source and setup docs are present. Release build and migration checks pass; CI and an independent clean-clone setup remain. |
| Phase 2 accounts/shell | PARTIALLY IMPLEMENTED | Registration, login/logout and post-logout protection passed in two isolated browser contexts. Profile settings, lockout/invalid credential edges and CSRF negative tests remain. |
| Phase 3 journal | PARTIALLY IMPLEMENTED | PostgreSQL constraints and migrations, CRUD, ownership, private/public transitions and category edits passed. Filter/pagination, tampered fields, XSS and browser-level stale-write cases remain. |
| Phase 4 garden/community | PARTIALLY IMPLEMENTED | Entry-derived plants, public profile/feed updates, deletion and 360 px layout passed. Broader page-boundary and accessibility cases remain. |
| Phase 5 release | PARTIALLY IMPLEMENTED | 19 tests pass; Release build/publish, migration checks, dependency scan and screenshots are recorded. CI, full style formatting, performance/a11y audits, production operations and live rehearsal remain. |

No item below has been checked solely because code was written. The two PostgreSQL migrations were applied and verified only on temporary test databases; PostgreSQL migration commands must use an explicitly disposable or authorized database. The scaffold SQLite file was left untouched and unused. The authenticated dashboard and 360 px garden screenshots are archived in `docs/evidence/` and visually reviewed. See `docs/test-report.md` for detailed results and remaining gaps.

### Phase summary and effort allocation

| Phase | Name | Main outcome | Estimated share of effort | Dependencies |
|---|---|---|---:|---|
| 1 | Planning & Engineering Foundation | Approved scope, working repository and reproducible environment | 15% | None |
| 2 | Authentication & Application Shell | Secure accounts, sessions, navigation and profile settings | 20% | Phase 1 |
| 3 | Journal & Data Integrity | Complete owner-only journal CRUD with visibility and category logic | 25% | Phase 2 |
| 4 | Virtual Garden & Community | Derived garden, public feed, public profiles and full MVP integration | 20% | Phase 3 |
| 5 | Quality Assurance & Release | Tested, documented, demo-ready application | 20% | Phase 4 |

Percentages are planning estimates, not committed calendar dates. Reserve contingency inside the available development time. Confirm the actual deadline and team capacity before translating them into dates. If time is compressed, remove optional features and decorative polish first; do not remove authorization, data integrity or mandatory tests.

```mermaid
flowchart LR
    P1[1. Foundation] --> P2[2. Accounts]
    P2 --> P3[3. Journal]
    P3 --> P4[4. Garden and Community]
    P4 --> P5[5. QA and Release]
```

### Team responsibilities

These are responsibility areas rather than assumptions about headcount. One person may own several; assign named owners and reviewers during Phase 1.

| Responsibility | Main ownership |
|---|---|
| Technical lead / integrator | Architecture, design decisions, integration, phase gates |
| Backend / data | Models, migrations, business logic, authorization |
| Frontend / UX | Layout, responsive UI, forms, garden and accessibility |
| QA / security | Test cases, privacy regressions, verification, defects |
| Release / documentation | Environment setup, CI, deployment, demo and handover |

### Common definition of done (applies to every phase)

- [ ] Required acceptance criteria are met and recorded against requirement IDs.
- [ ] Implementation is reviewed; no unresolved blocking reviewer comments.
- [ ] Migrations and pinned dependencies are committed where applicable.
- [ ] Automated tests cover changed behavior, including negative cases.
- [ ] CI passes on the integration branch and changes do not break earlier phases.
- [ ] No credentials, real personal data, or unlicensed assets are committed.
- [ ] Relevant UI is usable on mobile and desktop with keyboard access.
- [ ] README, decision log, and known limitations reflect changes.
- [ ] Phase gate evidence includes commit SHA, reviewer, date, test result, and remaining issues.

A task remains unchecked until verified. Use issue tracking (GitHub Issues or the team's equivalent) and assign a single accountable owner for each issue.

---

## Phase 1 — Planning & Engineering Foundation

**Goal:** establish an agreed product contract and a reproducible engineering environment before feature coding begins.

**Entry criteria:** project idea and draft specification available.

**Requirements:** FR-11 and foundational NFR-06, NFR-08.

### 1.1 Product and architecture decisions

- [ ] P1-01 Review the specification with the team; confirm assignment rubric, deadline, instructor-required technologies, roles and submission format.
- [ ] P1-02 Freeze mandatory MVP: accounts, journal CRUD, fixed categories, visibility, garden, feed and member profiles. Move follows, ratings, uploads and other optional features to backlog.
- [ ] P1-03 Confirm public means visible to authenticated members, private means owner-only, and plants are derived from entries. Approve category-to-plant mapping and publication rules.
- [x] P1-04 Confirm Blazor requirement, exact .NET SDK, EF Core/Npgsql compatibility, render-mode contract, PostgreSQL and demo environment. Record decisions and pin SDK, NuGet packages and dotnet-ef tool; do not select a different UI framework.
- [ ] P1-05 Draw system architecture, data model and key user flows; identify trust boundaries (browser, app, database, staff). Review authorization matrix before writing routes.
- [ ] P1-06 Draft low-fidelity layouts for landing, accounts, dashboard, journal, entry form/detail, garden, community and profile. Agree navigation, empty states, privacy labels and asset licenses.
- [ ] P1-07 Define test environments and release scope: local demo versus hosted access. Choose supervised accounts or plan shared-host controls where applicable.

### 1.2 Repository and development environment

- [x] P1-08 Initialize Git and solution; scaffold `dotnet new blazor --auth Individual --interactivity Server` with per-component interactivity. Create `Components/Pages`, `Components/Shared`, `Domain`, `Data`, `Services`, test projects, README, docs, `wwwroot` and `.gitignore`. Follow specification §11.1; check template help and provider defaults.
- [x] P1-09 Configure PostgreSQL for development and tests; document local setup and a separate test database. Use .NET User Secrets for local connection string and host environment secrets for deployment; document required configuration with dummy examples only.
- [x] P1-10 Replace stock DB provider with Npgsql before first applied migration; configure `ApplicationUser : IdentityUser` and `ApplicationDbContext : IdentityDbContext<ApplicationUser>`. Regenerate only unapplied template migrations for PostgreSQL. Commit migrations; verify Identity schema and test DB separately.
- [x] P1-11 Implement landing Razor component, `MainLayout`, health endpoint, controlled 404/error pages and environment-specific configuration. Configure static SSR routes and opt-in Interactive Server services/endpoints; keep Identity components static and verify no global render mode. No fake feature pages presented as completed functionality.
- [ ] P1-12 Configure `.editorconfig`, `dotnet format`, analyzers, xUnit, `WebApplicationFactory` and Playwright project. Set up `global.json`, package locks and local tool manifest. CI restores locked dependencies, builds, verifies formatting, starts PostgreSQL, checks pending model changes, applies migrations and runs tests; document Playwright browser install.
- [ ] P1-13 Create issue board, branch/review rules, and synthetic demo-data strategy. Define how to keep test accounts and production data separate.

### 1.3 Verification and deliverables

| Test / evidence | Expected result |
|---|---|
| Clean-clone setup by another teammate | App starts using only documented setup instructions |
| Empty database migration | Migration succeeds without manual schema edits |
| Smoke test | Landing and health endpoints respond; protected skeleton routes are not accidentally exposed |
| CI baseline | Locked restore, build, format, EF migration checks and initial tests pass |
| Secret review | No credential, user-secrets content, real `.env`, database dump or personal dataset in Git |
| Architecture review | Scope, roles, visibility, data schema and deployment target recorded |

**Deliverables:** approved project spec, decision log, wireframes, repository, environment template, initial migrations, CI configuration and baseline test evidence.

**Exit gate G1:** at least one fresh setup succeeds independently; the team agrees on scope, Blazor render-mode/data architecture and privacy contract; CI is green. Do not proceed with competing frameworks or unresolved public/private semantics.

---

## Phase 2 — Authentication & Application Shell

**Goal:** establish identity and secure session-based access before creating user-owned journal data.

**Entry criteria:** G1 passed; custom user model and database configuration ready.

**Requirements:** FR-01, FR-02, profile settings portion of FR-08, baseline FR-10; NFR-01, NFR-02.

### 2.1 Identity and session functionality

- [ ] P2-01 Adapt static SSR `Components/Account/Register.razor` and Identity `UserManager`: normalized lowercase username, 3–30 character allowed format, password confirmation and Identity password validation. Remove email-based registration/confirmation dependency only for the supervised demo; no unusable recovery links.
- [ ] P2-02 Handle duplicate registration races safely using database uniqueness; do not expose tracebacks or raw DB errors to users.
- [ ] P2-03 Adapt static SSR Identity login with `SignInManager`, generic invalid-credential errors, active-account check and normalized username. Enable failed-attempt lockout; reject unsafe external return URLs. Keep cookie issuance in HTTP response, not an interactive circuit.
- [ ] P2-04 Retain/verify template antiforgery-protected POST `/Account/Logout`, cookie clearing and full-page redirect. Add `[Authorize]` to protected routable components, plus service-level access checks; `AuthorizeView` is UI-only. Verify browser refresh, back/forward and separate tabs.
- [ ] P2-05 Implement optional display name editing for the current user, with server-side length/blank handling; username remains immutable after registration in MVP.
- [ ] P2-06 Configure Identity password options, lockout, `UseAntiforgery`, secure production cookies, allowed hosts and required secret configuration. Preserve authentication/authorization middleware and template endpoint order. Configure persistent Data Protection keys and explicit login/register rate limits for hosted access.
- [ ] P2-07 Document account recovery and removal limitations for the supervised finals demo. Avoid exposing staff-only functions through ordinary app navigation.

### 2.2 UI foundation

- [ ] P2-08 Create responsive Blazor `MainLayout.razor` and `NavMenu.razor`, consistent header/navigation and footer where useful; show register/login for guests and navigation/logout for members.
- [ ] P2-09 Implement login, register, settings and authenticated dashboard shell with accessible labels, field errors, success messages, visible focus and mobile layout.
- [ ] P2-10 Design common component styles for buttons, forms, cards, badges and empty states. Use original/licensed assets. Hide or clearly disable unfinished navigation without fake data.

### 2.3 Required tests

- [ ] Registration success; invalid format, case-normalized duplicates, password mismatch, weak passwords and duplicate username rejection.
- [ ] Password is stored as a Identity hash and not logged or returned in Razor components.
- [ ] Correct login, incorrect login, cookie persistence, logout and protected route access after logout. Verify authentication changes on full HTTP requests, no cookie changes attempted inside interactive components, and inactive account rejection.
- [ ] GET logout cannot mutate session; missing CSRF on POST rejected in tests with CSRF enforcement enabled.
- [ ] Unsafe return URL rejected; profile settings update only current user; invalid display name leaves database unchanged.
- [ ] Keyboard navigation, form labels, errors, 360 px layout and desktop layout verified.

**Deliverables:** account module, secure session workflow, profile settings, shared UI shell, auth tests and two fictional test members (Alice and Bob, or equivalent).

**Exit gate G2:** both test members can independently register/sign in/sign out; protected routes are inaccessible to guests; identity tests pass; no known account or session blocker. Journal creation cannot begin on an unverified identity layer.

---

## Phase 3 — Journal & Data Integrity

**Goal:** deliver a complete and secure personal journal with one authoritative entry model. This is the main product foundation and highest-risk data layer.

**Entry criteria:** G2 passed; user identity and session rules working.

**Requirements:** FR-03, FR-04, FR-05, journal-related FR-09; NFR-01 through NFR-04.

### 3.1 Database and domain logic

- [x] P3-01 Implement `JournalEntry`: Guid ID, Identity string author FK, title, body, enums, UTC created/updated/published timestamps and Guid concurrency token; private default. Map with EF Core Fluent API.
- [x] P3-02 Define six controlled C# category values and visibility values; explicit string conversion, PostgreSQL CHECK constraints, publication invariant, FK and relevant indexes. Reject undefined numeric enum values.
- [x] P3-03 Commit migrations; verify both fresh migration and upgrade from Phase 2 database.
- [x] P3-04 Build shared EF Core LINQ owner/public scoped query services with projections and `AsNoTracking` for reads. Enforce authorization in `JournalService` using server-derived current user; public queries exclude hidden entries if enabled. Never rely on Razor button visibility.
- [x] P3-05 Centralize validation and publication transitions. Assign author from session; validate server-side fields; maintain timezone-aware timestamps; preserve publication date on public text edits and reset it on republishing.
- [ ] P3-06 Implement atomic create/edit/delete with EF Core; use application-managed Guid concurrency token, compare submitted edit/delete token, regenerate on updates and catch `DbUpdateConcurrencyException`. Return reload/retry message for stale forms. Document duplicate-submit limitations; do not write during component initialization/prerendering.

### 3.2 Journal features and UI

- [x] P3-07 Implement static SSR create `EditForm` with unique `FormName`, `[SupplyParameterFromForm]` input DTO, `DataAnnotationsValidator`, domain validation and safe POST/Redirect/GET. Private is default both in UI and server model. Use request-scoped DbContext; no direct EF queries in interactive components.
- [ ] P3-08 Implement My Journal list (20 entries/page), category and visibility filters, deterministic ordering and helpful empty states. Apply user scope before filtering and pagination.
- [ ] P3-09 Implement entry detail with owner actions and owner/public read rules. Plain-text rendering safely preserves line breaks without executable HTML.
- [x] P3-10 Implement edit: owner only, update permitted fields only, no forged author/creation-date/hidden changes. Explain sharing effect clearly.
- [x] P3-11 Implement deletion confirmation and antiforgery-protected POST; use `EditForm` or raw form with `AntiforgeryToken`; no destructive GET. Check owner and concurrency token before deleting.
- [x] P3-12 Connect dashboard to real owner counts and recent entries; include create shortcut. Garden preview will be added in Phase 4.
- [ ] P3-13 Use `@page` Guid constraints, `[SupplyParameterFromQuery]`, controlled invalid filter/page handling and `NavigationManager.NotFound()` for inaccessible entries in static SSR before headers commit. Verify real 404 and 400 antiforgery status. Preserve safe DTO fields on validation failure.

### 3.3 Required tests

| Case | Expected result |
|---|---|
| Valid private/public creates | Correct author, visibility, dates and DB constraints |
| Empty/whitespace fields, excessive length, invalid enum | Error and no unintended DB writes |
| Public → private / private → public / public → public | Clear / set / preserve publication timestamp as specified |
| Alice requests Bob's private UUID | 404; no entry title/body or sensitive metadata |
| Alice reads Bob's public UUID | Successful read only; no owner mutation controls |
| Alice posts edit/delete of Bob's public or private entry | 404; unchanged database |
| Alice supplies Bob's author ID on create | Entry owned by Alice, not Bob (or request safely rejected) |
| Missing CSRF, destructive GET, XSS text payload | Mutation blocked; unsafe text displayed as text |
| List filters, pagination, timestamp ties | Stable results containing only the owner's entries |
| Concurrent edit/delete with stale version | Conflict message; no silent overwrite or deletion |
| Model constraint and migration tests | Invalid DB states rejected; fresh and upgrade migrations succeed |

**Deliverables:** complete journal module, migration files, owner dashboard data, category/visibility rules, tests and demonstrated CRUD with two separate users.

**Exit gate G3:** full CRUD works and survives refresh/restart; no ownership or privacy bypass; publication invariants tested; all earlier gates still green. No garden or community feature may compensate for incomplete journal integrity.

---

## Phase 4 — Virtual Garden & Community Integration

**Goal:** implement BloomLog's differentiating garden experience and safe public sharing using the journal as the single source of truth.

**Entry criteria:** G3 passed; shared access selectors and publication logic stable.

**Requirements:** FR-06, FR-07, remaining FR-08 and FR-09, FR-10; FR-12 if applicable; NFR-01, NFR-04, NFR-05.

### 4.1 Virtual garden

- [x] P4-01 Implement a C# category-to-plant registry with six original/licensed assets and accessible labels; reusable `PlantTile.razor`; no separate plant table or duplicated journal state.
- [ ] P4-02 Build My Garden using owner-scoped journal records. One plant per entry UUID; stable ordering, pagination (24 plants/page), optional category filter and empty garden state.
- [ ] P4-03 Link plants to authorized entry detail. Ensure an inaccessible or deleted entry never remains visible as a plant on subsequent requests.
- [ ] P4-04 Confirm category edits change visual plant type; text edits do not create duplicates; deletion removes plant; visibility changes affect community garden only. Add real garden preview to dashboard.
- [ ] P4-05 Build responsive Razor grid and static labels; add per-component `InteractiveServer` legend/help toggle, presentation-only with no DB access or private DTOs. Verify static fallback, disconnect/reconnect handling and no duplicate event effects. Avoid complex animations and game mechanics.

### 4.2 Community feed and profiles

- [ ] P4-06 Implement member-only Community feed with public-scoped entries, excerpts, authors, categories, pagination and optional category filter. Sort newest publication first; use stable tie-breaking.
- [x] P4-07 Implement `/members/{username}` public projection: handle, display name, public entries, public-only plant list/count. Use the public projection even when owner opens their community profile.
- [ ] P4-08 Ensure public-to-private transition immediately removes the entry, plant, excerpt and associated counts from future community responses. Disable shared caching of personalized/protected pages; use fresh requests for protected navigation and test back/forward behavior. Already viewed/copied content cannot be retracted.
- [x] P4-09 If shared online access outside the supervised demo is planned, implement FR-12 staff-only hide/restore actions and audit metadata; hide content across feed/profile/garden/detail, preserve owner access, provide a manual reporting channel and enforce login/register throttling. Otherwise document the supervised demo restriction.
- [ ] P4-10 Integrate all navigation, link states, validation, mobile layouts, landing explanation, privacy copy and consistent empty/error states.

### 4.3 Integration verification

- [ ] Create two public and one private entry as Alice; Bob sees exactly two eligible entries/plants on Alice's community profile and no private content or private counts.
- [ ] Alice sees all three plants in My Garden and three owner entries in My Journal.
- [ ] Change one public entry to private: Bob's next feed/profile request reflects the change; direct URL returns 404; Alice retains the plant and entry.
- [ ] Change category without duplicating plants; edit body without changing plant type; delete entry and confirm plant/count removal.
- [ ] Empty and multi-page gardens/feed, ties in timestamps, invalid filters and category legend work.
- [ ] Inactive/missing users, unauthorized direct URLs, XSS in public excerpts and logged-out access handled safely.
- [ ] If moderation enabled, hidden public entry is removed from every community surface; owner access still works; restoring private entries does not publish them.
- [ ] Check EF Core projected queries and bounded page sizes; no N+1 query growth for feed cards. Verify interactive legend never holds a DbContext or private journal data.
- [ ] Verify responsive layouts and keyboard-only access to all core flows.

**Deliverables:** functioning garden, community feed, member profiles, complete dashboard, integrated navigation, two-user privacy tests and working MVP.

**Exit gate G4:** all core functional requirements FR-01–FR-10 implemented and verified, plus FR-12 if relevant. No private entry, private plant or private count leakage. The MVP can already be demonstrated end to end. Optional features remain frozen until release-critical testing is complete.

---

## Phase 5 — Quality Assurance, Deployment & Final Presentation

**Goal:** stabilize, verify, package and demonstrate the completed MVP. This phase is primarily release hardening, not an opportunity to add new core features.

**Entry criteria:** G4 passed; integrated MVP available on the agreed test environment.

**Requirements:** FR-11, full FR/NFR regression, applicable FR-12 and release acceptance criteria.

### 5.1 QA and hardening

- [ ] P5-01 Run locked restore, Release build, formatting check, `dotnet ef migrations has-pending-model-changes`, migration update and `dotnet test` against a clean PostgreSQL test database. Test clean and upgrade migrations; run Playwright with two isolated contexts and capture evidence. Use actual middleware, not a mock-only security suite.
- [ ] P5-02 Execute complete two-user end-to-end scenario (see §3), including authorization tampering and direct URL access. Test antiforgery enforcement (400), true HTTP 404, Razor encoding, safe return URLs, no private caching, stale concurrency tokens and logout/back/forward. Verify Interactive Server legend fallback after connection loss.
- [ ] P5-03 Check core layouts at 360 px, tablet and desktop widths; keyboard/focus order, field errors, labels, color contrast and accessible plant links. Verify supported browsers available to the team.
- [ ] P5-04 Generate synthetic dataset (~1,000 entries across fictional accounts) using a repeatable command. Measure agreed read workload (10 concurrent sessions, p95 target <2 seconds) in the test environment, record hardware/setup and actual results. Investigate slow queries and fix relevant indexes. Do not invent benchmark results.
- [ ] P5-05 Review NuGet dependencies and secrets (`dotnet list package --vulnerable --include-transitive` or SDK equivalent); apply compatible supported patches, retest and keep pinned versions. Confirm no journal content or credentials in logs. Review all access control paths and backups.
- [ ] P5-06 Triage defects by severity. Fix all critical/high security, privacy, integrity and required-flow issues; document and accept only non-blocking limitations. Re-run regressions after fixes.

### 5.2 Deployment and recovery

- [ ] P5-07 Set up chosen environment (local demo or one ASP.NET Core/Kestrel host + persistent PostgreSQL). Run `dotnet publish -c Release`; verify published output, startup, explicit reviewed EF migration job, static assets, health endpoint and SignalR/WebSocket support for the interactive component.
- [ ] P5-08 For hosted release, configure `ASPNETCORE_ENVIRONMENT=Production`, HTTPS, allowed hosts, trusted proxy/forwarded headers, secure Identity cookies, antiforgery, persistent protected Data Protection keys, disabled detailed errors and EF sensitive-data logging, restricted DB access and host secrets. Verify restart persistence, HTTP security and real host smoke tests; resolve warnings before release.
- [ ] P5-09 For hosted release, back up database before migrations; test restore on separate DB. Restrict backup access, choose retention and document deletion after the assessment. Never commit database dumps. If a migration is destructive/irreversible, write recovery instructions.
- [ ] P5-10 Run deployment smoke tests from browser: login, create private entry, public publish, community access, unpublish, garden update and logout. For external posting, verify required moderation and throttling; otherwise restrict access to the supervised class demo.
- [ ] P5-11 Document rollback: redeploy last verified compatible revision, check migration compatibility, restore a verified backup if necessary; acknowledge data written after backup could be lost. Rehearse the local fallback demo without relying on internet-only assets.

### 5.3 Documentation and finals deliverables

- [x] P5-12 Finalize README with purpose, architecture, prerequisites, environment variables, installation, migration, test and run commands, demo seed procedure and known limitations.
- [x] P5-13 Update spec, diagrams and decision log to match actual implementation; identify deferred features honestly.
- [x] P5-14 Prepare test report showing cases, expected/actual results, environment, commit, evidence and unresolved defects. Include privacy and garden consistency tests.
- [ ] P5-15 Prepare finals slides or presentation outline, screenshots, demo script, contribution summary and short architecture explanation. Only include features actually implemented.
- [ ] P5-16 Rehearse demo with fictional entries, two separate browser sessions, and a backup local scenario. Verify presentation accounts before demo; never include real private journal content.
- [ ] P5-17 Tag the verified release (e.g., `v1.0.0-mvp`) and provide repository, setup guide, deployed URL if applicable, test report and final documentation. Record sign-off and handover.

**Deliverables:** stable MVP, complete test report, reproducible environment, hosted or local demo, release tag, README, known limitations, presentation materials and recovery instructions.

**Exit gate G5 / release approval:** all mandatory requirements accepted, tests and CI pass, no critical/high unresolved security or data-loss defect, mandatory flows work, installation is reproducible, hosted controls are verified if relevant, and final demo rehearsed. Do not represent this student MVP as production-ready for unrestricted public use.

---

## 2. Requirement traceability

| Requirement | Implemented in phase | Release evidence |
|---|---|---|
| FR-01 Registration | 2 | Registration and validation tests |
| FR-02 Login/logout | 2 | Session and protected-route tests |
| FR-03 Journal CRUD | 3 | Owner CRUD and negative authorization tests |
| FR-04 Categories/filters | 3 | Enum, filter and pagination tests |
| FR-05 Visibility | 3–4 | Two-user direct URL and visibility-transition tests |
| FR-06 Virtual garden | 4 | One-to-one derived plant consistency tests |
| FR-07 Community feed | 4 | Public projection and publication-order tests |
| FR-08 Profile | 2, 4 | Settings and public-only profile tests |
| FR-09 Dashboard | 3–4 | Owner counts, recent entries and garden preview |
| FR-10 UX/accessibility | 2–5 | Responsive and keyboard checklist |
| FR-11 Release readiness | 1, 5 | CI, setup reproduction and deployment smoke test |
| FR-12 Conditional moderation | 4–5 | Hide/restore audit tests and shared-host verification, or documented not applicable |
| NFR-01–NFR-08 | 1–5 | Security, integrity, performance, accessibility and operations report |

## 3. Required end-to-end demonstration

Use two fictional members, Alice and Bob, in separate browser sessions. Start with empty accounts.

1. Alice registers and logs in; Bob independently signs in.
2. Alice creates a private book entry titled `My Reading Notes` and a public movie entry titled `Weekend Movie`.
3. Alice opens My Journal: two entries. My Garden: one fern and one sunflower. Bob sees only the public movie entry and sunflower on Alice's community profile.
4. Bob opens the private entry URL directly: 404. Bob attempts to edit the public entry: 404. Alice's entries remain unchanged.
5. Alice publishes the book entry. Bob refreshes the feed/profile: both eligible entries/plants appear.
6. Alice changes the movie category to GAME. The sunflower changes to a cactus; the total remains two. Edit body text and confirm no extra plant appears.
7. Alice makes the book entry private. Bob refreshes and sees only the game entry/cactus; private URL again returns 404. Alice still sees both plants.
8. Alice deletes the game entry through confirmation. It disappears from her journal/garden and Bob's feed/profile. Alice retains one private fern; Bob sees zero public plants for Alice.
9. Alice logs out using the template POST endpoint. Protected pages redirect to login on fresh requests; test back/forward and a second tab. Demonstrate that entries persist after logging in again.
10. Toggle the interactive garden legend and test a lost connection; static category labels remain usable. Verify a stale edit token cannot overwrite a newer edit.

Success means correct data and access behavior, not just attractive screenshots. Record the run in the test report. This scripted demo is planned, not a test result.

## 4. Risk register

| Risk | Impact | Mitigation / response | Owner role |
|---|---|---|---|
| Scope creep / too many social features | High | Freeze MVP; defer extras until G4 and release-critical testing pass | Technical lead |
| Private content exposed through feed/profile/plant | Critical | Shared EF Core scoped projections; two-user negative tests; block release | Backend + QA |
| Plant count drifts from journal | High | Derive plants from entries; never store duplicates | Backend |
| Incompatible tools or environment | High | Confirm .NET/EF/Npgsql compatibility and clean-clone setup in G1; pin versions | Release |
| Migration or data loss | High | Versioned migrations, separate test DB, backup/restore | Backend + release |
| Incorrect Blazor render mode / stale authentication | High | Keep Identity and private data routes static SSR; test cookie/logout and 404 behavior; avoid global interactivity | Technical lead + QA |
| Long-lived EF context or duplicate component initialization | High | Request-scoped context for SSR, presentation-only interactive component, writes only on validated submit | Backend |
| Late merge conflicts | Medium | Small PRs, shared interface contracts, frequent integration | Technical lead |
| Asset licensing or inaccessible visuals | Medium | Use original/licensed plants; label every category; test focus/contrast | Frontend |
| Host outage or budget limits | Medium | Local fallback, deterministic seed data, verify demo in advance | Release |
| Password abuse or harmful public content | High if online | Restrict demo audience, apply throttling and moderation when required | QA + release |
| Deadline compression | High | Keep core vertical slices; drop optional features, unnecessary animations, external APIs | Whole team |

Severity: critical = private data exposure, security compromise or major data loss; high = required workflow unusable or substantial integrity defect; medium/low = non-blocking usability/polish defect. Every issue needs reproduction steps, expected/actual behavior, owner, severity and status.

## 5. Optional feature backlog (not an additional phase)

Only select optional features after G4 and when mandatory QA/release capacity is protected. Each accepted change must have its own specification, tests and privacy review. These are not required for finals MVP.

| Feature | Complexity / added concerns | Recommendation |
|---|---|---|
| Search users | Low–medium; username visibility and pagination | First optional choice |
| Follow/unfollow | Medium; unique follower/followee pair, no self-follow, feed semantics | Defer if time limited |
| Ratings for media | Medium; category-specific validation and nullable ratings | Optional |
| Likes/comments | Medium–high; ownership, abuse, moderation, deletion | Defer |
| Media uploads | High; file validation, storage, privacy, quotas | Defer |
| Garden customization/streaks | Medium–high; layout persistence, time zones, game rules | Defer |

No requirement for a separate API, external media catalog, AI, paid services or real-time infrastructure unless the instructor explicitly requires them.

## 6. Gate tracking and release record

Update this table only when evidence exists. Store evidence in `docs/test-report.md` and link the actual commit/PR in the team's tracker.

| Gate | Status | Owner / reviewer | Commit / evidence | Date |
|---|---|---|---|---|
| G1 — Foundation | PARTIALLY IMPLEMENTED; NOT PASSED | TBD | Locked restore, Release build, PostgreSQL fresh/upgrade migrations and model diff passed; CI and independent clean-clone setup remain | 2026-12-07 |
| G2 — Authentication | PARTIALLY IMPLEMENTED; NOT PASSED | TBD | Two-user registration/login/logout and protected-route browser flow passed; CSRF negative, return-URL, lockout and settings cases remain | 2026-12-07 |
| G3 — Journal | PARTIALLY IMPLEMENTED; NOT PASSED | TBD | PostgreSQL constraints, owner checks, CRUD and visibility transitions passed; filter/pagination and security edge cases remain | 2026-12-07 |
| G4 — Garden + Community | PARTIALLY IMPLEMENTED; NOT PASSED | TBD | Two-user feed/profile privacy, plant changes, deletion and 360 px layout passed; full edge-case/accessibility matrix remains | 2026-12-07 |
| G5 — Release | PARTIALLY IMPLEMENTED; NOT PASSED | TBD | 19 tests, Release build/publish, migration checks and screenshot review passed; CI, full formatter, backup/restore, production and live rehearsal remain | 2026-12-07 |

### Release checklist

- [ ] Required requirements accepted against specification.
- [ ] Regression and security tests executed; CI green.
- [ ] No critical/high release-blocking defects.
- [x] Database migrations and data integrity verified on disposable PostgreSQL test databases.
- [ ] Deployment scope and relevant security controls verified.
- [ ] Fresh setup and demo rehearsal completed.
- [ ] Project documentation, screenshots, citations/asset licenses and contribution summary complete.
- [ ] Final release tag, known limitations and team sign-off recorded.

### Remaining work before an unrestricted release

Run the GitHub Actions workflow and complete full formatter verification; add and execute CSRF-negative, unsafe-return-URL, inactive-account, tampered-ownership, XSS and browser-level stale-write tests; finish keyboard/contrast/tablet review and load testing; configure and rehearse backup/restore and production hosting; implement moderation/account-recovery controls before enabling unrestricted registration; then rehearse the finals presentation and record handoff evidence. The verified local browser flow is documented in `docs/test-report.md` and is suitable for a supervised demo with PostgreSQL and fictional accounts.
