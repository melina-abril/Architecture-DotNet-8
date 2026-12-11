using System.Security.Claims;
using System.Security.Cryptography;
using System.Text;
using App.Shared.Auth;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Authorization;
using Microsoft.IdentityModel.JsonWebTokens;
using Microsoft.IdentityModel.Tokens;

namespace App.Shared.Security;

/** Emite el JWT de sesión que viaja en la cookie HttpOnly. */
public sealed class SessionTokens(string cookieName, SymmetricSecurityKey key, TimeSpan duration, bool secure, TimeProvider clock)
{
    public string CookieName => cookieName;
    public TimeSpan Duration => duration;

    public string Issue(SessionUserResponse user)
    {
        var now = clock.GetUtcNow().UtcDateTime;
        return new JsonWebTokenHandler().CreateToken(new SecurityTokenDescriptor
        {
            Subject = new ClaimsIdentity([
                new Claim("sub", user.Id), new Claim("name", user.Name), new Claim("email", user.Email), new Claim("role", user.Role),
            ]),
            IssuedAt = now,
            NotBefore = now,
            Expires = now.Add(duration),
            SigningCredentials = new SigningCredentials(key, SecurityAlgorithms.HmacSha256),
        });
    }

    public CookieOptions CookieOptions(TimeSpan maxAge) =>
        new() { HttpOnly = true, Secure = secure, SameSite = SameSiteMode.Lax, Path = "/", MaxAge = maxAge };
}

public static class SessionSetup
{
    /** Todo pide sesión salvo lo marcado con [AllowAnonymous]. */
    public static IServiceCollection AddSession(this IServiceCollection services, IConfiguration configuration)
    {
        var cookieName = configuration["Security:SessionCookie"] ?? "app_session";
        var secure = configuration.GetValue("Security:CookieSecure", false);
        var secret = configuration["Security:JwtSecret"] is { Length: > 0 } configured ? configured : Environment.GetEnvironmentVariable("JWT_SECRET");

        // Sin secreto fijo: al azar en desarrollo; en producción (CookieSecure) es obligatorio.
        if (string.IsNullOrEmpty(secret) && secure) throw new InvalidOperationException("Falta JWT_SECRET (al menos 32 bytes).");
        var bytes = string.IsNullOrEmpty(secret) ? RandomNumberGenerator.GetBytes(32) : Encoding.UTF8.GetBytes(secret);
        if (bytes.Length < 32) throw new InvalidOperationException("JWT_SECRET necesita al menos 32 bytes.");
        var key = new SymmetricSecurityKey(bytes);

        services.AddSingleton(provider => new SessionTokens(
            cookieName, key, TimeSpan.FromHours(configuration.GetValue("Security:SessionHours", 8)), secure, provider.GetRequiredService<TimeProvider>()));
        services.AddScoped<AuthService>();

        services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme).AddJwtBearer(options =>
        {
            options.MapInboundClaims = false;
            options.TokenValidationParameters = new TokenValidationParameters
            {
                IssuerSigningKey = key,
                ValidateIssuer = false,
                ValidateAudience = false,
                NameClaimType = "name",
                RoleClaimType = "role",
            };
            options.Events = new JwtBearerEvents
            {
                OnMessageReceived = context =>
                {
                    context.Token = context.Request.Cookies[cookieName];
                    return Task.CompletedTask;
                },
            };
        });
        services.AddAuthorizationBuilder().SetFallbackPolicy(new AuthorizationPolicyBuilder().RequireAuthenticatedUser().Build());
        return services;
    }
}
