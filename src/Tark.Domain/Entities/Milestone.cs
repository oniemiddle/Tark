namespace Tark.Domain.Entities;

public sealed class Milestone
{
    public Guid Id { get; private set; }

    public Guid ProjectId { get; private set; }

    public string Name { get; private set; }

    public string? Description { get; private set; }

    public DateTimeOffset? Deadline { get; private set; }

    public bool IsSystemGenerated { get; private set; }

    public DateTimeOffset CreatedAt { get; private set; }

    private Milestone()
    {
        Name = string.Empty;
    }

    public Milestone(
        Guid projectId,
        string name,
        string? description = null)
    {
        ArgumentOutOfRangeException.ThrowIfEqual(
            projectId, Guid.Empty);

        Id = Guid.CreateVersion7();
        ProjectId = projectId;
        Name = NormalizeName(name);
        Description = description;
        CreatedAt = DateTimeOffset.UtcNow;
    }

    public static Milestone CreateSystemDefault(Guid projectId)
    {
        var milestone = new Milestone(projectId, "General")
        {
            IsSystemGenerated = true
        };
        return milestone;
    }

    public void Rename(string name)
    {
        Name = NormalizeName(name);
    }

    public void UpdateDescription(string? description)
    {
        Description = description;
    }

    public void SetDeadline(DateTimeOffset? deadline)
    {
        Deadline = deadline;
    }

    private static string NormalizeName(string name)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(name);
        return name.Trim();
    }
}
