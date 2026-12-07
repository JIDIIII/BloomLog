# BloomLog decisions log

Updated 2026-12-07. The project specification and development roadmap remain the requirements baseline.

| Decision | Choice | Reason / consequence |
|---|---|---|
| Application stack | .NET 10 Blazor Web App, C#, Identity, EF Core 10, Npgsql and PostgreSQL 16 | Required by the project baseline. SDK 10.0.402 is installed. |
| Public visibility | Visible to authenticated BloomLog members | Matches the documented supervised demo privacy contract; public does not mean open internet. |
| Render modes | Static SSR for accounts and data routes; Interactive Server only for the garden guide | Cookie writes and sensitive data stay in normal HTTP requests. The guide contains static category information only. |
| Journal visibility default | Private in the form model and domain creation rules | Sharing requires an explicit member choice. |
| Plant storage | Derived from journal category and entry ID | One authoritative record avoids duplicate, orphaned or stale plants. |
| Account identifier | Lowercase ASCII handle, 3–30 letters/digits/underscore | The handle is stable for member links; display name can be changed. |
| Password policy | At least 10 characters with upper/lowercase, digit and symbol; Identity lockout after five failed attempts | Uses Identity's password hashing and lockout behavior without a custom password scheme. |
| Request throttling | ASP.NET Core per-IP global fixed-window limit of 300 requests/minute, plus Identity failed-login lockout | The original 120/minute cap rejected a normal full browser flow because SSR pages and their assets share the address. The tested demo flow passed at 300/minute. Reassess edge-specific throttling before external hosting. |
| Identity schema | `IdentitySchemaVersions.Version2` with the `20261207112444_IdentitySchemaV2` upgrade migration | Keeps the required Identity schema aligned between runtime and EF design-time models; passkey/Identity v3 tables are outside the password-only MVP. |
| Demo seed | Explicit Development-only `--seed-demo`, fictional Alice and Bob, password supplied through User Secrets | Prevents synthetic records from silently appearing in production. |
| Hosting scope | Local or supervised class demonstration | FR-12 moderation, account recovery, operational controls and backup/restore need review before unrestricted shared hosting. |
| Plant artwork | Original CSS shapes and symbols, system fonts, no remote image/font dependency | Keeps the demo usable offline and avoids unlicensed assets. |
| PostgreSQL test isolation | `BLOOMLOG_TEST_POSTGRES` must point to a database ending in `_test` before test migrations run | Reduces the chance of a test altering a non-test database. |

## Environment notes

- The initial repository had only `docs/PROJECT_SPECIFICATION.md` and `docs/DEVELOPMENT_PHASES.md`; there was no application or Git metadata.
- .NET SDK 10.0.402 and runtime 10.0.13 are installed on macOS arm64.
- Npgsql EF Core provider is pinned to 10.0.4; Microsoft Identity/EF packages and the `dotnet-ef` tool are pinned to 10.0.15. Locked restore and Release compilation succeeded with this combination.
- Migrations `20261207104915_InitialPostgreSql` and `20261207112444_IdentitySchemaV2` were applied and inspected on temporary PostgreSQL 16.16 test databases. Fresh and upgrade paths passed; the EF model has no pending changes. No pre-existing or production database was changed.
- The local browser app used a temporary cluster at port 55432 and disposable databases named `bloomlog_test` and `bloomlog_clean_test`; the cluster was stopped after verification. The app and cluster are not deployment infrastructure. Docker's daemon remained unavailable.
- Locked restore, Release solution build, folder-based whitespace verification, 19 automated tests, migration checks, dependency advisory scan and Release publish succeeded. Full solution `dotnet format` stalled and was interrupted; GitHub Actions remains unrun.
- The Playwright run verified two fictional accounts, private/public access transitions and garden/community behavior. Authenticated dashboard and 360 px garden screenshots are saved in `docs/evidence/` and reviewed.
- `.github/workflows/ci.yml` provisions PostgreSQL 16 and runs the migration/browser pipeline in GitHub Actions; that workflow has not yet been executed.
