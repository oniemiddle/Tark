namespace Tark.Domain.Entities.WorkItems;

/// <summary>
/// Durable per-issue sequence record. Issue.SequenceId is the denormalized
/// value used for display.
/// </summary>
public sealed class IssueSequence : Entity
{
    public Guid ProjectId { get; private set; }

    public Guid IssueId { get; private set; }

    public int Sequence { get; private set; }

    private IssueSequence()
    {
    }

    public IssueSequence(Guid projectId, Guid issueId, int sequence)
    {
        ArgumentOutOfRangeException.ThrowIfEqual(
            projectId, Guid.Empty);
        ArgumentOutOfRangeException.ThrowIfEqual(issueId, Guid.Empty);
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(sequence);

        ProjectId = projectId;
        IssueId = issueId;
        Sequence = sequence;
    }
}
