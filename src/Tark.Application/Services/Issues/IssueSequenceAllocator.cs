using Tark.Application.Interfaces;
using Tark.Application.Interfaces.Repositories;
using Tark.Application.UseCases.Issues;
using Tark.Domain.Entities.WorkItems;

namespace Tark.Application.Services.Issues;

public sealed class IssueSequenceAllocator(IIssueRepository issues,
    IssueSequenceLock gate, IUnitOfWork unitOfWork)
{
    public async Task<Issue> CreateAsync(Guid projectId, Func<int, Issue> create, CancellationToken token)
    {
        // The allocation and both inserts must remain in the same critical section.
        using var slot = await gate.AcquireAsync(token);
        var sequence = await issues.GetNextSequenceAsync(projectId, token);
        var issue = create(sequence);
        await issues.AddAsync(issue, token);
        await issues.AddSequenceAsync(projectId, issue.Id, sequence, token);
        await unitOfWork.SaveChangesAsync(token);
        return issue;
    }
}
