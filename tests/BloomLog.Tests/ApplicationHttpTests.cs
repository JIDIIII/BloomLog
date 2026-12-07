using System.Net;

using Microsoft.AspNetCore.Mvc.Testing;

namespace BloomLog.Tests;

public sealed class ApplicationHttpTests
{
    [Fact]
    public async Task LandingAccountPagesAndHealthRespondThroughRealApplicationPipeline()
    {
        await using var factory = new BloomLogApplicationFactory();
        using var client = factory.CreateClient(new WebApplicationFactoryClientOptions
        {
            BaseAddress = new Uri("https://localhost"),
            AllowAutoRedirect = false
        });

        var landing = await client.GetAsync("/");
        Assert.Equal(HttpStatusCode.OK, landing.StatusCode);
        var landingHtml = await landing.Content.ReadAsStringAsync();
        Assert.Contains("Keep the moments.", landingHtml);
        Assert.Contains("Your entries start private", landingHtml);

        var register = await client.GetAsync("/Account/Register");
        Assert.Equal(HttpStatusCode.OK, register.StatusCode);
        Assert.Contains("Create your BloomLog", await register.Content.ReadAsStringAsync());

        var login = await client.GetAsync("/Account/Login");
        Assert.Equal(HttpStatusCode.OK, login.StatusCode);
        Assert.Contains("Return to your garden", await login.Content.ReadAsStringAsync());

        var health = await client.GetAsync("/healthz/");
        Assert.Equal(HttpStatusCode.OK, health.StatusCode);
        Assert.Contains("ok", await health.Content.ReadAsStringAsync());

        var protectedPage = await client.GetAsync("/dashboard");
        Assert.Equal(HttpStatusCode.Redirect, protectedPage.StatusCode);
        Assert.Contains("Account/Login", protectedPage.Headers.Location?.ToString());
    }
}
