using BloomLog.Web.Data;

using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;

namespace Microsoft.AspNetCore.Routing;

internal static class IdentityComponentsEndpointRouteBuilderExtensions
{
    public static IEndpointConventionBuilder MapAdditionalIdentityEndpoints(this IEndpointRouteBuilder endpoints) =>
        endpoints.MapPost("/Account/Logout", async (SignInManager<ApplicationUser> signInManager, [FromForm] string returnUrl) =>
        {
            _ = returnUrl;
            await signInManager.SignOutAsync();
            return TypedResults.LocalRedirect("~/");
        }).RequireAuthorization();
}
