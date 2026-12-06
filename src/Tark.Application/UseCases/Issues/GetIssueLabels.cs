using Mediator;

using Tark.Application.DTOs;
using Tark.Application.Interfaces.Repositories;
using Tark.Application.Mappings;

namespace Tark.Application.UseCases.Issues;

public sealed record GetIssueLabelsQuery(Guid IssueId)
    : IRequest<IReadOnlyList<LabelDto>>;

public sealed class GetIssueLabelsHandler(
    ILabelRepository repository,
    LabelMapper mapper)
    : IRequestHandler<GetIssueLabelsQuery, IReadOnlyList<LabelDto>>
{
    public async ValueTask<IReadOnlyList<LabelDto>> Handle(
        GetIssueLabelsQuery query,
        CancellationToken cancellationToken)
    {
        var labels = await repository.ListByIssueAsync(
            query.IssueId,
            cancellationToken);

        return labels.Select(mapper.ToDto).ToArray();
    }
}
