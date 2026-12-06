using Mediator;

using Tark.Application.DTOs;
using Tark.Application.Interfaces.Repositories;
using Tark.Application.Mappings;

namespace Tark.Application.UseCases.Labels;

public sealed record GetLabelsQuery(
    Guid WorkspaceId,
    Guid? ProjectId = null) : IRequest<IReadOnlyList<LabelDto>>;

public sealed class GetLabelsHandler(
    ILabelRepository repository,
    LabelMapper mapper)
    : IRequestHandler<GetLabelsQuery, IReadOnlyList<LabelDto>>
{
    public async ValueTask<IReadOnlyList<LabelDto>> Handle(
        GetLabelsQuery query,
        CancellationToken cancellationToken)
    {
        var labels = query.ProjectId.HasValue
            ? await repository.ListByProjectAsync(
                query.ProjectId.Value,
                cancellationToken)
            : await repository.ListByWorkspaceAsync(
                query.WorkspaceId,
                cancellationToken);

        return labels.Select(mapper.ToDto).ToArray();
    }
}
