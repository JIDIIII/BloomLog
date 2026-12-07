using BloomLog.Web.Data;
using BloomLog.Web.Domain;

using Microsoft.EntityFrameworkCore;

namespace BloomLog.Web.Services;

public sealed class JournalService(ApplicationDbContext db, ICurrentUser currentUser, TimeProvider clock)
{
    public const int JournalPageSize = 20;
    public const int GardenPageSize = 24;

    public async Task<DashboardData> GetDashboardAsync(CancellationToken cancellationToken = default)
    {
        var userId = await RequireActiveUserIdAsync(cancellationToken);
        var query = db.JournalEntries.AsNoTracking().Where(entry => entry.AuthorId == userId);
        var total = await query.CountAsync(cancellationToken);
        var privateCount = await query.CountAsync(entry => entry.Visibility == EntryVisibility.Private, cancellationToken);
        var publicCount = total - privateCount;
        var recent = await Project(query.OrderByDescending(entry => entry.CreatedAt).ThenByDescending(entry => entry.Id))
            .Take(4).ToListAsync(cancellationToken);
        return new DashboardData(total, privateCount, publicCount, recent);
    }

    public async Task<PagedEntries> GetJournalAsync(JournalCategory? category, EntryVisibility? visibility, int page, CancellationToken cancellationToken = default)
    {
        var userId = await RequireActiveUserIdAsync(cancellationToken);
        page = Math.Max(page, 1);
        var query = db.JournalEntries.AsNoTracking().Where(entry => entry.AuthorId == userId);
        if (category.HasValue && Enum.IsDefined(category.Value)) query = query.Where(entry => entry.Category == category.Value);
        if (visibility.HasValue && Enum.IsDefined(visibility.Value)) query = query.Where(entry => entry.Visibility == visibility.Value);
        var total = await query.CountAsync(cancellationToken);
        var rows = await Project(query.OrderByDescending(entry => entry.CreatedAt).ThenByDescending(entry => entry.Id))
            .Skip((page - 1) * JournalPageSize).Take(JournalPageSize).ToListAsync(cancellationToken);
        return new PagedEntries(rows, page, JournalPageSize, total);
    }

    public async Task<PagedEntries> GetGardenAsync(JournalCategory? category, int page, CancellationToken cancellationToken = default)
    {
        var userId = await RequireActiveUserIdAsync(cancellationToken);
        page = Math.Max(page, 1);
        var query = db.JournalEntries.AsNoTracking().Where(entry => entry.AuthorId == userId);
        if (category.HasValue && Enum.IsDefined(category.Value)) query = query.Where(entry => entry.Category == category.Value);
        var total = await query.CountAsync(cancellationToken);
        var rows = await Project(query.OrderByDescending(entry => entry.CreatedAt).ThenByDescending(entry => entry.Id))
            .Skip((page - 1) * GardenPageSize).Take(GardenPageSize).ToListAsync(cancellationToken);
        return new PagedEntries(rows, page, GardenPageSize, total);
    }

    public async Task<PagedEntries> GetCommunityAsync(JournalCategory? category, int page, CancellationToken cancellationToken = default)
    {
        _ = await RequireActiveUserIdAsync(cancellationToken);
        page = Math.Max(page, 1);
        var query = PublicEntries();
        if (category.HasValue && Enum.IsDefined(category.Value)) query = query.Where(entry => entry.Category == category.Value);
        var total = await query.CountAsync(cancellationToken);
        var rows = await Project(query.OrderByDescending(entry => entry.PublishedAt).ThenByDescending(entry => entry.Id))
            .Skip((page - 1) * JournalPageSize).Take(JournalPageSize).ToListAsync(cancellationToken);
        return new PagedEntries(rows, page, JournalPageSize, total);
    }

    public async Task<PublicMemberData?> GetPublicMemberAsync(string handle, int page, CancellationToken cancellationToken = default)
    {
        _ = await RequireActiveUserIdAsync(cancellationToken);
        var normalized = handle.Trim().ToUpperInvariant();
        var author = await db.Users.AsNoTracking()
            .Where(user => user.NormalizedUserName == normalized && user.IsActive)
            .Select(user => new { user.Id, user.UserName, user.DisplayName })
            .SingleOrDefaultAsync(cancellationToken);
        if (author is null || author.UserName is null) return null;

        page = Math.Max(page, 1);
        var query = PublicEntries().Where(entry => entry.AuthorId == author.Id);
        var total = await query.CountAsync(cancellationToken);
        var rows = await Project(query.OrderByDescending(entry => entry.PublishedAt).ThenByDescending(entry => entry.Id))
            .Skip((page - 1) * GardenPageSize).Take(GardenPageSize).ToListAsync(cancellationToken);
        return new PublicMemberData(author.UserName, author.DisplayName ?? author.UserName, total,
            new PagedEntries(rows, page, GardenPageSize, total));
    }

    public async Task<EntryPage?> GetEntryAsync(Guid id, CancellationToken cancellationToken = default)
    {
        var userId = await RequireActiveUserIdAsync(cancellationToken);
        var entry = await db.JournalEntries.AsNoTracking()
            .Where(item => item.Id == id && (item.AuthorId == userId || (item.Visibility == EntryVisibility.Public && item.Author.IsActive)))
            .Select(item => new
            {
                item.Id,
                item.AuthorId,
                item.Title,
                item.Body,
                item.Category,
                item.Visibility,
                item.CreatedAt,
                item.PublishedAt,
                item.Version,
                AuthorName = item.Author.DisplayName ?? item.Author.UserName!,
                AuthorHandle = item.Author.UserName!
            })
            .SingleOrDefaultAsync(cancellationToken);
        if (entry is null) return null;
        var card = new EntryCard(entry.Id, entry.Title, MakeExcerpt(entry.Body), entry.Category, entry.Visibility,
            entry.CreatedAt, entry.PublishedAt, entry.Version, entry.AuthorName, entry.AuthorHandle);
        return new EntryPage(card, entry.Body, entry.AuthorId == userId);
    }

    public async Task<MutationResult> CreateAsync(EntryFormModel model, CancellationToken cancellationToken = default)
    {
        var userId = await RequireActiveUserIdAsync(cancellationToken);
        if (!JournalEntryRules.IsValid(model.Title, model.Body, model.Category, model.Visibility))
            return new MutationResult(MutationStatus.Invalid);
        var entry = JournalEntry.Create(userId, model.Title, model.Body, model.Category, model.Visibility, clock.GetUtcNow());
        db.JournalEntries.Add(entry);
        await db.SaveChangesAsync(cancellationToken);
        return MutationResult.Ok(entry.Id);
    }

    public async Task<(MutationResult Result, EntryFormModel? Model)> GetEditorAsync(Guid id, CancellationToken cancellationToken = default)
    {
        var userId = await RequireActiveUserIdAsync(cancellationToken);
        var entry = await db.JournalEntries.AsNoTracking().SingleOrDefaultAsync(item => item.Id == id && item.AuthorId == userId, cancellationToken);
        if (entry is null) return (new MutationResult(MutationStatus.NotFound), null);
        return (MutationResult.Ok(entry.Id), new EntryFormModel
        {
            Id = entry.Id,
            Title = entry.Title,
            Body = entry.Body,
            Category = entry.Category,
            Visibility = entry.Visibility,
            Version = entry.Version
        });
    }

    public async Task<MutationResult> UpdateAsync(EntryFormModel model, CancellationToken cancellationToken = default)
    {
        var userId = await RequireActiveUserIdAsync(cancellationToken);
        var entry = await db.JournalEntries.SingleOrDefaultAsync(item => item.Id == model.Id && item.AuthorId == userId, cancellationToken);
        if (entry is null) return new MutationResult(MutationStatus.NotFound);
        if (!JournalEntryRules.IsValid(model.Title, model.Body, model.Category, model.Visibility))
            return new MutationResult(MutationStatus.Invalid);
        if (!entry.Update(model.Title, model.Body, model.Category, model.Visibility, model.Version, clock.GetUtcNow()))
            return new MutationResult(MutationStatus.Conflict);
        try
        {
            await db.SaveChangesAsync(cancellationToken);
            return MutationResult.Ok(entry.Id);
        }
        catch (DbUpdateConcurrencyException)
        {
            return new MutationResult(MutationStatus.Conflict);
        }
    }

    public async Task<MutationResult> DeleteAsync(Guid id, Guid expectedVersion, CancellationToken cancellationToken = default)
    {
        var userId = await RequireActiveUserIdAsync(cancellationToken);
        var entry = await db.JournalEntries.SingleOrDefaultAsync(item => item.Id == id && item.AuthorId == userId, cancellationToken);
        if (entry is null) return new MutationResult(MutationStatus.NotFound);
        if (entry.Version != expectedVersion) return new MutationResult(MutationStatus.Conflict);
        db.JournalEntries.Remove(entry);
        try
        {
            await db.SaveChangesAsync(cancellationToken);
            return MutationResult.Ok(id);
        }
        catch (DbUpdateConcurrencyException)
        {
            return new MutationResult(MutationStatus.Conflict);
        }
    }

    private IQueryable<JournalEntry> PublicEntries() => db.JournalEntries.AsNoTracking()
        .Where(entry => entry.Visibility == EntryVisibility.Public && entry.PublishedAt != null && entry.Author.IsActive);

    private static IQueryable<EntryCard> Project(IOrderedQueryable<JournalEntry> query) => query.Select(entry => new EntryCard(
        entry.Id, entry.Title,
        entry.Body.Length > 180 ? entry.Body.Substring(0, 180) + "…" : entry.Body,
        entry.Category, entry.Visibility, entry.CreatedAt, entry.PublishedAt, entry.Version,
        entry.Author.DisplayName ?? entry.Author.UserName!, entry.Author.UserName!));

    private async Task<string> RequireActiveUserIdAsync(CancellationToken cancellationToken)
    {
        var userId = currentUser.Id;
        if (string.IsNullOrWhiteSpace(userId)) throw new UnauthorizedAccessException("Sign in to continue.");
        var isActive = await db.Users.AsNoTracking().AnyAsync(user => user.Id == userId && user.IsActive, cancellationToken);
        if (!isActive) throw new UnauthorizedAccessException("This account is inactive.");
        return userId;
    }

    private static string MakeExcerpt(string body) => body.Length > 180 ? body[..180] + "…" : body;
}
