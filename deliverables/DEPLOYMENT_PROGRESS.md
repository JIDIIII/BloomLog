# BloomLog deployment progress

Last updated: 2026-12-08 (Asia/Manila)

## Completed

- Preserved the existing Blazor/.NET 10 application and existing Supabase PostgreSQL project.
- Private repository: https://github.com/JIDIIII/BloomLog, branch `main`.
- Applied the existing EF Core migrations and verified the schema and grants before deployment.
- Captured the existing local screenshots and completed the 59-page PDF. This artifact was not regenerated.
- Created the Render Free Docker service in Singapore and fixed both actual deployment failures: locked NuGet restore during build, and malformed Render connection string at startup.
- Corrected GitHub CI restore drift and the actual `Program.cs` formatting failure. The latest workflow is run #7 on `9710ed9`; it was still in progress at the last check.
- Added the public Supabase root CA to the runtime image and configured strict CA plus hostname verification. OpenSSL verified the pooler certificate chain and hostname.
- Latest Render deployment for `9710ed9` is Live. The production app listens on `0.0.0.0:10000`.
- Verified the live landing page, sign-in page, `/healthz`, and a Supabase-backed Identity lookup using a nonexistent handle.
- At the user's request, enabled `Registration__Enabled=true` in Render. The latest deployment is Live and the registration form displays correctly; an account was not created during verification.

## Limits still to verify

- No valid live demo account/password is available in the workspace, so successful login and authenticated flows remain unverified. Public registration is temporarily enabled for the supervised demonstration at the user's request.
- BloomLog lacks email verification, account recovery, staff moderation, and external abuse reporting. Disable signup after the demonstration unless those controls are addressed.
- Successful sign-in, authenticated journal CRUD, garden, community, and cross-account privacy have not been verified on the hosted site. The existing local two-account Playwright verification and screenshots remain available.
- The health endpoint only confirms the web process, not database health. Database connectivity evidence is the live Identity query.
- Render Free uses ephemeral storage for Data Protection keys; a restart may invalidate login cookies.

See [DEPLOYMENT_REPORT.md](DEPLOYMENT_REPORT.md), [SUBMISSION_LINKS.md](SUBMISSION_LINKS.md), and [BloomLog_Website_Screenshots.pdf](BloomLog_Website_Screenshots.pdf).
