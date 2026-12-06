namespace Tark.Domain.Entities.Projects;

public sealed class Project : Entity
{
    public Guid WorkspaceId { get; private set; }

    public string Name { get; private set; }

    public string? Description { get; private set; }

    public string Identifier { get; private set; }

    public string? Emoji { get; private set; }

    public string? CoverImage { get; private set; }

    public Guid? EstimateId { get; private set; }

    public Guid? DefaultStateId { get; private set; }

    public string? Timezone { get; private set; }

    public DateTimeOffset? ArchivedAt { get; private set; }

    public bool IsTimeTrackingEnabled { get; private set; }

    public bool IsIssueTypeEnabled { get; private set; }

    public bool IsArchived => ArchivedAt.HasValue;

    private Project()
    {
        Name = string.Empty;
        Identifier = string.Empty;
    }

    public Project(
        Guid workspaceId,
        string name,
        string identifier,
        string? description = null)
    {
        ArgumentOutOfRangeException.ThrowIfEqual(
            workspaceId, Guid.Empty);

        WorkspaceId = workspaceId;
        Name = NormalizeName(name);
        Identifier = NormalizeIdentifier(identifier);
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

    public void UpdateIdentifier(string identifier)
    {
        Identifier = NormalizeIdentifier(identifier);
    }

    public void UpdateAppearance(string? emoji, string? coverImage)
    {
        Emoji = emoji;
        CoverImage = coverImage;
    }

    public void SetEstimate(Guid? estimateId)
    {
        EnsureOptionalId(estimateId, nameof(estimateId));
        EstimateId = estimateId;
    }

    public void SetDefaultState(Guid? stateId)
    {
        EnsureOptionalId(stateId, nameof(stateId));
        DefaultStateId = stateId;
    }

    public void SetTimezone(string? timezone)
    {
        Timezone = timezone;
    }

    public void SetTimeTracking(bool enabled)
    {
        IsTimeTrackingEnabled = enabled;
    }

    public void SetIssueTypeEnabled(bool enabled)
    {
        IsIssueTypeEnabled = enabled;
    }

    public void Archive()
    {
        if (ArchivedAt.HasValue)
            throw new InvalidOperationException(
                "Project is already archived.");

        ArchivedAt = DateTimeOffset.UtcNow;
    }

    public void Unarchive()
    {
        if (!ArchivedAt.HasValue)
            throw new InvalidOperationException(
                "Project is not archived.");

        ArchivedAt = null;
    }

    private static string NormalizeName(string name)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(name);
        return name.Trim();
    }

    private static string NormalizeIdentifier(string identifier)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(identifier);

        var normalized = identifier.Trim().ToUpperInvariant();
        if (normalized.Length > 12)
            throw new ArgumentException(
                "Project identifier cannot exceed 12 characters.",
                nameof(identifier));

        if (normalized.Any(character =>
                !char.IsAsciiLetterOrDigit(character) &&
                character != '-'))
        {
            throw new ArgumentException(
                "Project identifier can only contain letters, digits and '-'.",
                nameof(identifier));
        }

        return normalized;
    }

    private static void EnsureOptionalId(Guid? id, string parameterName)
    {
        if (id.HasValue && id.Value == Guid.Empty)
            throw new ArgumentOutOfRangeException(parameterName);
    }
}
