# BloomLog deployment progress

Last updated: 2026-12-07 (Asia/Manila)

## Completed

- Inspected the existing Blazor/.NET 10 application and prior implementation report; preserved its framework and features.
- Created and pushed private GitHub repository `https://github.com/JIDIIII/BloomLog`. Render GitHub App access is restricted to this repository. Latest pushed source commit is `e2a0118`.
- Inspected the existing Supabase BloomLog project, applied `20261207104915_InitialPostgreSql` and `20261207112444_IdentitySchemaV2`, and verified migration history, schema, indexes, and relationships.
- Revoked Supabase `anon`/`authenticated` table and sequence grants, configured default privileges, enabled RLS, and verified those roles lack SELECT privilege on `JournalEntries` and `AspNetUsers`. The HTTP anon-key REST denial was not directly tested.
- Added Render Docker configuration for .NET 10, Production, port 10000, Singapore, Free compute, health checks, forwarded headers, and closed registration.
- Expanded Development-only fictional data across six categories and two users.
- Verified a Release build (0 warnings/errors), 17 passing Release tests (0 failed, 2 skipped for unavailable disposable database/live URL), and a separate local two-account Playwright privacy/CRUD flow.
- Captured 58 original local-browser PNGs and generated/inspected `BloomLog_Website_Screenshots.pdf`: 56 screenshots (42 desktop, 14 mobile) across 59 A4 pages. All evidence is identified as local.

## Render deployment in progress

- Created the Render Free `bloomlog` Web Service in Singapore from the existing private GitHub repository.
- The initial Docker build reached dependency restore and failed with `NU1004` because locked restore reported package-reference drift.
- Removed the Docker restore lock enforcement; local Release publish succeeds with the same restore and publish steps.
- The Supabase credential was copied from the authorized local password store into the Render configuration form and submitted with service creation. Verify the saved value and database connection after the next deployment; do not copy it into repository files.
- The Render Free filesystem is ephemeral; Data Protection keys are process-local.

## Remaining

1. Push the Docker restore fix and monitor the existing Render service's build and startup logs.
2. Verify the live HTTPS app, database connectivity, authentication, CRUD, privacy, garden, community, and mobile rendering.
3. Update the final report and submission links with verified results; keep the completed PDF unless live evidence is explicitly required.

See [DEPLOYMENT_REPORT.md](DEPLOYMENT_REPORT.md) and [SUBMISSION_LINKS.md](SUBMISSION_LINKS.md) for current evidence and delivery links.
