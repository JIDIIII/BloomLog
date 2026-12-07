using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.Extensions.Configuration;

namespace BloomLog.Tests;

public sealed class BloomLogApplicationFactory : WebApplicationFactory<Program>
{
    private readonly string? previousConnectionString = Environment.GetEnvironmentVariable("ConnectionStrings__DefaultConnection");

    public BloomLogApplicationFactory()
    {
        var connectionString = Environment.GetEnvironmentVariable("BLOOMLOG_TEST_POSTGRES")
            ?? "Host=127.0.0.1;Port=5432;Database=bloomlog_test_not_used;Username=test;Password=test";
        Environment.SetEnvironmentVariable("ConnectionStrings__DefaultConnection", connectionString);
    }

    protected override void ConfigureWebHost(IWebHostBuilder builder)
    {
        builder.UseEnvironment("Testing");
        builder.UseSetting("https_port", "443");
        builder.ConfigureAppConfiguration((_, configuration) => configuration.AddInMemoryCollection(
            new Dictionary<string, string?> { ["AllowedHosts"] = "localhost;127.0.0.1" }));
    }

    protected override void Dispose(bool disposing)
    {
        base.Dispose(disposing);
        Environment.SetEnvironmentVariable("ConnectionStrings__DefaultConnection", previousConnectionString);
    }
}

public sealed class RequiresPostgreSqlFactAttribute : FactAttribute
{
    public RequiresPostgreSqlFactAttribute()
    {
        if (string.IsNullOrWhiteSpace(Environment.GetEnvironmentVariable("BLOOMLOG_TEST_POSTGRES")))
            Skip = "Set BLOOMLOG_TEST_POSTGRES to a disposable PostgreSQL database whose name ends in _test.";
    }
}

public sealed class RequiresBrowserFactAttribute : FactAttribute
{
    public RequiresBrowserFactAttribute()
    {
        if (string.IsNullOrWhiteSpace(Environment.GetEnvironmentVariable("BLOOMLOG_BASE_URL"))
            || string.IsNullOrWhiteSpace(Environment.GetEnvironmentVariable("BLOOMLOG_E2E_PASSWORD")))
            Skip = "Set BLOOMLOG_BASE_URL and BLOOMLOG_E2E_PASSWORD and install Playwright Chromium to run browser checks.";
    }
}
