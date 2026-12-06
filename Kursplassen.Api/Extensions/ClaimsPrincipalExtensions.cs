using System.Security.Claims;

namespace Kursplassen.Api.Extensions;

public static class ClaimsPrincipalExtensions
{
    public static Guid? TryGetUserId(this ClaimsPrincipal user)
    {
        var value = user.FindFirstValue(ClaimTypes.NameIdentifier);
        return Guid.TryParse(value, out var userId) ? userId : null;
    }

    public static Guid GetUserId(this ClaimsPrincipal user)
    {
        return user.TryGetUserId()
               ?? throw new InvalidOperationException("Authenticated user has now vaild user id.");
    }
}