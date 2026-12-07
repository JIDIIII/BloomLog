namespace BloomLog.Web.Domain;

public sealed record PlantDescription(string Label, string PlantKey, string Symbol, string Color, string CareNote);

public static class PlantRegistry
{
    private static readonly IReadOnlyDictionary<JournalCategory, PlantDescription> Plants =
        new Dictionary<JournalCategory, PlantDescription>
        {
            [JournalCategory.Personal] = new("Personal Journal", "seedling", "♧", "sage", "A small green start."),
            [JournalCategory.Movie] = new("Movies", "sunflower", "✿", "sun", "Bright petals turn toward stories."),
            [JournalCategory.Book] = new("Books", "fern", "❧", "fern", "A fern unfurls with every chapter."),
            [JournalCategory.Game] = new("Games", "cactus", "♧", "cactus", "A sturdy cactus keeps its own pace."),
            [JournalCategory.Hobby] = new("Hobbies", "tulip", "❀", "rose", "A tulip opens to the things you love."),
            [JournalCategory.Other] = new("Others", "clover", "☘", "clover", "A little luck for the unexpected.")
        };

    public static IReadOnlyList<JournalCategory> Categories { get; } = Enum.GetValues<JournalCategory>();

    public static PlantDescription For(JournalCategory category) => Plants[category];
}
