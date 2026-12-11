using System.ComponentModel.DataAnnotations;

namespace App.Shared.Auth;

public sealed record LoginRequest(
    [Required(ErrorMessage = "Ingresa tu correo.")] string Email,
    [Required(ErrorMessage = "Ingresa tu contraseña.")] string Password);
