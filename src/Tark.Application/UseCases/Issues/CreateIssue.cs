using Mediator;

using Tark.Application.DTOs;
using Tark.Application.Interfaces;
using Tark.Application.Interfaces.Repositories;
using Tark.Application.Mappings;
using Tark.Domain.Entities.WorkItems;

namespace Tark.Application.UseCases.Issues;

public sealed record CreateIssueCommand(IssueCreateDto Issue)
    : IRequest<IssueDto>;

public sealed class CreateIssueHandler(
    IIssueRepository repository,
    IProjectRepository projectRepository,
    IStateRepository stateRepository,
    IIssueTypeRepository issueTypeRepository,
    IEstimatePointRepository estimatePointRepository,
    IEstimateRepository estimateRepository,
    IRepository<IssueSequence> sequenceRepository,
    IssueSequenceLock sequenceLock,
    IUnitOfWork unitOfWork,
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
            ?? throw new InvalidOperationException(
                "Project was not found.");

        if (dto.ParentId.HasValue)
        {
            var parent = await repository.GetByIdAsync(
                dto.ParentId.Value,
                cancellationToken)
                ?? throw new InvalidOperationException(
                    "Parent issue was not found.");

            if (parent.ProjectId != project.Id)
            {
                throw new InvalidOperationException(
                    "Parent issue does not belong to this project.");
            }
        }

        if (dto.StateId.HasValue)
        {
            var state = await stateRepository.GetByIdAsync(
                dto.StateId.Value,
                cancellationToken)
                ?? throw new InvalidOperationException(
                    "State was not found.");

            if (state.ProjectId != project.Id)
            {
                throw new InvalidOperationException(
                    "State does not belong to this project.");
            }
        }

        if (dto.TypeId.HasValue)
        {
            var type = await issueTypeRepository.GetByIdAsync(
                dto.TypeId.Value,
                cancellationToken)
                ?? throw new InvalidOperationException(
                    "Issue type was not found.");

            if (type.ProjectId != project.Id)
            {
                throw new InvalidOperationException(
                    "Issue type does not belong to this project.");
            }
        }

        if (dto.EstimatePointId.HasValue)
        {
            var point = await estimatePointRepository.GetByIdAsync(
                dto.EstimatePointId.Value,
                cancellationToken)
                ?? throw new InvalidOperationException(
                    "Estimate point was not found.");

            var estimate = await estimateRepository.GetByIdAsync(
                point.EstimateId,
                cancellationToken)
                ?? throw new InvalidOperationException(
                    "Estimate was not found.");

            if (estimate.ProjectId != project.Id)
            {
                throw new InvalidOperationException(
                    "Estimate does not belong to this project.");
            }
        }

        // Hold the gate from allocation through persistence so concurrent
        // creations cannot read the same next sequence.
        using var sequenceSlot = await sequenceLock.AcquireAsync(
            cancellationToken);

        var sequence = await repository.GetNextSequenceAsync(
            project.Id,
            cancellationToken);

        var issue = mapper.ToEntity(dto, sequence);
        if (!dto.StateId.HasValue)
            issue.SetState(project.DefaultStateId);

        await repository.AddAsync(issue, cancellationToken);
        await sequenceRepository.AddAsync(
            new IssueSequence(project.Id, issue.Id, sequence),
            cancellationToken);

        var result = await unitOfWork.SaveChangesAsync(cancellationToken);
        if (result <= 0)
            throw new InvalidOperationException(
                "Issue creation failed.");

        return mapper.ToDto(issue);
    }
}
