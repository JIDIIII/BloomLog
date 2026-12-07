# BloomLog finals demonstration

Use a local Development app with fictional Alice and Bob demo accounts. Do not use personal journal content. Set the demo password through User Secrets and run `dotnet run --project src/BloomLog.Web -- --seed-demo` before starting the application.

## Walkthrough

1. Open the landing page and point out that entries begin private and public means visible to signed-in members.
2. Sign in as `alice`. Show the dashboard totals and her recent garden.
3. Open My Journal. Show the private book note and public movie entry. Create a new private hobby entry and note its privacy default.
4. Open My Garden. Show that each entry contributes one category-mapped plant and that changing an entry's category changes its plant without adding another.
5. Open a separate private browser window and sign in as `bob`. Visit Alice's member profile and Community. Bob sees only Alice's public entries and plants.
6. From Alice's session, publish the book entry. Refresh Bob's community page and show it now appears.
7. Change the book entry back to private. Refresh Bob's page and open the old entry URL directly; the next request no longer exposes it.
8. Delete an entry through the confirmation page. Show the corresponding plant and public entry disappear.
9. Update the display name in Settings, then sign out with the protected POST form. Request a protected page again and show that sign-in is required.
10. If a PostgreSQL-backed Playwright run has captured screenshots, show `docs/evidence/bloomlog-desktop-dashboard.png` and `docs/evidence/bloomlog-mobile-garden.png`. The local browser inspection did not save these authenticated-page screenshots. Do not claim a browser rehearsal until the test report contains actual results.

## Short architecture explanation

Razor pages use static server-side rendering. Account cookies are issued only in HTTP form requests. Scoped services derive the author from the authenticated server request and apply owner/public filters before projecting data. EF Core writes one `JournalEntry`; the plant is calculated from that entry's category and ID. PostgreSQL constraints and the concurrency token protect persisted data.

## Backup plan

Run the demonstration locally against the persistent development PostgreSQL volume. Keep a separate copy of the fictional test database backup before schema changes. If the host or internet is unavailable, the local app needs only .NET and PostgreSQL; it uses no remote font, image or catalog API.
