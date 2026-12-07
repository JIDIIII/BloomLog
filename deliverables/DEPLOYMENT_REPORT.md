# BloomLog deployment and submission report

**Updated:** December 7, 2026 (Asia/Manila)
**Project:** University finals demonstration

## Current result

The complete Blazor source is in the private GitHub repository. The existing BloomLog Supabase PostgreSQL project is healthy, and both EF Core migrations have been applied. Render is the selected host because this application uses ASP.NET Core server rendering, Identity cookies and Interactive Server components.

**There is not yet a live website URL.** GitHub's sudo verification completed, and Render's GitHub App is scoped to the single `JIDIIII/BloomLog` repository. The Render Web Service form is configured for Docker, `main`, Singapore, and free compute, with production mode, port, forwarded-header, allowed-host, and closed-registration settings. The service has not been created or deployed because its Supabase runtime credential is not configured; the limited database-role choice is awaiting the user's action-time confirmation.

## Repository

- Private repository: <https://github.com/JIDIIII/BloomLog>
- Branch: `main`
- Deployment preparation commit: `12e2fd804b34e1b67bb3e197d2f886d4ee7e6a23`
- The source was scanned before push for private-key blocks, common token patterns and credentialed PostgreSQL URIs; none were found.
- `Dockerfile`, `.dockerignore` and `render.yaml` define the .NET 10 Docker deployment. The configuration specifies Singapore, free plan, Production, a health endpoint, HTTPS proxy headers and disabled public registration.

## Supabase PostgreSQL

- Existing project: BloomLog in organization IM 2, Seoul (`ap-northeast-2`); dashboard reported Healthy.
- The database was inspected before migration and contained no BloomLog application tables.
- Applied migrations: `20261207104915_InitialPostgreSql` and `20261207112444_IdentitySchemaV2`.
- SQL verification showed both migration records, the ASP.NET Core Identity tables, `JournalEntries`, `__EFMigrationsHistory`, and the expected indexes and primary-key constraints.
- Access-control statements completed successfully: table/sequence grants to Supabase `anon` and `authenticated` were revoked, future defaults were revoked, and row-level security was enabled on the application tables. A read-only privilege check confirmed that neither role can SELECT from `JournalEntries` or `AspNetUsers`; the application uses its server-side PostgreSQL connection. An HTTP request through the anon-key REST API has not been run.
- No database password is included in the repository or this report. A least-privilege application role and Render secret are not configured yet; the deployment is therefore not connected to the database at runtime.

## Build and application verification

- Release web project build: passed with 0 warnings and 0 errors.
- Latest Release automated run after expanding the Development-only fictional seed data: 17 passed, 0 failed, 2 skipped. The skipped PostgreSQL migration and browser tests require explicit disposable-test-database and live-test-URL environment variables.
- Earlier local verification recorded in `docs/test-report.md`: 19/19 tests passed, including a two-account Playwright flow against disposable local PostgreSQL. That run verified journal create/read/edit/delete, privacy boundaries, categories, community/profile behavior, the garden, login/logout and responsive layout.
- Cloud database migrations were verified in the Supabase SQL Editor; the deployed app has not yet connected to that database.
- No live HTTPS route, live login, live persistence, live privacy check or Render log inspection is claimed.

## Screenshot evidence

Two original PNGs from the earlier local Playwright verification are preserved under `deliverables/screenshots/`:

1. Desktop dashboard at 1440 px.
2. Mobile garden at 360 px.

These are explicitly labeled **local evidence**. They are not screenshots of a hosted site. The screenshot PDF includes these two images and a route coverage inventory. Landing, account, journal CRUD, community and profile pages still need actual browser captures after deployment.

## Security and demonstration scope

- Production registration is disabled by default in the Render configuration. There is no public demo-account bypass or production seeding endpoint.
- The repository includes a Development-only fictional data seeder. It has not been run against the hosted database.
- The seed data now spans all six supported categories across two fictional accounts, with both public and private entries. These source changes have been built and tested locally; they still need to be pushed before Render can build the updated commit.
- A local Docker image could not be built because the Docker daemon is not running in this environment. Render will perform the Docker build from GitHub.
- The free Render filesystem is ephemeral. Data Protection keys remain process-local unless a persistent protected key store is added, so a service restart may require users to sign in again.
- The app is suitable for a supervised local demonstration of its previously verified flows. It is not yet ready for a supervised **live-hosted** demonstration because deployment, hosted authentication and the hosted database connection are incomplete.
- Moderation/reporting, account recovery, backup/restore rehearsal and broader production security review remain outside this supervised finals deployment.

## Remaining work

1. Resolve the pending action-time choice for the limited runtime database role, then configure the Supabase session-pooler connection and TLS verification as a Render secret.
2. Push the latest verified source and create the Render service using `JIDIIII/BloomLog` and the free plan.
3. Verify the health endpoint, registration gate, login/logout, journal persistence, cross-user privacy, garden and community on the HTTPS deployment.
4. Capture the remaining routes and regenerate the screenshot PDF from the hosted application.
