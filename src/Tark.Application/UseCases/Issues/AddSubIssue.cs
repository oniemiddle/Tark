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
    IRepository<IssueSequence> sequenceRepository,
    IssueSequenceLock sequenceLock,
    IUnitOfWork unitOfWork,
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
            ?? throw new KeyNotFoundException(
                $"Issue '{command.ParentIssueId}' was not found.");

        // Hold the gate from allocation through persistence so concurrent
        // creations cannot read the same next sequence.
        using var sequenceSlot = await sequenceLock.AcquireAsync(
            cancellationToken);

        var sequence = await repository.GetNextSequenceAsync(
            parent.ProjectId,
            cancellationToken);

        var child = new Issue(
            parent.ProjectId,
            sequence,
            command.Name,
            parentId: parent.Id,
            stateId: parent.StateId,
            typeId: parent.TypeId);

        await repository.AddAsync(child, cancellationToken);
        await sequenceRepository.AddAsync(
            new IssueSequence(parent.ProjectId, child.Id, sequence),
            cancellationToken);

        var result = await unitOfWork.SaveChangesAsync(cancellationToken);
        if (result <= 0)
            throw new InvalidOperationException(
                "Sub-issue creation failed.");

        return mapper.ToDto(child);
    }
}
