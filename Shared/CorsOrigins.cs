namespace App.Shared;

/** Con FrontUrl solo ese origen; sin él (desarrollo), cualquier puerto de localhost. */
public static class CorsOrigins
{
    public static bool IsAllowed(string origin, string? frontUrl) =>
        string.IsNullOrWhiteSpace(frontUrl)
            ? Uri.TryCreate(origin, UriKind.Absolute, out var uri) && uri.IsLoopback
            : string.Equals(origin, frontUrl.TrimEnd('/'), StringComparison.OrdinalIgnoreCase);
}
