using Riok.Mapperly.Abstractions;

using Tark.Application.DTOs;
using Tark.Domain.Entities.Workflow;

namespace Tark.Application.Mappings;

[Mapper(RequiredMappingStrategy = RequiredMappingStrategy.Target)]
public partial class EstimateMapper
{
    public partial EstimateDto ToDto(Estimate source);

    public Estimate ToEntity(EstimateCreateDto source)
    {
        return new Estimate(
            source.ProjectId,
            source.Name,
            source.Type,
            source.Description);
    }
}
