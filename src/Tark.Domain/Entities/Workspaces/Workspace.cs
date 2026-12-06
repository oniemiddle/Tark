namespace Tark.Domain.Entities.Workspaces;

public sealed class Workspace : Entity
{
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
        return name.Trim();
    }

    private static string NormalizeSlug(string slug)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(slug);
        return slug.Trim().ToLowerInvariant().Replace(' ', '-');
    }
}
