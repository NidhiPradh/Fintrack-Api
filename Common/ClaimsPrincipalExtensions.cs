using System.Security.Claims;

namespace FinTrack.API.Common;

public static class ClaimsPrincipalExtensions
{
    /// <summary>The user id ALWAYS comes from the validated JWT, never from the request body.</summary>
    public static int GetUserId(this ClaimsPrincipal user)
    {
        var value = user.FindFirstValue("sub") ?? user.FindFirstValue(ClaimTypes.NameIdentifier);
        if (!int.TryParse(value, out var id))
            throw new UnauthorizedAppException("Invalid token.");
        return id;
    }
}
