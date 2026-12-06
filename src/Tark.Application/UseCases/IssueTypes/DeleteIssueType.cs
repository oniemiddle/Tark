using Mediator;

using Tark.Application.Interfaces;
using Tark.Application.Interfaces.Repositories;

namespace Tark.Application.UseCases.IssueTypes;

public sealed record DeleteIssueTypeCommand(Guid IssueTypeId)
    : IRequest<bool>;

public sealed class DeleteIssueTypeHandler(
    IIssueTypeRepository repository,
    IIssueRepository issueRepository,
    IUnitOfWork unitOfWork)
    : IRequestHandler<DeleteIssueTypeCommand, bool>
{
    public async ValueTask<bool> Handle(
        DeleteIssueTypeCommand command,
        CancellationToken cancellationToken)
    {
        var type = await repository.GetByIdAsync(
            command.IssueTypeId,
            cancellationToken);
        if (type is null)
            return false;

        var issues = await issueRepository.ListByProjectAsync(
            type.ProjectId,
            cancellationToken);
        foreach (var issue in issues.Where(
            issue => issue.TypeId == type.Id))
        {
            issue.SetType(null);
            await issueRepository.UpdateAsync(issue, cancellationToken);
        }

        await repository.DeleteAsync(type, cancellationToken);
        return await unitOfWork.SaveChangesAsync(cancellationToken) > 0;
    }
}
