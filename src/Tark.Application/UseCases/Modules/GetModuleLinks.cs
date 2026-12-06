using Mediator;

using Tark.Application.DTOs;
using Tark.Application.Interfaces.Repositories;
using Tark.Application.Mappings;

namespace Tark.Application.UseCases.Modules;

public sealed record GetModuleLinksQuery(Guid ModuleId)
    : IRequest<IReadOnlyList<ModuleLinkDto>>;

public sealed class GetModuleLinksHandler(
    IModuleRepository repository,
    ModuleLinkMapper mapper)
    : IRequestHandler<GetModuleLinksQuery, IReadOnlyList<ModuleLinkDto>>
{
    public async ValueTask<IReadOnlyList<ModuleLinkDto>> Handle(
        GetModuleLinksQuery query,
        CancellationToken cancellationToken)
    {
        var links = await repository.ListLinksAsync(
            query.ModuleId,
            cancellationToken);

        return links.Select(mapper.ToDto).ToArray();
    }
}
