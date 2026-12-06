namespace Tark.Domain.Entities.Risks;

public sealed class Risk : Entity
{
    public Guid ProjectId { get; private set; }

    public string Name { get; private set; }

    public string? Description { get; private set; }

    public RiskProbability Probability { get; private set; }

    public RiskImpact Impact { get; private set; }

    public RiskSeverity Severity { get; private set; }

    public RiskStatus Status { get; private set; }

    public string? Mitigation { get; private set; }

    public DateOnly? DueDate { get; private set; }

    public Guid? IssueId { get; private set; }

    public Guid? ModuleId { get; private set; }

    public Guid? CycleId { get; private set; }

    private Risk()
    {
        Name = string.Empty;
    }

    public Risk(Guid projectId, string name, string? description = null)
    {
        ArgumentOutOfRangeException.ThrowIfEqual(
            projectId, Guid.Empty);

        ProjectId = projectId;
        Name = NormalizeName(name);
        Description = description;
        Probability = RiskProbability.Medium;
        Impact = RiskImpact.Medium;
        Severity = RiskSeverity.Medium;
        Status = RiskStatus.Identified;
    }

    public void Rename(string name)
    {
        Name = NormalizeName(name);
    }

    public void UpdateDescription(string? description)
    {
        Description = description;
    }

    public void SetAssessment(
        RiskProbability probability,
        RiskImpact impact,
        RiskSeverity severity)
    {
        Probability = probability;
        Impact = impact;
        Severity = severity;
    }

    public void SetStatus(RiskStatus status)
    {
        Status = status;
    }

    public void SetMitigation(string? mitigation)
    {
        Mitigation = mitigation;
    }

    public void SetDueDate(DateOnly? dueDate)
    {
        DueDate = dueDate;
    }

    public void LinkIssue(Guid? issueId)
    {
        EnsureOptionalIdIsValid(issueId, nameof(issueId));
        IssueId = issueId;
    }

    public void LinkModule(Guid? moduleId)
    {
        EnsureOptionalIdIsValid(moduleId, nameof(moduleId));
        ModuleId = moduleId;
    }

    public void LinkCycle(Guid? cycleId)
    {
        EnsureOptionalIdIsValid(cycleId, nameof(cycleId));
        CycleId = cycleId;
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
