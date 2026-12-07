namespace BloomLog.Web.Domain;

public static class HandleRules
{
    public static string Normalize(string handle) => handle.Trim().ToLowerInvariant();

    public static bool IsValid(string? handle)
    {
        if (string.IsNullOrWhiteSpace(handle)) return false;
        var normalized = Normalize(handle);
        return normalized.Length is >= 3 and <= 30
            && normalized.All(character => character is >= 'a' and <= 'z' or >= '0' and <= '9' or '_');
    }
}
