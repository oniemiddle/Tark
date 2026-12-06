using Mediator;

using Tark.Application.DTOs;
using Tark.Application.Interfaces.Repositories;
using Tark.Application.Mappings;

namespace Tark.Application.UseCases.IssueTypes;

public sealed record GetIssueTypesQuery(Guid ProjectId)
    : IRequest<IReadOnlyList<IssueTypeDto>>;

public sealed class GetIssueTypesHandler(
    IIssueTypeRepository repository,
    IssueTypeMapper mapper)
    : IRequestHandler<GetIssueTypesQuery, IReadOnlyList<IssueTypeDto>>
{
    public async ValueTask<IReadOnlyList<IssueTypeDto>> Handle(
        GetIssueTypesQuery query,
        CancellationToken cancellationToken)
    {
        var types = await repository.ListByProjectAsync(
            query.ProjectId,
            cancellationToken);

        return types.Select(mapper.ToDto).ToArray();
    }
}
