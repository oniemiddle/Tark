namespace Tark.Domain.Entities.WorkItems;

public sealed class IssueLabel : Entity
{
    public Guid IssueId { get; private set; }

    public Guid LabelId { get; private set; }

    private IssueLabel()
    {
    }

    public IssueLabel(Guid issueId, Guid labelId)
    {
        ArgumentOutOfRangeException.ThrowIfEqual(issueId, Guid.Empty);
        ArgumentOutOfRangeException.ThrowIfEqual(labelId, Guid.Empty);

        IssueId = issueId;
        LabelId = labelId;
    }
}
