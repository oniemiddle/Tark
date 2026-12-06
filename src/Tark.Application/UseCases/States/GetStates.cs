using Mediator;

using Tark.Application.DTOs;
using Tark.Application.Interfaces.Repositories;
using Tark.Application.Mappings;

namespace Tark.Application.UseCases.States;

public sealed record GetStatesQuery(Guid ProjectId)
    : IRequest<IReadOnlyList<StateDto>>;

public sealed class GetStatesHandler(
    IStateRepository repository,
    StateMapper mapper)
    : IRequestHandler<GetStatesQuery, IReadOnlyList<StateDto>>
{
    public async ValueTask<IReadOnlyList<StateDto>> Handle(
        GetStatesQuery query,
        CancellationToken cancellationToken)
    {
        var states = await repository.ListByProjectAsync(
            query.ProjectId,
            cancellationToken);

        return states.Select(mapper.ToDto).ToArray();
    }
}
