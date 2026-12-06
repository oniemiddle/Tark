using Tark.Domain.Entities.Workflow;

namespace Tark.Application.Interfaces.Repositories;

public interface IIssueTypeRepository : IRepository<IssueType>
{
    Task<IReadOnlyList<IssueType>> ListByProjectAsync(
        Guid projectId,
        CancellationToken cancellationToken = default);
}
