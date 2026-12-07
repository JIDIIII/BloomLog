namespace BloomLog.Web.Domain;

public static class JournalEntryRules
{
    public static bool IsValid(string? title, string? body, JournalCategory category, EntryVisibility visibility)
    {
        var trimmedTitle = title?.Trim();
        var trimmedBody = body?.Trim();
        return !string.IsNullOrEmpty(trimmedTitle)
            && trimmedTitle.Length <= 120
            && !string.IsNullOrWhiteSpace(trimmedBody)
            && trimmedBody.Length <= 10_000
            && Enum.IsDefined(category)
            && Enum.IsDefined(visibility);
    }
}
