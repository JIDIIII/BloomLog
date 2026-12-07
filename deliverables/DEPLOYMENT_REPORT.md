# BloomLog deployment and submission report

**Updated:** December 8, 2026 (Asia/Manila)

**Project:** University finals demonstration

## Result

BloomLog is live over HTTPS on Render Free at [https://bloomlog-tmuk.onrender.com](https://bloomlog-tmuk.onrender.com). The existing Blazor/.NET 10 application connects to the existing Supabase PostgreSQL project. The latest Render deployment is Live and remains in Production mode. At the user's request, public account creation is enabled for the supervised demonstration.

The website was verified in a real browser. The landing page and Identity sign-in page load, `/healthz` returns `{"status":"ok"}`, and an Identity lookup using a deliberately nonexistent test handle returned the expected invalid-credentials message rather than a database error. This verifies that the live app reached Supabase for the Identity query. It does not verify a successful sign-in or authenticated feature flow.

## Repository and deployment

- Private GitHub repository: <https://github.com/JIDIIII/BloomLog>.
- Branch: `main`. The deployed application source is commit `9710ed9` (Supabase CA trust and host configuration).
- Render service: Free Docker Web Service in Singapore, using .NET 10, Production, port 10000, forwarded headers, and `AllowedHosts=bloomlog-tmuk.onrender.com`.
- Render reports the latest deployment as **Live**. Logs confirm the app listens on `http://0.0.0.0:10000`.
- `Registration__Enabled=true` is configured in Render. The live `/Account/Register` form displays handle, password, and confirmation fields. Account submission was not performed during this verification.
- Fixed CI's locked-restore drift, then corrected the actual whitespace failure in `Program.cs`. The latest GitHub Actions verification runs were still in progress at the last check; CI remains enabled.
- Supabase's public root CA is included in the runtime image and referenced by `Root Certificate=/app/certs/supabase-prod-ca-2021.crt`. The connection uses the Seoul session pooler on port 5432, `SSL Mode=VerifyFull`, and `Trust Server Certificate=false`. OpenSSL verified the pooler certificate chain and hostname against this CA. No password or connection string is recorded here.

## Supabase PostgreSQL

- Existing project: BloomLog, organization IM 2, Seoul.
- The existing migrations `20261207104915_InitialPostgreSql` and `20261207112444_IdentitySchemaV2` were applied and the migration history, nine tables, indexes, constraints, and relationships were verified before deployment.
- Supabase `anon` and `authenticated` table/sequence grants were revoked, default privileges were configured, and RLS was enabled for application tables. The earlier SQL privilege check confirmed those roles cannot SELECT `JournalEntries` or `AspNetUsers`; a direct anonymous REST request was not tested.
- `/healthz` is a process health endpoint only; it does not query PostgreSQL. The live Identity lookup described above is the database connectivity evidence.
- The pooler connection now uses strict certificate and hostname verification. Supabase recommends its project CA with `verify-full`; the runtime config points Npgsql at that CA file.

## Functional verification

- Live browser checks: landing page, sign-in page, process health endpoint, and a Supabase-backed Identity lookup.
- A successful live login, logout, journal CRUD, garden, community, profile, and cross-user privacy flow were **not** verified. Public registration is intentionally disabled and no production demo credentials were available to test.
- Local verification remains as previously recorded: Release build passed; 17 Release tests passed, 0 failed, 2 skipped; a separate local two-account Playwright flow verified journal CRUD, privacy, categories, login/logout, community, profiles, garden, and responsive layout.
- The Render Free filesystem is ephemeral. Data Protection keys are process-local, so a restart may require users to sign in again.

## Screenshot PDF

- Existing file: `deliverables/BloomLog_Website_Screenshots.pdf`.
- 59 A4 pages with 56 screenshots (42 desktop and 14 mobile). The 58 original PNGs remain under `deliverables/screenshots/`.
- The screenshots are genuine captures from the local application and are labeled as local evidence; they are not screenshots of the deployed website. The existing PDF was not regenerated.

## Supervised demo access

Registration is enabled for the supervised demonstration, but no production demo account/password is documented and a successful account submission was not verified. Do not treat the invalid-credentials probe as a demo account. To prepare the existing fictional Alice and Bob accounts locally, follow the README's local PostgreSQL setup, set `Demo:Password` through .NET User Secrets, then run:

```sh
dotnet user-secrets set "Demo:Password" "<choose a strong demo password>" --project src/BloomLog.Web
dotnet run --project src/BloomLog.Web -- --seed-demo
```

The seeder is Development-only. Use the same password with handle `alice` or `bob` on the local application. Never put it in this report or the repository.

## Remaining limitations

- A valid live demo account is still needed to verify successful authentication and the authenticated journal, garden, and community flows. The registration page is enabled, but no account was created during this task.
- The application lacks email verification, account recovery, staff moderation, and external abuse reporting. Disable public signup after the supervised demonstration unless those controls are addressed.
- GitHub Actions verification remained in progress at the last check; no checks were disabled.
- The Render Free instance can spin down and its local Data Protection key ring is not persistent.
