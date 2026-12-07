using Microsoft.Playwright;

using static Microsoft.Playwright.Assertions;

namespace BloomLog.Tests;

public sealed class BloomLogBrowserFlowTests
{
    [RequiresBrowserFact]
    public async Task TwoMembersCanJournalAndOnlySeePublicEntries()
    {
        var baseUrl = Environment.GetEnvironmentVariable("BLOOMLOG_BASE_URL")!;
        var password = Environment.GetEnvironmentVariable("BLOOMLOG_E2E_PASSWORD");
        if (string.IsNullOrWhiteSpace(password))
            throw new InvalidOperationException("Set BLOOMLOG_E2E_PASSWORD to a strong password for disposable browser-test accounts.");

        using var playwright = await Playwright.CreateAsync();
        await using var browser = await playwright.Chromium.LaunchAsync(new BrowserTypeLaunchOptions { Headless = true });
        var aliceContext = await browser.NewContextAsync(new BrowserNewContextOptions { IgnoreHTTPSErrors = true, ViewportSize = new() { Width = 1440, Height = 1000 } });
        var bobContext = await browser.NewContextAsync(new BrowserNewContextOptions { IgnoreHTTPSErrors = true, ViewportSize = new() { Width = 1280, Height = 900 } });
        try
        {
            var alice = await aliceContext.NewPageAsync();
            var bob = await bobContext.NewPageAsync();
            var suffix = Guid.NewGuid().ToString("N")[..7];
            var aliceHandle = $"alice_{suffix}";
            var bobHandle = $"bob_{suffix}";

            await RegisterAsync(alice, baseUrl, aliceHandle, password);
            await CreateEntryAsync(alice, "My Reading Notes", "Private reading notes for a quiet afternoon.", "Book", "Private");
            var privateEntryUrl = alice.Url;
            var privateEntryId = EntryId(privateEntryUrl);
            await CreateEntryAsync(alice, "Weekend Movie", "A gentle story and a walk home beneath the evening sky.", "Movie", "Public");
            var publicEntryUrl = alice.Url;
            var publicEntryId = EntryId(publicEntryUrl);

            var evidencePath = Path.GetFullPath(Path.Combine(AppContext.BaseDirectory, "../../../../../docs/evidence"));
            Directory.CreateDirectory(evidencePath);
            await alice.GotoAsync(new Uri(new Uri(baseUrl), "/dashboard").ToString());
            await alice.ScreenshotAsync(new PageScreenshotOptions { Path = Path.Combine(evidencePath, "bloomlog-desktop-dashboard.png"), FullPage = true });

            await RegisterAsync(bob, baseUrl, bobHandle, password);
            await bob.GotoAsync(new Uri(new Uri(baseUrl), "/community").ToString());
            await Expect(bob.GetByText("Weekend Movie")).ToBeVisibleAsync();
            await Expect(bob.GetByText("My Reading Notes")).Not.ToBeVisibleAsync();

            var privateResponse = await bob.GotoAsync(privateEntryUrl);
            Assert.NotNull(privateResponse);
            Assert.Equal(404, privateResponse.Status);
            var editResponse = await bob.GotoAsync(new Uri(new Uri(baseUrl), $"/entries/{publicEntryId}/edit").ToString());
            Assert.NotNull(editResponse);
            Assert.Equal(404, editResponse.Status);

            await alice.GotoAsync(new Uri(new Uri(baseUrl), $"/entries/{privateEntryId}/edit").ToString());
            await alice.Locator("#entry-visibility").SelectOptionAsync("Public");
            await alice.GetByRole(AriaRole.Button, new() { Name = "Save changes" }).ClickAsync();
            await alice.WaitForURLAsync(new System.Text.RegularExpressions.Regex("/entries/"));
            await bob.GotoAsync(new Uri(new Uri(baseUrl), "/community").ToString());
            await Expect(bob.GetByText("My Reading Notes")).ToBeVisibleAsync();

            await alice.GotoAsync(new Uri(new Uri(baseUrl), $"/entries/{publicEntryId}/edit").ToString());
            await alice.Locator("#entry-category").SelectOptionAsync("Game");
            await alice.GetByRole(AriaRole.Button, new() { Name = "Save changes" }).ClickAsync();
            await alice.WaitForURLAsync(new System.Text.RegularExpressions.Regex("/entries/"));
            await bob.GotoAsync(new Uri(new Uri(baseUrl), $"/members/{aliceHandle}").ToString());
            await Expect(bob.GetByText("Games").First).ToBeVisibleAsync();

            await alice.GotoAsync(new Uri(new Uri(baseUrl), $"/entries/{privateEntryId}/edit").ToString());
            await alice.Locator("#entry-visibility").SelectOptionAsync("Private");
            await alice.GetByRole(AriaRole.Button, new() { Name = "Save changes" }).ClickAsync();
            await alice.WaitForURLAsync(new System.Text.RegularExpressions.Regex("/entries/"));
            await bob.GotoAsync(new Uri(new Uri(baseUrl), "/community").ToString());
            await Expect(bob.GetByText("My Reading Notes")).Not.ToBeVisibleAsync();
            var privateAgain = await bob.GotoAsync(privateEntryUrl);
            Assert.NotNull(privateAgain);
            Assert.Equal(404, privateAgain.Status);

            await alice.GotoAsync(new Uri(new Uri(baseUrl), $"/entries/{publicEntryId}/delete").ToString());
            await alice.GetByLabel("I understand this entry will be deleted").CheckAsync();
            await alice.GetByRole(AriaRole.Button, new() { Name = "Delete entry" }).ClickAsync();
            await alice.WaitForURLAsync(new System.Text.RegularExpressions.Regex("/journal"));
            await bob.GotoAsync(new Uri(new Uri(baseUrl), "/community").ToString());
            await Expect(bob.GetByText("Weekend Movie")).Not.ToBeVisibleAsync();

            await alice.SetViewportSizeAsync(360, 800);
            await alice.GotoAsync(new Uri(new Uri(baseUrl), "/garden").ToString());
            var width = await alice.EvaluateAsync<int>("document.documentElement.scrollWidth");
            Assert.True(width <= 360, $"Mobile layout overflows horizontally: {width}px.");
            await alice.ScreenshotAsync(new PageScreenshotOptions { Path = Path.Combine(evidencePath, "bloomlog-mobile-garden.png"), FullPage = true });

            await alice.GetByRole(AriaRole.Button, new() { Name = "Plant guide" }).ClickAsync();
            await Expect(alice.GetByText("A plant is a visual reflection of one journal entry.")).ToBeVisibleAsync();

            await alice.GetByRole(AriaRole.Button, new() { Name = "Sign out" }).ClickAsync();
            await alice.WaitForURLAsync(new System.Text.RegularExpressions.Regex("/$"));
            await alice.GotoAsync(new Uri(new Uri(baseUrl), "/journal").ToString());
            await Expect(alice.GetByRole(AriaRole.Heading, new() { Name = "Return to your garden" })).ToBeVisibleAsync();
        }
        finally
        {
            await aliceContext.CloseAsync();
            await bobContext.CloseAsync();
        }
    }

    private static async Task RegisterAsync(IPage page, string baseUrl, string handle, string password)
    {
        await page.GotoAsync(new Uri(new Uri(baseUrl), "/Account/Register").ToString());
        await page.GetByLabel("Handle").FillAsync(handle);
        await page.GetByLabel("Password").FillAsync(password);
        await page.GetByLabel("Confirm password").FillAsync(password);
        await page.GetByRole(AriaRole.Button, new() { Name = "Create account" }).ClickAsync();
        await page.WaitForURLAsync(new System.Text.RegularExpressions.Regex("/dashboard$"));
    }

    private static async Task CreateEntryAsync(IPage page, string title, string body, string category, string visibility)
    {
        await page.GotoAsync(new Uri(new Uri(page.Url), "/journal/new").ToString());
        await page.GetByLabel("Title").FillAsync(title);
        await page.GetByLabel("Your notes").FillAsync(body);
        await page.Locator("#entry-category").SelectOptionAsync(category);
        await page.Locator("#entry-visibility").SelectOptionAsync(visibility);
        await page.GetByRole(AriaRole.Button, new() { Name = "Save entry" }).ClickAsync();
        await page.WaitForURLAsync(new System.Text.RegularExpressions.Regex("/entries/"));
    }

    private static Guid EntryId(string url)
    {
        var lastSegment = new Uri(url).Segments.Last().Trim('/');
        return Guid.Parse(lastSegment);
    }
}
