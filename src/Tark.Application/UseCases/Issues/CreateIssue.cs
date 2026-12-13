using Tark.Application.Services.Issues;
using Mediator;

using Tark.Application.DTOs;
using Tark.Application.Interfaces;
using Tark.Application.Interfaces.Repositories;
using Tark.Application.Mappings;

namespace Tark.Application.UseCases.Issues;

public sealed record CreateIssueCommand(IssueCreateDto Issue)
    : IRequest<IssueDto>;

public sealed class CreateIssueHandler(
    IProjectRepository projectRepository,
    IssueReferenceValidator validator,
    IssueWorkflowService workflow,
    IssueSequenceAllocator allocator,
    IssueMapper mapper)
    : IRequestHandler<CreateIssueCommand, IssueDto>
{
    public async ValueTask<IssueDto> Handle(
        CreateIssueCommand command,
        CancellationToken cancellationToken)
    {
        var dto = command.Issue;

        var project = await projectRepository.GetByIdAsync(
            dto.ProjectId,
            cancellationToken)
            ?? throw new KeyNotFoundException($"Project '{dto.ProjectId}' was not found.");

        await validator.ValidateAsync(project.Id, dto.ParentId, dto.TypeId, dto.EstimatePointId, cancellationToken);
        var state = await workflow.ResolveAsync(project.Id, dto.StateId ?? project.DefaultStateId, cancellationToken);
        var issue = await allocator.CreateAsync(project.Id, sequence =>
        {
            var created = mapper.ToEntity(dto, sequence);
            workflow.Apply(created, state);
            return created;
        }, cancellationToken);
        return mapper.ToDto(issue);
    }
}
