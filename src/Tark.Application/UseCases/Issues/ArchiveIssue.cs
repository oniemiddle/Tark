using Mediator;

using Tark.Application.Interfaces;
using Tark.Application.Interfaces.Repositories;

namespace Tark.Application.UseCases.Issues;

public sealed record ArchiveIssueCommand(Guid IssueId)
    : IRequest<bool>;

public sealed class ArchiveIssueHandler(
    IIssueRepository repository,
    TimeProvider timeProvider,
    IUnitOfWork unitOfWork)
    : IRequestHandler<ArchiveIssueCommand, bool>
{
    public async ValueTask<bool> Handle(
        ArchiveIssueCommand command,
        CancellationToken cancellationToken)
    {
        var issue = await repository.GetByIdAsync(
            command.IssueId,
            cancellationToken);
        if (issue is null)
            return false;

        issue.Archive(timeProvider.GetUtcNow());
        await repository.UpdateAsync(issue, cancellationToken);
        return await unitOfWork.SaveChangesAsync(cancellationToken) > 0;
    }
}
