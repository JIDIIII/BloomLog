# BloomLog test report

Updated 2026-12-07. This report distinguishes executed checks from deferred release work.

## Environment

- macOS 27.0, arm64; .NET SDK 10.0.402 and ASP.NET Core/.NET runtime 10.0.13.
- PostgreSQL 16.16 ran in a temporary local cluster on port 55432. The migration test used `bloomlog_test`; the browser app used `bloomlog_clean_test`. Both are disposable databases created for this run. The cluster was stopped after verification and its temporary data was retained; no pre-existing or production database was changed.
- Chromium was installed through Playwright. The app was served at `http://127.0.0.1:5080` during the browser run.
- Docker's daemon was unavailable; the temporary PostgreSQL cluster was started directly instead.

## Results

| Check | Result | Evidence / limitation |
|---|---|---|
| Source-of-truth and repository review | VERIFIED | Read the complete `PROJECT_SPECIFICATION.md` and `DEVELOPMENT_PHASES.md` before implementation. The starting repository contained only the project documents. |
| SDK/runtime and package compatibility | VERIFIED | .NET 10.0.402/10.0.13, EF Core 10.0.15, Npgsql EF provider 10.0.4 and PostgreSQL 16.16 were used successfully. |
| Locked NuGet restore | VERIFIED | `dotnet restore BloomLog.slnx --locked-mode` succeeded for both projects. |
| Release solution build | VERIFIED | `dotnet build BloomLog.slnx -c Release --no-restore --disable-build-servers -m:1`; 0 warnings, 0 errors. |
| Whitespace formatting | VERIFIED | `dotnet format whitespace --folder . --verify-no-changes` exited successfully. Full solution style formatting was attempted but stalled without output and was interrupted; it is not reported as verified. |
| Automated xUnit/WAF suite | VERIFIED | `dotnet test tests/BloomLog.Tests/BloomLog.Tests.csproj -c Release --no-build`: 19 passed, 0 failed, 0 skipped. Covers domain validation/mapping/publication/concurrency, HTTP pipeline and PostgreSQL model/migration tests. |
| PostgreSQL migrations and constraints | VERIFIED | Fresh and upgrade paths were applied to disposable test databases. `bloomlog_test` records `20261207104915_InitialPostgreSql` and `20261207112444_IdentitySchemaV2`; the test verified both migrations, journal CHECK constraints, indexes and owner cascade FK. No pending EF model changes. |
| Two-account Playwright flow | VERIFIED | Alice and Bob registered in isolated contexts. Verified create/edit/delete, private-entry 404, non-owner edit 404, private→public→private visibility, public feed/profile updates, category-to-plant change, logout, protected-route redirect and login again. |
| Responsive/browser evidence | VERIFIED | The authenticated dashboard was captured at 1440 px and the garden at 360 px. Playwright confirmed `document.documentElement.scrollWidth <= 360`; both saved screenshots were visually reviewed. The interactive plant guide also responded. |
| Release publish | VERIFIED | `dotnet publish src/BloomLog.Web/BloomLog.Web.csproj -c Release --no-restore -o artifacts/publish` succeeded. |
| Dependency vulnerability scan | VERIFIED | `dotnet list BloomLog.slnx package --vulnerable --include-transitive` reported no vulnerable packages in the active NuGet source. |
| EF migration model diff | VERIFIED | `dotnet ef migrations has-pending-model-changes` reports no model changes since the latest migration. |
| CI workflow | IMPLEMENTED BUT UNVERIFIED | `.github/workflows/ci.yml` provisions PostgreSQL, installs Chromium and runs the build/test/browser workflow. GitHub Actions was not executed. |
| Full `dotnet format` style check | BLOCKED | The solution-level formatter stalled without output in this environment; folder-based whitespace verification passed. |

Screenshots: [desktop dashboard](evidence/bloomlog-desktop-dashboard.png) and [360 px mobile garden](evidence/bloomlog-mobile-garden.png). They contain fictional, generated test entries only.

## Coverage limits

The successful browser flow verifies the required local MVP path, but does not complete every roadmap test. CSRF rejection status, unsafe return URLs, inactive accounts, tampered ownership fields, browser-level stale-write conflicts, XSS payload rendering, pagination/filter edge cases, keyboard-only review, contrast audit, tablet layouts, load benchmarks, backup/restore, production hosting and CI execution remain unverified or out of scope. Unit tests do cover stale domain versions; this does not replace an end-to-end concurrency test.

## Readiness assessment

**Local finals demo: VERIFIED for the tested flows** when run with a configured PostgreSQL database and fictional accounts. **Unrestricted public deployment: NOT READY.** FR-12 moderation, account recovery, production host/proxy configuration and backup/restore rehearsal remain outstanding. The temporary test cluster is not a deployment target.
