namespace Tark.Domain.Entities.Workflow;

public sealed class IssueType : Entity
{
    public Guid ProjectId { get; private set; }

    public string Name { get; private set; }

    public string? Description { get; private set; }

    public string? LogoPropsJson { get; private set; }

    public bool IsActive { get; private set; }

    private IssueType()
    {
        Name = string.Empty;
    }

    public IssueType(
        Guid projectId,
        string name,
        string? description = null)
    {
        ArgumentOutOfRangeException.ThrowIfEqual(
            projectId, Guid.Empty);

        ProjectId = projectId;
        Name = NormalizeName(name);
        Description = description;
        IsActive = true;
    }

    public void Rename(string name)
    {
        Name = NormalizeName(name);
    }

    public void UpdateDescription(string? description)
    {
        Description = description;
    }

    public void UpdateLogoProps(string? logoPropsJson)
    {
        LogoPropsJson = logoPropsJson;
    }

    public void SetActive(bool isActive)
    {
        IsActive = isActive;
    }

    private static string NormalizeName(string name)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(name);
        return name.Trim();
    }
}
