using BloomLog.Web.Data;
using BloomLog.Web.Domain;

using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Infrastructure;
using Microsoft.EntityFrameworkCore.Metadata;

namespace BloomLog.Tests;

public sealed class PostgreSqlModelTests
{
    [Fact]
    public void ModelUsesPostgreSqlStringsConstraintsIndexesAndOwnershipCascade()
    {
        var options = new DbContextOptionsBuilder<ApplicationDbContext>()
            .UseNpgsql("Host=127.0.0.1;Database=bloomlog_model_test;Username=test;Password=test")
            .Options;
        using var db = new ApplicationDbContext(options);
        var model = db.GetService<IDesignTimeModel>().Model;
        var entry = model.FindEntityType(typeof(JournalEntry))!;

        Assert.Equal("JournalEntries", entry.GetTableName());
        Assert.Equal(typeof(string), entry.FindProperty(nameof(JournalEntry.Category))!.GetValueConverter()!.ProviderClrType);
        Assert.Equal(typeof(string), entry.FindProperty(nameof(JournalEntry.Visibility))!.GetValueConverter()!.ProviderClrType);
        Assert.True(entry.FindProperty(nameof(JournalEntry.Version))!.IsConcurrencyToken);
        Assert.Contains(entry.GetCheckConstraints(), constraint => constraint.Name == "CK_JournalEntries_Category");
        Assert.Contains(entry.GetCheckConstraints(), constraint => constraint.Name == "CK_JournalEntries_Visibility");
        Assert.Contains(entry.GetCheckConstraints(), constraint => constraint.Name == "CK_JournalEntries_Publication");
        Assert.Contains(entry.GetIndexes(), index => index.GetDatabaseName() == "IX_JournalEntries_Author_Created_Id");
        Assert.Contains(entry.GetIndexes(), index => index.GetDatabaseName() == "IX_JournalEntries_Visibility_Published_Id");
        Assert.Contains(entry.GetIndexes(), index => index.GetDatabaseName() == "IX_JournalEntries_Author_Visibility_Published_Id");
        Assert.Equal(DeleteBehavior.Cascade, entry.GetForeignKeys().Single().DeleteBehavior);
    }
}
