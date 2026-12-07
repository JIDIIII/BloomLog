using BloomLog.Web.Data;

using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Infrastructure;
using Microsoft.EntityFrameworkCore.Metadata;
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

        var expectedMigrations = db.Database.GetMigrations().ToArray();
        Assert.NotEmpty(expectedMigrations);
        Assert.Equal(expectedMigrations, (await db.Database.GetAppliedMigrationsAsync()).ToArray());

        var journal = db.GetService<IDesignTimeModel>().Model.FindEntityType(typeof(BloomLog.Web.Domain.JournalEntry))!;
        var constraintNames = journal.GetCheckConstraints().Select(constraint => constraint.Name).ToHashSet(StringComparer.Ordinal);
        Assert.Contains("CK_JournalEntries_Category", constraintNames);
        Assert.Contains("CK_JournalEntries_Visibility", constraintNames);
        Assert.Contains("CK_JournalEntries_Publication", constraintNames);
        var databaseConstraints = await db.Database.SqlQueryRaw<string>("""
            SELECT conname AS "Value"
            FROM pg_catalog.pg_constraint
            WHERE conrelid = 'public."JournalEntries"'::regclass AND contype = 'c'
            """).ToListAsync();
        Assert.Contains("CK_JournalEntries_Category", databaseConstraints);
        Assert.Contains("CK_JournalEntries_Visibility", databaseConstraints);
        Assert.Contains("CK_JournalEntries_Publication", databaseConstraints);
        var databaseIndexes = await db.Database.SqlQueryRaw<string>("""
            SELECT indexname AS "Value"
            FROM pg_catalog.pg_indexes
            WHERE schemaname = 'public' AND tablename = 'JournalEntries'
            """).ToListAsync();
        Assert.Contains("IX_JournalEntries_Author_Created_Id", databaseIndexes);
        Assert.Contains("IX_JournalEntries_Visibility_Published_Id", databaseIndexes);
        var cascadeForeignKeys = await db.Database.SqlQueryRaw<string>("""
            SELECT conname AS "Value"
            FROM pg_catalog.pg_constraint
            WHERE conrelid = 'public."JournalEntries"'::regclass AND contype = 'f' AND confdeltype = 'c'
            """).ToListAsync();
        Assert.Contains("FK_JournalEntries_AspNetUsers_AuthorId", cascadeForeignKeys);
        Assert.True(journal.FindProperty(nameof(BloomLog.Web.Domain.JournalEntry.Version))!.IsConcurrencyToken);
        Assert.Contains(journal.GetIndexes(), index => index.GetDatabaseName() == "IX_JournalEntries_Author_Created_Id");
        Assert.Contains(journal.GetIndexes(), index => index.GetDatabaseName() == "IX_JournalEntries_Visibility_Published_Id");
    }
}
