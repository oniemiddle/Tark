namespace Tark.Domain.Entities;

public sealed class TaskItem
{
    private readonly List<SubTask> _subTasks = [];

    private readonly HashSet<Guid> _predecessorIds = [];

    public Guid Id { get; private set; }

    public Guid PhaseId { get; private set; }

    public string Name { get; private set; }

    public string? Description { get; private set; }

    public DateTimeOffset? PlannedStart { get; private set; }

    public DateTimeOffset? PlannedEnd { get; private set; }

    public DateTimeOffset? ActualStart { get; private set; }

    public DateTimeOffset? ActualCompletion { get; private set; }

    public IReadOnlyCollection<Guid> PredecessorIds =>
        _predecessorIds;

    public int SubTaskCount => _subTasks.Count;

    public int CompletedSubTaskCount =>
        _subTasks.Count(x => x.IsCompleted);

    public DateTimeOffset CreatedAt { get; private set; }

    private TaskItem()
    {
        Name = string.Empty;
    }

    public TaskItem(
        Guid phaseId,
        string name,
        string? description = null)
    {
        ArgumentOutOfRangeException.ThrowIfEqual(
            phaseId, Guid.Empty);

        Id = Guid.CreateVersion7();
        PhaseId = phaseId;
        Name = NormalizeName(name);
        Description = description;
        CreatedAt = DateTimeOffset.UtcNow;
    }

    public void Rename(string name)
    {
        Name = NormalizeName(name);
    }

    public void UpdateDescription(string? description)
    {
        Description = description;
    }

    public void SetPlannedPeriod(
        DateTimeOffset? start,
        DateTimeOffset? end)
    {
        if (start.HasValue &&
            end.HasValue &&
            start > end)
        {
            throw new ArgumentException(
                "Planned start cannot be later than planned end.");
        }

        PlannedStart = start;
        PlannedEnd = end;
    }

    public void Start()
    {
        if (ActualStart.HasValue)
            throw new InvalidOperationException(
                "Task has already started.");

        if (ActualCompletion.HasValue)
            throw new InvalidOperationException(
                "Completed task cannot be started.");

        ActualStart = DateTimeOffset.UtcNow;
    }

    public void Complete()
    {
        if (!ActualStart.HasValue)
            throw new InvalidOperationException(
                "Task must be started before completion.");

        if (ActualCompletion.HasValue)
            throw new InvalidOperationException(
                "Task is already completed.");

        ActualCompletion = DateTimeOffset.UtcNow;
    }

    public void Reopen()
    {
        if (!ActualCompletion.HasValue)
            throw new InvalidOperationException(
                "Task is not completed.");

        ActualCompletion = null;
    }

    // Finish-to-Start dependency.
    public void AddPredecessor(TaskItem predecessor)
    {
        ArgumentNullException.ThrowIfNull(predecessor);

        if (predecessor.Id == Id)
            throw new InvalidOperationException(
                "A task cannot depend on itself.");

        if (predecessor.PhaseId != PhaseId)
            throw new InvalidOperationException(
                "Task dependencies must belong to the same project.");

        _predecessorIds.Add(predecessor.Id);
    }

    public void RemovePredecessor(Guid predecessorId)
    {
        _predecessorIds.Remove(predecessorId);
    }

    // Private SubTask management.

    public Guid AddSubTask(string name)
    {
        var subTask = new SubTask(name);

        _subTasks.Add(subTask);

        return subTask.Id;
    }

    public void CompleteSubTask(Guid subTaskId)
    {
        var subTask = FindSubTask(subTaskId);
        subTask.Complete();
    }

    public void ReopenSubTask(Guid subTaskId)
    {
        var subTask = FindSubTask(subTaskId);
        subTask.Reopen();
    }

    public void RemoveSubTask(Guid subTaskId)
    {
        var subTask = FindSubTask(subTaskId);
        _subTasks.Remove(subTask);
    }

    private SubTask FindSubTask(Guid id)
    {
        return _subTasks.FirstOrDefault(x => x.Id == id)
            ?? throw new KeyNotFoundException(
                $"SubTask '{id}' was not found.");
    }

    private static string NormalizeName(string name)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(name);
        return name.Trim();
    }

    // Not an independent domain entity.
    private sealed class SubTask
    {
        public Guid Id { get; } = Guid.NewGuid();

        public string Name { get; private set; }

        public bool IsCompleted { get; private set; }

        public SubTask(string name)
        {
            ArgumentException.ThrowIfNullOrWhiteSpace(name);
            Name = name.Trim();
        }

        public void Complete()
        {
            IsCompleted = true;
        }

        public void Reopen()
        {
            IsCompleted = false;
        }
    }
}
