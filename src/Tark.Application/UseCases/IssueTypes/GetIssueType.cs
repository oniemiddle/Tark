using Mediator;

using Tark.Application.DTOs;
using Tark.Application.Interfaces.Repositories;
using Tark.Application.Mappings;

namespace Tark.Application.UseCases.IssueTypes;

public sealed record GetIssueTypeQuery(Guid IssueTypeId)
    : IRequest<IssueTypeDto?>;

public sealed class GetIssueTypeHandler(
    IIssueTypeRepository repository,
    IssueTypeMapper mapper)
    : IRequestHandler<GetIssueTypeQuery, IssueTypeDto?>
{
    public async ValueTask<IssueTypeDto?> Handle(
        GetIssueTypeQuery query,
        CancellationToken cancellationToken)
    {
        var type = await repository.GetByIdAsync(
            query.IssueTypeId,
            cancellationToken);

        return type is null ? null : mapper.ToDto(type);
    }
}
