using BloomLog.Web.Data;

using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

namespace BloomLog.Web.Services;

public sealed class ProfileService(ApplicationDbContext db, ICurrentUser currentUser, UserManager<ApplicationUser> users)
{
    public async Task<(string Handle, string DisplayName)> GetAsync(CancellationToken cancellationToken = default)
    {
        var id = currentUser.Id ?? throw new UnauthorizedAccessException();
        var profile = await db.Users.AsNoTracking().Where(user => user.Id == id && user.IsActive)
            .Select(user => new { user.UserName, user.DisplayName }).SingleOrDefaultAsync(cancellationToken);
        if (profile?.UserName is null) throw new UnauthorizedAccessException();
        return (profile.UserName, profile.DisplayName ?? profile.UserName);
    }

    public async Task<bool> UpdateDisplayNameAsync(string? displayName, CancellationToken cancellationToken = default)
    {
        var id = currentUser.Id ?? throw new UnauthorizedAccessException();
        var normalized = string.IsNullOrWhiteSpace(displayName) ? null : displayName.Trim();
        if (normalized?.Length > 60) return false;
        var user = await users.FindByIdAsync(id);
        if (user is null || !user.IsActive) throw new UnauthorizedAccessException();
        user.DisplayName = normalized;
        var result = await users.UpdateAsync(user);
        return result.Succeeded;
    }
}
