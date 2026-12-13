namespace Tark.Domain.Entities.Workspaces;

public sealed class Workspace : Entity
{
    public const int MaxNameLength = 200;
    public const int MaxSlugLength = 100;

    public string Name { get; private set; }

    public string Slug { get; private set; }

    public string? Logo { get; private set; }

    public string? Timezone { get; private set; }

    private Workspace()
    {
        Name = string.Empty;
        Slug = string.Empty;
    }

    public Workspace(
        string name,
        string slug,
        string? logo = null,
        string? timezone = null)
    {
        Name = NormalizeName(name);
        Slug = NormalizeSlug(slug);
        Logo = logo;
        Timezone = timezone;
    }

    public void Rename(string name)
    {
        Name = NormalizeName(name);
    }

    public void UpdateSlug(string slug)
    {
        Slug = NormalizeSlug(slug);
    }

    public void UpdateBranding(string? logo, string? timezone)
    {
        Logo = logo;
        Timezone = timezone;
    }

    private static string NormalizeName(string name)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(name);
        name = name.Trim();
        if (name.Length > MaxNameLength)
            throw new ArgumentOutOfRangeException(nameof(name), $"Workspace names cannot exceed {MaxNameLength} characters.");
        return name;
    }

    public static string NormalizeSlug(string slug)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(slug);
        slug = slug.Trim().ToLowerInvariant().Replace(' ', '-');
        if (slug.Length > MaxSlugLength)
            throw new ArgumentOutOfRangeException(nameof(slug), $"Workspace slugs cannot exceed {MaxSlugLength} characters.");
        return slug;
    }
}
