using Tark.Application.Services.Issues;
using Mediator;

using Tark.Application.DTOs;
using Tark.Application.Interfaces;
using Tark.Application.Interfaces.Repositories;
using Tark.Application.Mappings;
using Tark.Domain.Entities.WorkItems;

namespace Tark.Application.UseCases.Issues;

public sealed record AddSubIssueCommand(
    Guid ParentIssueId,
    string Name) : IRequest<IssueDto>;

public sealed class AddSubIssueHandler(
    IIssueRepository repository,
    IssueSequenceAllocator allocator,
    IssueWorkflowService workflow,
    IssueMapper mapper)
    : IRequestHandler<AddSubIssueCommand, IssueDto>
{
    public async ValueTask<IssueDto> Handle(
        AddSubIssueCommand command,
        CancellationToken cancellationToken)
    {
        var parent = await repository.GetByIdAsync(
            command.ParentIssueId,
            cancellationToken)
            ?? throw new KeyNotFoundException($"Parent issue '{command.ParentIssueId}' was not found.");

        var state = await workflow.ResolveAsync(parent.ProjectId, parent.StateId, cancellationToken);
        var child = await allocator.CreateAsync(parent.ProjectId, sequence =>
        {
            var created = new Issue(parent.ProjectId, sequence, command.Name,
                parentId: parent.Id, typeId: parent.TypeId);
            workflow.Apply(created, state);
            return created;
        }, cancellationToken);
        return mapper.ToDto(child);
    }
}
