using System.ComponentModel.DataAnnotations;

using BloomLog.Web.Domain;

namespace BloomLog.Web.Services;

public sealed class EntryFormModel
{
    public Guid Id { get; set; }

    [Required, StringLength(120, MinimumLength = 1)]
    public string Title { get; set; } = "";

    [Required, StringLength(10_000, MinimumLength = 1)]
    public string Body { get; set; } = "";

    [EnumDataType(typeof(JournalCategory))]
    public JournalCategory Category { get; set; } = JournalCategory.Personal;

    [EnumDataType(typeof(EntryVisibility))]
    public EntryVisibility Visibility { get; set; } = EntryVisibility.Private;

    public Guid Version { get; set; }
}

public sealed record EntryCard(
    Guid Id,
    string Title,
    string Excerpt,
    JournalCategory Category,
    EntryVisibility Visibility,
    DateTimeOffset CreatedAt,
    DateTimeOffset? PublishedAt,
    Guid Version,
    string AuthorName,
    string AuthorHandle);

public sealed record EntryPage(EntryCard Entry, string Body, bool IsOwner);

public sealed record PagedEntries(IReadOnlyList<EntryCard> Entries, int Page, int PageSize, int TotalCount)
{
    public int PageCount => Math.Max(1, (int)Math.Ceiling(TotalCount / (double)PageSize));
}

public sealed record DashboardData(int TotalCount, int PrivateCount, int PublicCount, IReadOnlyList<EntryCard> RecentEntries);

public sealed record PublicMemberData(string Handle, string DisplayName, int PublicEntryCount, PagedEntries Entries);

public enum MutationStatus
{
    Success,
    Invalid,
    NotFound,
    Conflict
}

public sealed record MutationResult(MutationStatus Status, Guid? EntryId = null)
{
    public static MutationResult Ok(Guid? id = null) => new(MutationStatus.Success, id);
}
