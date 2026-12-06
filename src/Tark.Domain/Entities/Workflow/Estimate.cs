namespace Tark.Domain.Entities.Workflow;

public sealed class Estimate : Entity
{
    public Guid ProjectId { get; private set; }

    public string Name { get; private set; }

    public string? Description { get; private set; }

    public EstimateType Type { get; private set; }

    public DateTimeOffset? LastUsedAt { get; private set; }

    private Estimate()
    {
        Name = string.Empty;
    }

    public Estimate(
        Guid projectId,
        string name,
        EstimateType type,
        string? description = null)
    {
        ArgumentOutOfRangeException.ThrowIfEqual(
            projectId, Guid.Empty);

        ProjectId = projectId;
        Name = NormalizeName(name);
        Type = type;
        Description = description;
    }

    public void Rename(string name)
    {
        Name = NormalizeName(name);
    }

    public void UpdateDescription(string? description)
    {
        Description = description;
    }

    public void SetType(EstimateType type)
    {
        Type = type;
    }

    public void MarkUsed(DateTimeOffset usedAt)
    {
        LastUsedAt = usedAt;
    }

    private static string NormalizeName(string name)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(name);
        return name.Trim();
    }
}
