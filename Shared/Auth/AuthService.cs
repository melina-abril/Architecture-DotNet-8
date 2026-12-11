using App.Shared.Errors;
using App.Shared.Persistence;
using Microsoft.EntityFrameworkCore;

namespace App.Shared.Auth;

/** Valida credenciales contra la tabla users. */
public sealed class AuthService(AppDbContext db)
{
    public async Task<SessionUserResponse> AuthenticateAsync(LoginRequest request)
    {
        var email = request.Email.Trim().ToLowerInvariant();
        var user = await db.Users.AsNoTracking().FirstOrDefaultAsync(candidate => candidate.Email.ToLower() == email && candidate.Active);

        // Mismo mensaje exista o no el correo.
        if (user is null || !BCrypt.Net.BCrypt.Verify(request.Password, user.PasswordHash))
        {
            throw new UnauthorizedException("INVALID_CREDENTIALS", "El correo o la contraseña no son correctos.");
        }

        return new SessionUserResponse(user.Id, user.Name, user.Email, user.Role);
    }
}
