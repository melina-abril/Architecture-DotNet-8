namespace App.Shared.Auth;

public sealed record SessionUserResponse(string Id, string Name, string Email, string Role);
