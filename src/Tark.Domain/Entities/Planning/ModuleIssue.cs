namespace Tark.Domain.Entities.Planning;

public sealed class ModuleIssue : Entity
{
    public Guid ModuleId { get; private set; }

    public Guid IssueId { get; private set; }

    private ModuleIssue()
    {
    }

    public ModuleIssue(Guid moduleId, Guid issueId)
    {
        ArgumentOutOfRangeException.ThrowIfEqual(moduleId, Guid.Empty);
        ArgumentOutOfRangeException.ThrowIfEqual(issueId, Guid.Empty);

        ModuleId = moduleId;
        IssueId = issueId;
    }
}
