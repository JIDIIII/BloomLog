using BloomLog.Web.Domain;

using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;

namespace BloomLog.Web.Data;

public sealed class ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
    : IdentityDbContext<ApplicationUser>(options)
{
    public DbSet<JournalEntry> JournalEntries => Set<JournalEntry>();

    protected override void OnModelCreating(ModelBuilder builder)
    {
        base.OnModelCreating(builder);

        builder.Entity<ApplicationUser>(entity =>
        {
            entity.Property(user => user.DisplayName).HasMaxLength(60);
            entity.Property(user => user.IsActive).HasDefaultValue(true);
            entity.Property(user => user.CreatedAt).HasColumnType("timestamp with time zone");
        });

        builder.Entity<JournalEntry>(entity =>
        {
            entity.ToTable(table =>
            {
                table.HasCheckConstraint("CK_JournalEntries_Category", "\"Category\" IN ('PERSONAL', 'MOVIE', 'BOOK', 'GAME', 'HOBBY', 'OTHER')");
                table.HasCheckConstraint("CK_JournalEntries_Visibility", "\"Visibility\" IN ('PRIVATE', 'PUBLIC')");
                table.HasCheckConstraint("CK_JournalEntries_Publication", "(\"Visibility\" = 'PUBLIC' AND \"PublishedAt\" IS NOT NULL) OR (\"Visibility\" = 'PRIVATE' AND \"PublishedAt\" IS NULL)");
            });
            entity.HasKey(entry => entry.Id);
            entity.Property(entry => entry.Id).ValueGeneratedNever();
            entity.Property(entry => entry.AuthorId).IsRequired();
            entity.Property(entry => entry.Title).HasMaxLength(120).IsRequired();
            entity.Property(entry => entry.Body).IsRequired();
            entity.Property(entry => entry.Category).HasConversion(
                    category => category.ToString().ToUpperInvariant(),
                    value => Enum.Parse<JournalCategory>(value, ignoreCase: true))
                .HasMaxLength(16).IsRequired();
            entity.Property(entry => entry.Visibility).HasConversion(
                    visibility => visibility.ToString().ToUpperInvariant(),
                    value => Enum.Parse<EntryVisibility>(value, ignoreCase: true))
                .HasMaxLength(8).HasDefaultValue(EntryVisibility.Private).IsRequired();
            entity.Property(entry => entry.CreatedAt).HasColumnType("timestamp with time zone").IsRequired();
            entity.Property(entry => entry.UpdatedAt).HasColumnType("timestamp with time zone").IsRequired();
            entity.Property(entry => entry.PublishedAt).HasColumnType("timestamp with time zone");
            entity.Property(entry => entry.Version).IsConcurrencyToken().IsRequired();
            entity.HasOne(entry => entry.Author)
                .WithMany()
                .HasForeignKey(entry => entry.AuthorId)
                .OnDelete(DeleteBehavior.Cascade);
            entity.HasIndex(entry => new { entry.AuthorId, entry.CreatedAt, entry.Id })
                .HasDatabaseName("IX_JournalEntries_Author_Created_Id");
            entity.HasIndex(entry => new { entry.Visibility, entry.PublishedAt, entry.Id })
                .HasDatabaseName("IX_JournalEntries_Visibility_Published_Id");
            entity.HasIndex(entry => new { entry.AuthorId, entry.Visibility, entry.PublishedAt, entry.Id })
                .HasDatabaseName("IX_JournalEntries_Author_Visibility_Published_Id");
        });
    }
}
