namespace Tark.Domain.Entities.Planning;

public sealed class Module : Entity
{
    public Guid ProjectId { get; private set; }

    public string Name { get; private set; }

    public string? Description { get; private set; }

    public DateOnly? StartDate { get; private set; }

    public DateOnly? TargetDate { get; private set; }

    public ModuleStatus Status { get; private set; }

    public double SortOrder { get; private set; }

    private Module()
    {
        Name = string.Empty;
    }

    public Module(
        Guid projectId,
        string name,
        string? description = null)
    {
        ArgumentOutOfRangeException.ThrowIfEqual(
            projectId, Guid.Empty);

        ProjectId = projectId;
        Name = NormalizeName(name);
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

    public void SetDates(DateOnly? startDate, DateOnly? targetDate)
    {
        if (startDate.HasValue &&
            targetDate.HasValue &&
            startDate > targetDate)
        {
            throw new ArgumentException(
                "Module start date cannot be later than target date.");
        }

        StartDate = startDate;
        TargetDate = targetDate;
    }

    public void SetStatus(ModuleStatus status)
    {
        Status = status;
    }

    public void SetSortOrder(double sortOrder)
    {
        SortOrder = sortOrder;
    }

    private static string NormalizeName(string name)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(name);
        return name.Trim();
    }
}
