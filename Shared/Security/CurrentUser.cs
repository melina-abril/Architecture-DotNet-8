using System.Security.Claims;

namespace App.Shared.Security;

/** Usuario de la sesión: en un controller, User.ToCurrentUser(). */
public sealed record CurrentUser(string Id, string Name, string Email, string Role);

public static class CurrentUserExtensions
{
    public static CurrentUser ToCurrentUser(this ClaimsPrincipal principal) => new(
        principal.FindFirstValue("sub") ?? string.Empty,
        principal.FindFirstValue("name") ?? string.Empty,
        principal.FindFirstValue("email") ?? string.Empty,
        principal.FindFirstValue("role") ?? string.Empty);
}
