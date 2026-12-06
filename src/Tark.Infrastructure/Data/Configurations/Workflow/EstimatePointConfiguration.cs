using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

using Tark.Domain.Entities.Workflow;
using Tark.Infrastructure.Data.Configurations.Conventions;

namespace Tark.Infrastructure.Data.Configurations.Workflow;

public sealed class EstimatePointConfiguration
    : IEntityTypeConfiguration<EstimatePoint>
{
    public void Configure(EntityTypeBuilder<EstimatePoint> builder)
    {
        builder.ConfigureEntity("EstimatePoints");

        builder.Property(point => point.Description)
            .HasMaxLength(500);
        builder.Property(point => point.Value)
            .IsRequired();

        builder.HasOne<Estimate>()
            .WithMany()
            .HasForeignKey(point => point.EstimateId)
            .OnDelete(DeleteBehavior.Cascade);

        builder.HasIndex(point => new
        {
            point.EstimateId,
            point.Key
        })
            .IsUnique()
            .HasFilter("\"DeletedAt\" IS NULL");
    }
}
