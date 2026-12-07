# BloomLog deployment and submission report

**Updated:** December 7, 2026 (Asia/Manila)

**Project:** University finals demonstration

## Result

The complete Blazor source is in the private GitHub repository, and the existing BloomLog Supabase PostgreSQL project has both EF Core migrations applied. A Render Docker service is prepared in the dashboard, but it has **not** been created or deployed because its PostgreSQL runtime secret is not available. There is no live HTTPS URL. The attached PDF therefore documents real browser captures from the working local application and labels them as local evidence.

## Repository

- Private repository: <https://github.com/JIDIIII/BloomLog>
- Branch: `main`; latest pushed source commit: `e2a0118` (`demo: expand fictional journal sample data`).
- `Dockerfile`, `.dockerignore`, and `render.yaml` configure a .NET 10 Docker deployment on Render's Free plan in Singapore.
- The source was scanned before push for private-key blocks, common token patterns, and credentialed PostgreSQL URIs; none were found.

## Supabase PostgreSQL

- Existing project: BloomLog, organization IM 2, Seoul; dashboard status was Healthy.
- Pre-migration inspection found no BloomLog application tables.
- Applied migrations: `20261207104915_InitialPostgreSql` and `20261207112444_IdentitySchemaV2`.
- Verified migration history, nine tables, indexes, primary-key constraints, and the expected Identity and journal schema.
- Revoked table and sequence grants for Supabase `anon` and `authenticated`, set matching default privileges, and enabled row-level security on application tables. A read-only privilege check confirmed these roles cannot SELECT from `JournalEntries` or `AspNetUsers`.
- An HTTP request to the Supabase anon-key REST API was not tested. No database password or connection string is included in this report or the repository.
- A least-privilege runtime role and Render database secret are not configured. The hosted application has not connected to PostgreSQL.

## Build and functional verification

- Release build: passed with 0 warnings and 0 errors.
- Latest Release test run after the fictional seed-data update: 17 passed, 0 failed, 2 skipped. The skipped tests need disposable PostgreSQL and a live browser-test URL.
- A separate local two-account Playwright flow passed against disposable PostgreSQL. It exercised journal create, view, edit and delete, privacy boundaries, categories, login/logout, public community content, profiles, garden behavior, and responsive layout.
- The screenshot run used the local Blazor application and a local PostgreSQL 16 database populated with fictional Alice and Bob accounts. A Bob community-feed assertion confirmed Alice's private “My Reading Notes” entry was absent.
- No live Render routes, hosted authentication, hosted persistence, or hosted cross-account privacy checks are claimed.

## Screenshot PDF

- File: `deliverables/BloomLog_Website_Screenshots.pdf`.
- 59 A4 pages: cover, contents, 56 screenshot pages, and a verification/status page.
- The PDF contains 42 desktop screenshots at a 1440 × 900 viewport and 14 mobile screenshots at 390 × 844. The `deliverables/screenshots/` folder preserves 58 original PNGs; two earlier captures are retained there but excluded from the PDF because they were superseded.
- Captured routes and states include landing, registration, login, dashboard, journal listing and filters, creation, categories and visibility, details, editing, deletion confirmation, garden, plant guide, community, a second-account privacy view, profiles, settings, access denied, not found, error page, and mobile dashboard/journal/garden/community. Long pages are split into overlapping viewport captures.
- These are genuine browser screenshots from the local application, not hosted-site screenshots. The PDF has been rendered and visually inspected across its pages; no missing or clipped pages were observed.

## Deployment status and limitations

- Render's GitHub App access is restricted to `JIDIIII/BloomLog`. The `bloomlog` Docker Web Service form is configured for the `main` branch, Singapore, Free compute, Production, port 10000, forwarded headers, host restriction, and disabled public registration.
- The service was not submitted. The Supabase runtime credential is unavailable in this workspace, and a database login password must be entered manually into the secure Render environment setting. Until that is done, the app cannot start against the hosted database and there is no working live deployment.
- The Render Free filesystem is ephemeral. Data Protection keys remain process-local, so a service restart may require users to sign in again.
- Local Docker validation was unavailable because the Docker daemon was not running; Render would perform the remote Docker build after deployment.
- The existing Supabase Data API REST denial was checked through role grants, RLS, and table privileges, but not with a direct HTTP request.
- **Demonstration readiness:** verified for the supervised local application; not ready for a live-hosted demonstration. Hosted authentication and persistence remain unverified.

## Required next action

Enter the Supabase PostgreSQL connection string as the Render service's `ConnectionStrings__DefaultConnection` secret, then create the Free web service. The service setup is paused before deployment so it will not be presented as working while the database credential is absent. After the secret is supplied, the live deployment, browser checks, and hosted screenshots still need to be completed.
