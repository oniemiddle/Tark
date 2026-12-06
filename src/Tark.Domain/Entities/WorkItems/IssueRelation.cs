namespace Tark.Domain.Entities.WorkItems;

public sealed class IssueRelation : Entity
{
    public Guid IssueId { get; private set; }

    public Guid RelatedIssueId { get; private set; }

    public IssueRelationType RelationType { get; private set; }

    private IssueRelation()
    {
    }

    public IssueRelation(
        Guid issueId,
        Guid relatedIssueId,
        IssueRelationType relationType)
    {
        ArgumentOutOfRangeException.ThrowIfEqual(issueId, Guid.Empty);
        ArgumentOutOfRangeException.ThrowIfEqual(
            relatedIssueId, Guid.Empty);

        if (issueId == relatedIssueId)
            throw new InvalidOperationException(
                "An issue cannot relate to itself.");

        IssueId = issueId;
        RelatedIssueId = relatedIssueId;
        RelationType = relationType;
    }
}
