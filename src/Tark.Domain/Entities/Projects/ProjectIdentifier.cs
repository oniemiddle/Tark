namespace Tark.Domain.Entities.Projects;

/// <summary>
/// Alias/redirect table for a project identifier. Project.Identifier remains
/// the canonical current value.
/// </summary>
public sealed class ProjectIdentifier : Entity
{
    public Guid ProjectId { get; private set; }

    public string Identifier { get; private set; }

    private ProjectIdentifier()
    {
        Identifier = string.Empty;
    }

    public ProjectIdentifier(Guid projectId, string identifier)
    {
        ArgumentOutOfRangeException.ThrowIfEqual(
            projectId, Guid.Empty);
        ArgumentException.ThrowIfNullOrWhiteSpace(identifier);

        ProjectId = projectId;
        Identifier = identifier.Trim().ToUpperInvariant();
    }
}
