namespace Tark.Domain.Entities.WorkItems;

public sealed class IssueVersion : Entity
{
    public Guid IssueId { get; private set; }

    public int Version { get; private set; }

    public string Name { get; private set; }

    public string? DescriptionJson { get; private set; }

    public string? PropertiesJson { get; private set; }

    private IssueVersion()
    {
        Name = string.Empty;
    }

    public IssueVersion(
        Guid issueId,
        int version,
        string name,
        string? descriptionJson = null,
        string? propertiesJson = null)
    {
        ArgumentOutOfRangeException.ThrowIfEqual(issueId, Guid.Empty);
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(version);
        ArgumentException.ThrowIfNullOrWhiteSpace(name);

        IssueId = issueId;
        Version = version;
        Name = name.Trim();
        DescriptionJson = descriptionJson;
        PropertiesJson = propertiesJson;
    }
}
