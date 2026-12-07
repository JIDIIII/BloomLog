using BloomLog.Web.Domain;

namespace BloomLog.Tests;

public sealed class JournalDomainTests
{
    private static readonly DateTimeOffset FirstMoment = new(2026, 12, 7, 8, 0, 0, TimeSpan.FromHours(8));

    [Fact]
    public void Create_PrivateEntry_UsesUtcAndNoPublicationDate()
    {
        var entry = JournalEntry.Create("alice-id", "  A small day  ", "  A few notes.  ", JournalCategory.Personal, EntryVisibility.Private, FirstMoment);

        Assert.Equal("A small day", entry.Title);
        Assert.Equal("A few notes.", entry.Body);
        Assert.Equal(TimeSpan.Zero, entry.CreatedAt.Offset);
        Assert.Null(entry.PublishedAt);
        Assert.NotEqual(Guid.Empty, entry.Version);
    }

    [Fact]
    public void Create_PublicEntry_PublishesAtServerTime()
    {
        var entry = JournalEntry.Create("alice-id", "Weekend film", "A lovely story.", JournalCategory.Movie, EntryVisibility.Public, FirstMoment);

        Assert.Equal(FirstMoment.ToUniversalTime(), entry.PublishedAt);
    }

    [Fact]
    public void Update_VisibilityTransitions_SetAndClearPublicationTime_WithoutChangingPlantIdentity()
    {
        var entry = JournalEntry.Create("alice-id", "A book", "A page.", JournalCategory.Book, EntryVisibility.Private, FirstMoment);
        var id = entry.Id;
        var initialVersion = entry.Version;

        Assert.True(entry.Update("A book", "A page.", JournalCategory.Book, EntryVisibility.Public, initialVersion, FirstMoment.AddDays(1)));
        var firstPublication = entry.PublishedAt;
        Assert.Equal(FirstMoment.AddDays(1).ToUniversalTime(), firstPublication);

        Assert.True(entry.Update("A book", "A second page.", JournalCategory.Book, EntryVisibility.Public, entry.Version, FirstMoment.AddDays(2)));
        Assert.Equal(firstPublication, entry.PublishedAt);

        Assert.True(entry.Update("A book", "A second page.", JournalCategory.Book, EntryVisibility.Private, entry.Version, FirstMoment.AddDays(3)));
        Assert.Null(entry.PublishedAt);
        Assert.Equal(id, entry.Id);
    }

    [Fact]
    public void Update_RejectsStaleVersionWithoutChangingEntry()
    {
        var entry = JournalEntry.Create("alice-id", "Before", "Original words.", JournalCategory.Book, EntryVisibility.Private, FirstMoment);
        var stale = entry.Version;
        Assert.True(entry.Update("After", "New words.", JournalCategory.Game, EntryVisibility.Private, stale, FirstMoment.AddMinutes(1)));

        Assert.False(entry.Update("Overwritten", "Forged words.", JournalCategory.Book, EntryVisibility.Public, stale, FirstMoment.AddMinutes(2)));
        Assert.Equal("After", entry.Title);
        Assert.Equal(EntryVisibility.Private, entry.Visibility);
    }

    [Theory]
    [InlineData(" ", "body", JournalCategory.Book, EntryVisibility.Private)]
    [InlineData("title", "   ", JournalCategory.Book, EntryVisibility.Private)]
    [InlineData("title", "body", (JournalCategory)99, EntryVisibility.Private)]
    [InlineData("title", "body", JournalCategory.Book, (EntryVisibility)99)]
    public void Validation_RejectsWhitespaceAndUndefinedValues(string title, string body, JournalCategory category, EntryVisibility visibility)
    {
        Assert.False(JournalEntryRules.IsValid(title, body, category, visibility));
    }

    [Fact]
    public void Validation_EnforcesLengthLimits()
    {
        Assert.False(JournalEntryRules.IsValid(new string('t', 121), "body", JournalCategory.Personal, EntryVisibility.Private));
        Assert.False(JournalEntryRules.IsValid("title", new string('b', 10_001), JournalCategory.Personal, EntryVisibility.Private));
        Assert.True(JournalEntryRules.IsValid(new string('t', 120), new string('b', 10_000), JournalCategory.Personal, EntryVisibility.Private));
    }

    [Theory]
    [InlineData("Alice_1", "alice_1", true)]
    [InlineData("ab", "ab", false)]
    [InlineData("a-bc", "a-bc", false)]
    [InlineData("ñando", "ñando", false)]
    [InlineData("a_user_with_a_handle_that_is_too_long_for_the_demo", "a_user_with_a_handle_that_is_too_long_for_the_demo", false)]
    public void HandleRules_NormalizeAndRestrictHandles(string input, string expected, bool valid)
    {
        Assert.Equal(expected.ToLowerInvariant(), HandleRules.Normalize(input));
        Assert.Equal(valid, HandleRules.IsValid(input));
    }

    [Fact]
    public void PlantRegistry_HasOneUniqueMappingForEveryCategory()
    {
        Assert.Equal(6, PlantRegistry.Categories.Count);
        Assert.All(PlantRegistry.Categories, category => Assert.False(string.IsNullOrWhiteSpace(PlantRegistry.For(category).Label)));
        Assert.Equal(6, PlantRegistry.Categories.Select(category => PlantRegistry.For(category).PlantKey).Distinct().Count());
    }
}
