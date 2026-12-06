namespace Tark.Domain.Entities.Planning;

public sealed class Cycle : Entity
{
    public Guid ProjectId { get; private set; }

    public string Name { get; private set; }

    public string? Description { get; private set; }

    public DateOnly? StartDate { get; private set; }

    public DateOnly? EndDate { get; private set; }

    public double SortOrder { get; private set; }

    private Cycle()
    {
        Name = string.Empty;
    }

    public Cycle(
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

    public void SetDates(DateOnly? startDate, DateOnly? endDate)
    {
        if (startDate.HasValue &&
            endDate.HasValue &&
            startDate > endDate)
        {
            throw new ArgumentException(
                "Cycle start date cannot be later than end date.");
        }

        StartDate = startDate;
        EndDate = endDate;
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
