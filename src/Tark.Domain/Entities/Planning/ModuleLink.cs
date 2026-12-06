namespace Tark.Domain.Entities.Planning;

public sealed class ModuleLink : Entity
{
    public Guid ModuleId { get; private set; }

    public string Title { get; private set; }

    public string Url { get; private set; }

    private ModuleLink()
    {
        Title = string.Empty;
        Url = string.Empty;
    }

    public ModuleLink(Guid moduleId, string title, string url)
    {
        ArgumentOutOfRangeException.ThrowIfEqual(moduleId, Guid.Empty);
        ArgumentException.ThrowIfNullOrWhiteSpace(title);
        ArgumentException.ThrowIfNullOrWhiteSpace(url);

        ModuleId = moduleId;
        Title = title.Trim();
        Url = url.Trim();
    }

    public void Update(string title, string url)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(title);
        ArgumentException.ThrowIfNullOrWhiteSpace(url);

        Title = title.Trim();
        Url = url.Trim();
    }
}
