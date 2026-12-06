using Mediator;

using Tark.Application.DTOs;
using Tark.Application.Interfaces.Repositories;
using Tark.Application.Mappings;

namespace Tark.Application.UseCases.Labels;

public sealed record GetLabelQuery(Guid LabelId)
    : IRequest<LabelDto?>;

public sealed class GetLabelHandler(
    ILabelRepository repository,
    LabelMapper mapper)
    : IRequestHandler<GetLabelQuery, LabelDto?>
{
    public async ValueTask<LabelDto?> Handle(
        GetLabelQuery query,
        CancellationToken cancellationToken)
    {
        var label = await repository.GetByIdAsync(
            query.LabelId,
            cancellationToken);

        return label is null ? null : mapper.ToDto(label);
    }
}
