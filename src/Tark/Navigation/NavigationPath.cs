using System.Diagnostics.CodeAnalysis;

namespace Tark.Navigation;

public sealed class NavigationPath
{
    public static NavigationPath Empty { get; } = new([]);

    private NavigationPath(string[] segments)
    {
        Segments = Array.AsReadOnly(segments);
        FullPath = string.Join('/', segments);
    }

    public string FullPath { get; }
    public IReadOnlyList<string> Segments { get; }

    public static bool TryParse(string? path, [NotNullWhen(true)] out NavigationPath? result)
    {
        var parts = path?.Split('/', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries);
        result = parts is { Length: > 0 } ? new NavigationPath(parts) : null;
        return result is not null;
    }

    // Page registrations and sidebar entries can match different ancestors of the same path.
    internal IEnumerable<string> Prefixes()
    {
        for (var prefix = FullPath; prefix.Length > 0;)
        {
            yield return prefix;
            var separator = prefix.LastIndexOf('/');
            if (separator < 0)
                yield break;
            prefix = prefix[..separator];
        }
    }

    internal string RelativeTo(string? prefix) => prefix switch
    {
        null => FullPath,
        _ when prefix.Length == FullPath.Length => string.Empty,
        _ => FullPath[(prefix.Length + 1)..]
    };
}
