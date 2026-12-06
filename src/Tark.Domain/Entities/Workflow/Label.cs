namespace Tark.Domain.Entities.Workflow;

public sealed class Label : Entity
{
    public Guid WorkspaceId { get; private set; }

    public Guid? ProjectId { get; private set; }

    public Guid? ParentId { get; private set; }

    public string Name { get; private set; }

    public string? Description { get; private set; }

    public string Color { get; private set; }

    public double SortOrder { get; private set; }

    private Label()
    {
        Name = string.Empty;
        Color = string.Empty;
    }

    public Label(
        Guid workspaceId,
        string name,
        string color,
        Guid? projectId = null,
        Guid? parentId = null,
        double sortOrder = 0)
    {
        ArgumentOutOfRangeException.ThrowIfEqual(
            workspaceId, Guid.Empty);

        WorkspaceId = workspaceId;
        Name = NormalizeName(name);
        Color = NormalizeColor(color);
        ProjectId = projectId;
        ParentId = parentId;
        SortOrder = sortOrder;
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

    public void SetSortOrder(double sortOrder)
    {
        SortOrder = sortOrder;
    }

    public void SetParent(Guid? parentId)
    {
        ParentId = parentId;
    }

    private static string NormalizeName(string name)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(name);
        return name.Trim();
    }

    private static string NormalizeColor(string color)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(color);
        return color.Trim();
    }
}
