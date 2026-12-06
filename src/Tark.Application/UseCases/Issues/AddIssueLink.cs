using Mediator;

using Tark.Application.DTOs;
using Tark.Application.Interfaces;
using Tark.Application.Interfaces.Repositories;
using Tark.Application.Mappings;
using Tark.Domain.Entities.WorkItems;

namespace Tark.Application.UseCases.Issues;

public sealed record AddIssueLinkCommand(IssueLinkCreateDto IssueLink)
    : IRequest<IssueLinkDto>;

public sealed class AddIssueLinkHandler(
    IIssueRepository issueRepository,
    IRepository<IssueLink> linkRepository,
    IUnitOfWork unitOfWork,
    IssueLinkMapper mapper)
    : IRequestHandler<AddIssueLinkCommand, IssueLinkDto>
{
    public async ValueTask<IssueLinkDto> Handle(
        AddIssueLinkCommand command,
        CancellationToken cancellationToken)
    {
        var dto = command.IssueLink;

        _ = await issueRepository.GetByIdAsync(
            dto.IssueId,
            cancellationToken)
            ?? throw new InvalidOperationException(
                "Issue was not found.");

        var link = mapper.ToEntity(dto);
        await linkRepository.AddAsync(link, cancellationToken);

        var result = await unitOfWork.SaveChangesAsync(cancellationToken);
        if (result <= 0)
            throw new InvalidOperationException(
                "Issue link creation failed.");

        return mapper.ToDto(link);
    }
}
