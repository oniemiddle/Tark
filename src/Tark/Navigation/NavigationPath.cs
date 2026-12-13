namespace Tark.Navigation;

public readonly record struct NavigationPath(string? SidebarPart, string PagePart)
{
    public static NavigationPath Empty => new(null, string.Empty);
    public string FullPath => SidebarPart is null ? PagePart :
        PagePart.Length == 0 ? SidebarPart : $"{SidebarPart}/{PagePart}";

    public static string Normalize(string? path) => string.IsNullOrWhiteSpace(path)
        ? string.Empty
        : string.Join('/', path.Split('/', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries));

    public static NavigationPath Parse(string path, IReadOnlySet<string> keys)
    {
        for (var candidate = path; candidate.Length > 0;)
        {
            if (keys.Contains(candidate))
                return new(candidate, path.Length == candidate.Length ? "" : path[(candidate.Length + 1)..]);
            int slash = candidate.LastIndexOf('/');
            if (slash < 0) break;
            candidate = candidate[..slash];
        }
        return new(null, path);
    }
}
