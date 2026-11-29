namespace Tark.Domain.Entities;

public sealed class Phase
{
    public Guid Id { get; private set; }

    public Guid MilestoneId { get; private set; }

    public string Name { get; private set; }

    public string? Description { get; private set; }

    public TimeSpan? PlannedEffort { get; private set; }

    public bool IsSystemGenerated { get; private set; }

    public DateTimeOffset CreatedAt { get; private set; }

    private Phase()
    {
        Name = string.Empty;
    }

    public Phase(
        string name,
        Guid milestoneId,
        string? description = null)
    {
        ArgumentOutOfRangeException.ThrowIfEqual(
            milestoneId, Guid.Empty);

        Id = Guid.CreateVersion7();
        MilestoneId = milestoneId;
        Name = NormalizeName(name);
        Description = description;
        CreatedAt = DateTimeOffset.UtcNow;
    }

    public static Phase CreateSystemDefault(Guid milestoneId)
    {
        var phase = new Phase("General", milestoneId)
        {
            IsSystemGenerated = true
        };
        return phase;
    }

    public void Rename(string name)
    {
        Name = NormalizeName(name);
    }

    public void UpdateDescription(string? description)
    {
        Description = description;
    }

    public void SetPlannedEffort(TimeSpan? effort)
    {
        if (effort < TimeSpan.Zero)
            throw new ArgumentOutOfRangeException(nameof(effort));

        PlannedEffort = effort;
    }

    public void AssignToMilestone(Guid milestoneId)
    {
        ArgumentOutOfRangeException.ThrowIfEqual(
            milestoneId, Guid.Empty);

        MilestoneId = milestoneId;
    }

    private static string NormalizeName(string name)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(name);
        return name.Trim();
    }
}
