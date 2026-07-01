using System.Security.Claims;

namespace ReviewPortalApi.Extension;

public static class ClaimsPrincipalExtensions
{
    public static bool TryGetUserId(this ClaimsPrincipal principal, out int userId)
    {
        userId = 0;
        var value = principal.FindFirstValue(ClaimTypes.NameIdentifier);
        return !string.IsNullOrEmpty(value) && int.TryParse(value, out userId);
    }
}
