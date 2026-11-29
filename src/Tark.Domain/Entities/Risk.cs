namespace Tark.Domain.Entities;

public sealed class Risk
{
    public Guid Id { get; private set; }

    public Guid ProjectId { get; private set; }

    public string Title { get; private set; }

    public string? Description { get; private set; }

    public DateTimeOffset CreatedAt { get; private set; }

    private Risk()
    {
        Title = string.Empty;
    }

    public Risk(
        Guid projectId,
        string title,
        string? description = null)
    {
        ArgumentOutOfRangeException.ThrowIfEqual(
            projectId, Guid.Empty);

        Id = Guid.CreateVersion7();
        ProjectId = projectId;
        Title = NormalizeTitle(title);
        Description = description;
        CreatedAt = DateTimeOffset.UtcNow;
    }

    public void Rename(string title)
    {
        Title = NormalizeTitle(title);
    }

    public void UpdateDescription(string? description)
    {
        Description = description;
    }

    private static string NormalizeTitle(string title)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(title);
        return title.Trim();
    }
}
