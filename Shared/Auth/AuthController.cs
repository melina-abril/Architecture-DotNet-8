using App.Shared.Security;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace App.Shared.Auth;

[ApiController]
[Route("api/auth")]
public sealed class AuthController(AuthService auth, SessionTokens tokens) : ControllerBase
{
    [AllowAnonymous]
    [HttpPost("login")]
    public async Task<SessionUserResponse> Login(LoginRequest request)
    {
        var user = await auth.AuthenticateAsync(request);
        Response.Cookies.Append(tokens.CookieName, tokens.Issue(user), tokens.CookieOptions(tokens.Duration));
        return user;
    }

    [AllowAnonymous]
    [HttpPost("logout")]
    public IActionResult Logout()
    {
        Response.Cookies.Append(tokens.CookieName, string.Empty, tokens.CookieOptions(TimeSpan.Zero));
        return NoContent();
    }

    [HttpGet("me")]
    public SessionUserResponse Me()
    {
        var user = User.ToCurrentUser();
        return new SessionUserResponse(user.Id, user.Name, user.Email, user.Role);
    }
}
