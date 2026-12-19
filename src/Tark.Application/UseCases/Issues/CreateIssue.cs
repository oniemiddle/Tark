using Mediator;

using Tark.Application.DTOs;
using Tark.Application.Interfaces;
using Tark.Application.Interfaces.Repositories;
using Tark.Application.Mappings;
using Tark.Application.Services.Issues;
using Tark.Application.UseCases.Cycles;
using Tark.Application.UseCases.Modules;

namespace Tark.Application.UseCases.Issues;

public sealed record CreateIssueCommand(IssueCreateDto Issue)
    : IRequest<IssueDto>
{
    public IssueDetailChanges? Details { get; init; }
    public IReadOnlyList<Guid> LabelIds { get; init; } = [];
    public IReadOnlyList<Guid> CycleIds { get; init; } = [];
    public IReadOnlyList<Guid> ModuleIds { get; init; } = [];
}

public sealed class CreateIssueHandler(
    IProjectRepository projectRepository,
    IIssueRepository issueRepository,
    IssueReferenceValidator validator,
    IssueWorkflowService workflow,
    IssueSequenceAllocator allocator,
    IssueMapper mapper,
    ISender sender,
    IUnitOfWork unitOfWork)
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
        // The link handlers save through the same scoped unit of work.
        var hasLinks = command.Details is not null || command.LabelIds.Count > 0 || command.CycleIds.Count > 0 || command.ModuleIds.Count > 0;
        await using var transaction = hasLinks ? await unitOfWork.BeginTransactionAsync(cancellationToken) : null;
        var issue = await allocator.CreateAsync(project.Id, sequence =>
        {
            var created = mapper.ToEntity(dto, sequence);
            workflow.Apply(created, state);
            return created;
        }, cancellationToken);
        foreach (var label in command.LabelIds.Distinct())
            if (!await sender.Send(new AddIssueLabelCommand(issue.Id, label), cancellationToken))
                throw new InvalidOperationException("Cannot add the label to the new work item.");

        foreach (var cycle in command.CycleIds.Distinct())
            if (!await sender.Send(new AddIssueToCycleCommand(cycle, issue.Id), cancellationToken))
                throw new KeyNotFoundException("The selected cycle no longer exists.");
        foreach (var module in command.ModuleIds.Distinct())
            if (!await sender.Send(new AddIssueToModuleCommand(module, issue.Id), cancellationToken))
                throw new KeyNotFoundException("The selected module no longer exists.");

        if (command.Details is { } details)
            await details.ApplyAsync(issue.Id, issueRepository, sender, cancellationToken);

        if (transaction is not null)
            await transaction.CommitAsync(cancellationToken);
        return mapper.ToDto(issue);
    }
}
