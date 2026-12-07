namespace BloomLog.Web.Domain;

public sealed class JournalEntry
{
    private JournalEntry() { }

    public Guid Id { get; private set; }
    public string AuthorId { get; private set; } = "";
    public Data.ApplicationUser Author { get; private set; } = null!;
    public string Title { get; private set; } = "";
    public string Body { get; private set; } = "";
    public JournalCategory Category { get; private set; }
    public EntryVisibility Visibility { get; private set; } = EntryVisibility.Private;
    public DateTimeOffset CreatedAt { get; private set; }
    public DateTimeOffset UpdatedAt { get; private set; }
    public DateTimeOffset? PublishedAt { get; private set; }
    public Guid Version { get; private set; }

    public static JournalEntry Create(string authorId, string title, string body, JournalCategory category, EntryVisibility visibility, DateTimeOffset now)
    {
        var normalizedTitle = title.Trim();
        var normalizedBody = body.Trim();
        if (string.IsNullOrWhiteSpace(authorId) || !JournalEntryRules.IsValid(normalizedTitle, normalizedBody, category, visibility))
        {
            throw new ArgumentException("Entry details are invalid.");
        }

        var utcNow = now.ToUniversalTime();
        return new JournalEntry
        {
            Id = Guid.NewGuid(),
            AuthorId = authorId,
            Title = normalizedTitle,
            Body = normalizedBody,
            Category = category,
            Visibility = visibility,
            CreatedAt = utcNow,
            UpdatedAt = utcNow,
            PublishedAt = visibility == EntryVisibility.Public ? utcNow : null,
            Version = Guid.NewGuid()
        };
    }

    public bool Update(string title, string body, JournalCategory category, EntryVisibility visibility, Guid expectedVersion, DateTimeOffset now)
    {
        if (expectedVersion != Version || !JournalEntryRules.IsValid(title, body, category, visibility))
        {
            return false;
        }

        if (Visibility == EntryVisibility.Private && visibility == EntryVisibility.Public)
        {
            PublishedAt = now.ToUniversalTime();
        }
        else if (Visibility == EntryVisibility.Public && visibility == EntryVisibility.Private)
        {
            PublishedAt = null;
        }

        Title = title.Trim();
        Body = body.Trim();
        Category = category;
        Visibility = visibility;
        UpdatedAt = now.ToUniversalTime();
        Version = Guid.NewGuid();
        return true;
    }
}
