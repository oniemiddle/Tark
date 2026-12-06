using Riok.Mapperly.Abstractions;

using Tark.Application.DTOs;
using Tark.Domain.Entities.Workflow;

namespace Tark.Application.Mappings;

[Mapper(RequiredMappingStrategy = RequiredMappingStrategy.Target)]
public partial class EstimatePointMapper
{
    public partial EstimatePointDto ToDto(EstimatePoint source);

    public EstimatePoint ToEntity(EstimatePointCreateDto source)
    {
        return new EstimatePoint(
            source.EstimateId,
            source.Key,
            source.Value,
            source.Description);
    }
}
