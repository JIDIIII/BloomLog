using BloomLog.Web.Data;

using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;

using Npgsql;

namespace BloomLog.Tests;

public sealed class PostgreSqlMigrationTests
{
    [RequiresPostgreSqlFact]
    public async Task TestDatabaseMigratesAndHasJournalConstraintsAndIndexes()
    {
        var connectionString = Environment.GetEnvironmentVariable("BLOOMLOG_TEST_POSTGRES")!;
        var connection = new NpgsqlConnectionStringBuilder(connectionString);
        if (connection.Database?.EndsWith("_test", StringComparison.OrdinalIgnoreCase) != true)
            throw new InvalidOperationException("Refusing to migrate a database unless its name ends with _test.");

        await using var factory = new BloomLogApplicationFactory();
        await using var scope = factory.Services.CreateAsyncScope();
        var db = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();
        await db.Database.MigrateAsync();

        var expectedMigration = Assert.Single(db.Database.GetMigrations());
        Assert.Contains(expectedMigration, await db.Database.GetAppliedMigrationsAsync());

        var journal = db.Model.FindEntityType(typeof(BloomLog.Web.Domain.JournalEntry))!;
        var constraintNames = journal.GetCheckConstraints().Select(constraint => constraint.Name).ToHashSet(StringComparer.Ordinal);
        Assert.Contains("CK_JournalEntries_Category", constraintNames);
        Assert.Contains("CK_JournalEntries_Visibility", constraintNames);
        Assert.Contains("CK_JournalEntries_Publication", constraintNames);
        Assert.True(journal.FindProperty(nameof(BloomLog.Web.Domain.JournalEntry.Version))!.IsConcurrencyToken);
        Assert.Contains(journal.GetIndexes(), index => index.GetDatabaseName() == "IX_JournalEntries_Author_Created_Id");
        Assert.Contains(journal.GetIndexes(), index => index.GetDatabaseName() == "IX_JournalEntries_Visibility_Published_Id");
    }
}
