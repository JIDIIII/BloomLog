using System.Security.Claims;

namespace BloomLog.Web.Services;

public interface ICurrentUser
{
    string? Id { get; }
}

public sealed class CurrentUser(IHttpContextAccessor accessor) : ICurrentUser
{
    public string? Id => accessor.HttpContext?.User.FindFirstValue(ClaimTypes.NameIdentifier);
}
