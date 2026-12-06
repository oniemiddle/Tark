using Mediator;

using Tark.Application.DTOs;
using Tark.Application.Interfaces.Repositories;
using Tark.Application.Mappings;

namespace Tark.Application.UseCases.States;

public sealed record GetStateQuery(Guid StateId)
    : IRequest<StateDto?>;

public sealed class GetStateHandler(
    IStateRepository repository,
    StateMapper mapper)
    : IRequestHandler<GetStateQuery, StateDto?>
{
    public async ValueTask<StateDto?> Handle(
        GetStateQuery query,
        CancellationToken cancellationToken)
    {
        var state = await repository.GetByIdAsync(
            query.StateId,
            cancellationToken);

        return state is null ? null : mapper.ToDto(state);
    }
}
