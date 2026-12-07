# BloomLog deployment progress

Last updated: 2026-12-07 (Asia/Manila)

- Existing Blazor/.NET 10 source and reports inspected; Release build passed with zero warnings/errors.
- Private GitHub repository created, populated and pushed: https://github.com/JIDIIII/BloomLog (`main`, commit `12e2fd804b34e1b67bb3e197d2f886d4ee7e6a23`). A pre-push scan found no private keys, common token patterns or credentialed PostgreSQL URIs.
- Render GitHub App installed with access narrowed to exactly `JIDIIII/BloomLog`; scope was checked in GitHub settings after the user completed sudo verification.
- Existing BloomLog Supabase project in IM 2, Seoul is healthy. Pre-migration inspection found no app tables. EF migrations `20261207104915_InitialPostgreSql` and `20261207112444_IdentitySchemaV2` were applied in Supabase SQL Editor. Verification returned both migration IDs, nine tables, indexes and primary-key constraints.
- Revoked `anon`/`authenticated` table and sequence grants, set matching default privileges, enabled RLS on app tables; a read-only privilege query returned false for anon/authenticated SELECT on `JournalEntries` and `AspNetUsers`. HTTP-level anon-key REST denial remains untested.
- Render `bloomlog` Docker Web Service form is configured for `main`, Singapore, Free, Production, port 10000, forwarded headers, restricted hosts, and closed registration. A least-privilege runtime login choice is pending action-time user confirmation; the secret connection string is not configured. No service has been deployed and no live URL exists.
- The Development-only fictional seeder now covers all six categories with nine entries across two users, including public/private entries. Release tests after the update: 17 passed, 0 failed, 2 skipped (disposable PostgreSQL and browser URL prerequisites); Release build passed with 0 warnings/errors.
- Two existing local Playwright screenshots are preserved under `deliverables/screenshots/`. The six-page screenshot PDF was generated and visually inspected; it clearly labels local-only evidence and documents remaining screenshot gaps.
- A local Docker build could not run because the Docker daemon is unavailable. Render will build the image after push.

Next: resolve the pending limited-role choice; then configure the Supabase pooler secret, push the latest source, deploy to Render, perform live checks, capture all routes, regenerate and inspect the PDF, finalize links/report, and push the deliverables.
