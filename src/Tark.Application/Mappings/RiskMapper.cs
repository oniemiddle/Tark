using Riok.Mapperly.Abstractions;
using Tark.Application.DTOs;
using Tark.Domain.Entities;

namespace Tark.Application.Mappings;

[Mapper]
public partial class RiskMapper
{
    public partial RiskDto ToDto(Risk source);

    [MapperIgnoreTarget(nameof(Risk.Id))]
    [MapperIgnoreTarget(nameof(Risk.CreatedAt))]
    public partial Risk ToEntity(RiskCreateDto source);
}
