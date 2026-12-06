namespace Tark.Domain.Entities.Workflow;

public sealed class State : Entity
{
    public Guid ProjectId { get; private set; }

    public string Name { get; private set; }

    public string? Description { get; private set; }

    public string Color { get; private set; }

    public string Slug { get; private set; }

    public double Sequence { get; private set; }

    public StateGroup Group { get; private set; }

    public bool IsTriage { get; private set; }

    public bool IsDefault { get; private set; }

    private State()
    {
        Name = string.Empty;
        Color = string.Empty;
        Slug = string.Empty;
    }

    public State(
        Guid projectId,
        string name,
        string slug,
        string color,
        double sequence,
        StateGroup group,
        bool isTriage = false,
        bool isDefault = false)
    {
        ArgumentOutOfRangeException.ThrowIfEqual(
            projectId, Guid.Empty);

        ProjectId = projectId;
        Name = NormalizeName(name);
        Slug = NormalizeSlug(slug);
        Color = NormalizeColor(color);
        Sequence = sequence;
        Group = group;
        IsTriage = isTriage;
        IsDefault = isDefault;
    }

    public void Rename(string name)
    {
        Name = NormalizeName(name);
    }

    public void UpdateDescription(string? description)
    {
        Description = description;
    }

    public void SetColor(string color)
    {
        Color = NormalizeColor(color);
    }

    public void SetSequence(double sequence)
    {
        Sequence = sequence;
    }

    public void SetGroup(StateGroup group)
    {
        Group = group;
    }

    public void SetTriage(bool isTriage)
    {
        IsTriage = isTriage;
    }

    public void SetDefault(bool isDefault)
    {
        IsDefault = isDefault;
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

    private static string NormalizeColor(string color)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(color);
        return color.Trim();
    }
}
