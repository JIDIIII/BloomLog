using BloomLog.Web.Data;
using BloomLog.Web.Domain;

using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

namespace BloomLog.Web.Services;

public static class DemoDataSeeder
{
    public static async Task SeedAsync(IServiceProvider services, CancellationToken cancellationToken = default)
    {
        using var scope = services.CreateScope();
        var db = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();
        var users = scope.ServiceProvider.GetRequiredService<UserManager<ApplicationUser>>();
        var configuration = scope.ServiceProvider.GetRequiredService<IConfiguration>();
        var password = configuration["Demo:Password"];
        if (string.IsNullOrWhiteSpace(password))
            throw new InvalidOperationException("Set Demo:Password in Development User Secrets before seeding fictional accounts.");

        await db.Database.MigrateAsync(cancellationToken);
        var alice = await FindOrCreateAsync(users, "alice", "Alice Green", password);
        var bob = await FindOrCreateAsync(users, "bob", "Bobby Fern", password);
        if (!await db.JournalEntries.AnyAsync(cancellationToken))
        {
            var now = DateTimeOffset.UtcNow;
            db.JournalEntries.AddRange(
                JournalEntry.Create(alice.Id, "A softer start to the week", "I took ten quiet minutes before class to plan one kind thing for myself each day.", JournalCategory.Personal, EntryVisibility.Private, now.AddDays(-3)),
                JournalEntry.Create(alice.Id, "My Reading Notes", "A quiet afternoon with a book and a cup of tea. I want to remember how the last chapter made me feel.", JournalCategory.Book, EntryVisibility.Private, now.AddDays(-2)),
                JournalEntry.Create(alice.Id, "Weekend Movie", "We watched a gentle story together, then walked home under the first cool evening of the season.", JournalCategory.Movie, EntryVisibility.Public, now.AddDays(-1)),
                JournalEntry.Create(alice.Id, "One more level", "Finally solved the lighthouse puzzle after taking a break and coming back with fresh eyes.", JournalCategory.Game, EntryVisibility.Public, now.AddHours(-18)),
                JournalEntry.Create(alice.Id, "Watercolor practice", "Loose green washes looked better when I let the paper dry between layers. I want to try the same leaves again next weekend.", JournalCategory.Hobby, EntryVisibility.Private, now.AddHours(-12)),
                JournalEntry.Create(alice.Id, "A little gallery visit", "The student exhibition reminded me how much a small detail can change the mood of a whole piece.", JournalCategory.Other, EntryVisibility.Public, now.AddHours(-6)),
                JournalEntry.Create(bob.Id, "A small Sunday walk", "Noticed the light changing through the trees on the way to the market.", JournalCategory.Personal, EntryVisibility.Public, now.AddHours(-5)),
                JournalEntry.Create(bob.Id, "A chapter worth sharing", "The main character's patience made me think about slowing down when a project gets difficult.", JournalCategory.Book, EntryVisibility.Public, now.AddHours(-3)),
                JournalEntry.Create(bob.Id, "Evening sketchbook", "Drew the old greenhouse from memory and added a few plants that probably are not there.", JournalCategory.Hobby, EntryVisibility.Private, now.AddHours(-1)));
            await db.SaveChangesAsync(cancellationToken);
        }
    }

    private static async Task<ApplicationUser> FindOrCreateAsync(UserManager<ApplicationUser> users, string handle, string displayName, string password)
    {
        var existing = await users.FindByNameAsync(handle);
        if (existing is not null) return existing;
        var user = new ApplicationUser { UserName = handle, DisplayName = displayName, IsActive = true, CreatedAt = DateTimeOffset.UtcNow };
        var result = await users.CreateAsync(user, password);
        if (!result.Succeeded) throw new InvalidOperationException("Demo account setup failed: " + string.Join("; ", result.Errors.Select(error => error.Code)));
        return user;
    }
}
