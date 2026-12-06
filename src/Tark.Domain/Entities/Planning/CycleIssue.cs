namespace Tark.Domain.Entities.Planning;

public sealed class CycleIssue : Entity
{
    public Guid CycleId { get; private set; }

    public Guid IssueId { get; private set; }

    private CycleIssue()
    {
    }

    public CycleIssue(Guid cycleId, Guid issueId)
    {
        ArgumentOutOfRangeException.ThrowIfEqual(cycleId, Guid.Empty);
        ArgumentOutOfRangeException.ThrowIfEqual(issueId, Guid.Empty);

        CycleId = cycleId;
        IssueId = issueId;
    }
}
