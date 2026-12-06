using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

using Tark.Domain.Entities.Documents;
using Tark.Infrastructure.Data.Configurations.Conventions;

namespace Tark.Infrastructure.Data.Configurations.Documents;

public sealed class DescriptionConfiguration
    : IEntityTypeConfiguration<Description>
{
    public void Configure(EntityTypeBuilder<Description> builder)
    {
        builder.ConfigureEntity("Descriptions");

        builder.Property(description => description.DescriptionJson)
            .ConfigureJson();
        builder.Property(description => description.DescriptionHtml)
            .ConfigureJson();
    }
}
