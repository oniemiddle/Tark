namespace Tark.Domain.Entities.WorkItems;

/// <summary>
/// The single work item type. Sub-items are child issues through ParentId.
/// </summary>
public sealed class Issue : Entity
{
    public Guid ProjectId { get; private set; }

    public Guid? ParentId { get; private set; }

    public Guid? StateId { get; private set; }

    public Guid? TypeId { get; private set; }

    public string Name { get; private set; }

    public string? DescriptionJson { get; private set; }

    public string? DescriptionHtml { get; private set; }

    public string? DescriptionStripped { get; private set; }

    public IssuePriority Priority { get; private set; }

    public DateOnly? StartDate { get; private set; }

    public DateOnly? TargetDate { get; private set; }

    public int SequenceId { get; private set; }

    public double? Point { get; private set; }

    public Guid? EstimatePointId { get; private set; }

    public double SortOrder { get; private set; }

    public DateTimeOffset? CompletedAt { get; private set; }

    public DateTimeOffset? ArchivedAt { get; private set; }

    public bool IsDraft { get; private set; }

    public string? ExternalSource { get; private set; }

    public string? ExternalId { get; private set; }

    public bool IsCompleted => CompletedAt.HasValue;

    public bool IsArchived => ArchivedAt.HasValue;

    private Issue()
    {
        Name = string.Empty;
    }

    public Issue(
        Guid projectId,
        int sequenceId,
        string name,
        Guid? parentId = null,
        Guid? stateId = null,
        Guid? typeId = null,
        string? descriptionJson = null)
    {
        ArgumentOutOfRangeException.ThrowIfEqual(
            projectId, Guid.Empty);
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(sequenceId);
        EnsureOptionalIdIsValid(parentId, nameof(parentId));
        EnsureOptionalIdIsValid(stateId, nameof(stateId));
        EnsureOptionalIdIsValid(typeId, nameof(typeId));

        ProjectId = projectId;
        SequenceId = sequenceId;
        Name = NormalizeName(name);
        ParentId = parentId;
        StateId = stateId;
        TypeId = typeId;
        DescriptionJson = descriptionJson;
    }

    public void Rename(string name)
    {
        Name = NormalizeName(name);
    }

    public void UpdateDescription(
        string? descriptionJson,
        string? descriptionHtml,
        string? descriptionStripped)
    {
        DescriptionJson = descriptionJson;
        DescriptionHtml = descriptionHtml;
        DescriptionStripped = descriptionStripped;
    }

    public void SetPriority(IssuePriority priority)
    {
        Priority = priority;
    }

    public void SetDates(DateOnly? startDate, DateOnly? targetDate)
    {
        if (startDate.HasValue &&
            targetDate.HasValue &&
            startDate > targetDate)
        {
            throw new ArgumentException(
                "Issue start date cannot be later than target date.");
        }

        StartDate = startDate;
        TargetDate = targetDate;
    }

    public void ChangeState(Guid? stateId, StateGroup? group, DateTimeOffset now)
    {
        EnsureOptionalIdIsValid(stateId, nameof(stateId));
        if (stateId.HasValue != group.HasValue)
            throw new ArgumentException("State and group must be supplied together.");
        StateId = stateId;
        CompletedAt = group == StateGroup.Completed ? CompletedAt ?? now : null;
    }

    public void SetType(Guid? typeId)
    {
        EnsureOptionalIdIsValid(typeId, nameof(typeId));
        TypeId = typeId;
    }

    public void SetParent(Guid? parentId)
    {
        EnsureOptionalIdIsValid(parentId, nameof(parentId));

        if (parentId == Id)
            throw new InvalidOperationException(
                "An issue cannot be its own parent.");

        ParentId = parentId;
    }

    public void SetPoint(double? point)
    {
        if (point < 0)
            throw new ArgumentOutOfRangeException(nameof(point));

        Point = point;
    }

    public void SetEstimatePoint(Guid? estimatePointId)
    {
        EnsureOptionalIdIsValid(
            estimatePointId, nameof(estimatePointId));
        EstimatePointId = estimatePointId;
    }

    public void SetSortOrder(double sortOrder)
    {
        SortOrder = sortOrder;
    }

    public void SetDraft(bool isDraft)
    {
        IsDraft = isDraft;
    }

    public void SetExternal(string? source, string? id)
    {
        ExternalSource = source;
        ExternalId = id;
    }

    public void Archive(DateTimeOffset archivedAt)
    {
        ArchivedAt = archivedAt;
    }

    public void Unarchive()
    {
        ArchivedAt = null;
    }

    private static string NormalizeName(string name)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(name);
        return name.Trim();
    }

    private static void EnsureOptionalIdIsValid(
        Guid? id,
        string parameterName)
    {
        if (id.HasValue && id.Value == Guid.Empty)
            throw new ArgumentOutOfRangeException(parameterName);
    }
}
