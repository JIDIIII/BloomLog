# BloomLog test report

Updated 2026-12-07. This report records observed checks; code presence is not reported as a passing test.

## Environment

- macOS 27.0, arm64.
- .NET SDK 10.0.402; ASP.NET Core and .NET runtime 10.0.13.
- PostgreSQL client tools are present, but no PostgreSQL server responds at `localhost:5432`.
- Docker is installed; the daemon is unavailable through its socket.
- Locked NuGet restore succeeded after network-enabled package access was granted.

## Results

| Check | Result | Evidence / limitation |
|---|---|---|
| Repository/document inspection | VERIFIED | Read the complete specification and five-phase roadmap. Repository contained only those documents before scaffolding. |
| SDK/runtime check | VERIFIED | `dotnet --info` reports SDK 10.0.402 and runtime 10.0.13. |
| Locked NuGet restore | VERIFIED | `dotnet restore BloomLog.slnx --locked-mode` succeeded for web and test projects. |
| Release build | VERIFIED | `dotnet build BloomLog.slnx -c Release --no-restore`; 0 warnings, 0 errors. |
| Format check | VERIFIED | `dotnet format BloomLog.slnx --verify-no-changes --no-restore` exited successfully. |
| xUnit domain/model tests | VERIFIED | Final suite: 17 passed, 0 failed. Covers validation, category-to-plant mapping, publication transitions, stale domain tokens and PostgreSQL model metadata. |
| WebApplicationFactory HTTP test | VERIFIED | Public landing/login/register/health return expected responses; guest dashboard access redirects to sign-in. |
| PostgreSQL migration/constraint test | BLOCKED | Test was skipped because `BLOOMLOG_TEST_POSTGRES` is unset. Migration `20261207104915_InitialPostgreSql` is generated. `has-pending-model-changes` reports no model changes, but no server is available to apply or inspect the migration. |
| Playwright two-member flow | BLOCKED | Test was skipped because `BLOOMLOG_BASE_URL` and `BLOOMLOG_E2E_PASSWORD` were unset and no PostgreSQL-backed app was available. The CI workflow provisions PostgreSQL and Chromium for this scenario. |
| Browser UI inspection | PARTIALLY VERIFIED | Local app rendered landing, registration and login. Community redirected a guest to login. Desktop landing and 360 px registration screenshots were visually inspected in the in-app browser, but not saved as repository evidence. Authenticated dashboard/garden were not inspected. |
| Release publish | VERIFIED | `dotnet publish src/BloomLog.Web/BloomLog.Web.csproj -c Release --no-restore` succeeded to the default Release publish directory. |
| Dependency vulnerability scan | VERIFIED | `dotnet list BloomLog.slnx package --vulnerable --include-transitive` found no vulnerable packages in the active NuGet source. |
| CI workflow | IMPLEMENTED BUT UNVERIFIED | `.github/workflows/ci.yml` provisions PostgreSQL, applies the migration, runs formatting/build/tests/browser flow, archives screenshots and publishes. GitHub Actions was not run in this environment. |
| Docker database | BLOCKED | Docker daemon is not responding through its local socket. |

Operational readiness is not verified until a disposable PostgreSQL database migration, two-user persistence/privacy checks and the Playwright flow pass. No production database was modified.
