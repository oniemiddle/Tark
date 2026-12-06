namespace Tark.Domain.Entities.WorkItems;

public sealed class IssueDescriptionVersion : Entity
{
    public Guid IssueId { get; private set; }

    public Guid DescriptionId { get; private set; }

    private IssueDescriptionVersion()
    {
    }

    public IssueDescriptionVersion(Guid issueId, Guid descriptionId)
    {
        ArgumentOutOfRangeException.ThrowIfEqual(issueId, Guid.Empty);
        ArgumentOutOfRangeException.ThrowIfEqual(
            descriptionId, Guid.Empty);

        IssueId = issueId;
        DescriptionId = descriptionId;
    }
}
