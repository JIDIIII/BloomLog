using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Options;

namespace BloomLog.Web.Data;

public sealed class ApplicationDbContextFactory : IDesignTimeDbContextFactory<ApplicationDbContext>
{
    private static readonly IServiceProvider IdentityModelServices = CreateIdentityModelServices();

    public ApplicationDbContext CreateDbContext(string[] args)
    {
        var configuration = new ConfigurationBuilder()
            .AddUserSecrets<ApplicationUser>(optional: true)
            .AddEnvironmentVariables()
            .Build();
        var connectionString = configuration.GetConnectionString("DefaultConnection");
        if (string.IsNullOrWhiteSpace(connectionString))
            throw new InvalidOperationException("Set ConnectionStrings:DefaultConnection in User Secrets or the environment before using EF tools.");

        var options = new DbContextOptionsBuilder<ApplicationDbContext>()
            .UseApplicationServiceProvider(IdentityModelServices)
            .UseNpgsql(connectionString)
            .Options;
        return new ApplicationDbContext(options);
    }

    private static IServiceProvider CreateIdentityModelServices()
    {
        var identityOptions = new IdentityOptions();
        identityOptions.Stores.SchemaVersion = IdentitySchemaVersions.Version2;
        return new ServiceCollection()
            .AddSingleton<IOptions<IdentityOptions>>(Options.Create(identityOptions))
            .BuildServiceProvider();
    }
}
