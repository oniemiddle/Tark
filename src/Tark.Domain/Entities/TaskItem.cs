using Tark.Domain.ValueObjects;

namespace Tark.Domain.Entities;

public sealed partial class TaskItem
{
    private readonly List<SubTask> _subTasks = [];

    private readonly HashSet<TaskItem> _predecessors = [];

    public Guid Id { get; private set; }

    public Guid PhaseId { get; private set; }

    public string Name { get; private set; }

    public string? Description { get; private set; }

    public PlannedPeriod? PlannedPeriod { get; private set; }

    public DateTimeOffset? PlannedStart => PlannedPeriod?.Start;

    public DateTimeOffset? PlannedEnd => PlannedPeriod?.End;

    public DateTimeOffset? ActualStart { get; private set; }

    public DateTimeOffset? ActualCompletion { get; private set; }

    public IReadOnlyCollection<Guid> PredecessorIds =>
        _predecessors.Select(x => x.Id).ToArray();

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
        PlannedPeriod = start.HasValue || end.HasValue
            ? new PlannedPeriod(start, end)
            : null;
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

        if (!_predecessors.Any(x => x.Id == predecessor.Id))
            _predecessors.Add(predecessor);
    }

    public void RemovePredecessor(Guid predecessorId)
    {
        _predecessors.RemoveWhere(x => x.Id == predecessorId);
    }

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

}
