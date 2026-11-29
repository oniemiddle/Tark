namespace Tark.Domain.Entities;

public sealed class Project(
    string name,
    string? description = null)
{
    public Guid Id { get; set; } = Guid.CreateVersion7();

    public string Name { get; set; } = NormalizeName(name);

    public string? Description { get; set; } = description;

    public DateTimeOffset? Deadline { get; set; }

    public TimeSpan? PlannedEffort { get; set; }

    public bool IsCompleted { get; set; }

    public DateTimeOffset CreatedAt { get; set; } = DateTimeOffset.UtcNow;

    public DateTimeOffset? CompletedAt { get; set; }

    public void Rename(string name)
    {
        EnsureNotCompleted();
        Name = NormalizeName(name);
    }

    public void UpdateDescription(string? description)
    {
        EnsureNotCompleted();
        Description = description;
    }

    public void SetDeadline(DateTimeOffset? deadline)
    {
        EnsureNotCompleted();
        Deadline = deadline;
    }

    public void SetPlannedEffort(TimeSpan? effort)
    {
        EnsureNotCompleted();

        if (effort < TimeSpan.Zero)
            throw new ArgumentOutOfRangeException(nameof(effort));

        PlannedEffort = effort;
    }

    public void Complete()
    {
        if (IsCompleted)
            throw new InvalidOperationException(
                "Project is already completed.");

        IsCompleted = true;
        CompletedAt = DateTimeOffset.UtcNow;
    }

    public void Reopen()
    {
        if (!IsCompleted)
            throw new InvalidOperationException(
                "Project is not completed.");

        IsCompleted = false;
        CompletedAt = null;
    }

    private void EnsureNotCompleted()
    {
        if (IsCompleted)
            throw new InvalidOperationException(
                "Completed projects cannot be modified.");
    }

    private static string NormalizeName(string name)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(name);
        return name.Trim();
    }
}
