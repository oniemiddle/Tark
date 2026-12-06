using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

using Tark.Domain.Entities.Planning;
using Tark.Domain.Entities.Projects;
using Tark.Infrastructure.Data.Configurations.Conventions;

namespace Tark.Infrastructure.Data.Configurations.Planning;

public sealed class CycleConfiguration
    : IEntityTypeConfiguration<Cycle>
{
    public void Configure(EntityTypeBuilder<Cycle> builder)
    {
        builder.ConfigureEntity("Cycles");

        builder.Property(cycle => cycle.Name)
            .IsRequired()
            .HasMaxLength(200);
        builder.Property(cycle => cycle.Description)
            .HasMaxLength(2000);
        builder.Property(cycle => cycle.StartDate)
            .HasColumnType("TEXT");
        builder.Property(cycle => cycle.EndDate)
            .HasColumnType("TEXT");

        builder.HasOne<Project>()
            .WithMany()
            .HasForeignKey(cycle => cycle.ProjectId)
            .OnDelete(DeleteBehavior.Cascade);

        builder.HasIndex(cycle => new
        {
            cycle.ProjectId,
            cycle.Name
        })
            .IsUnique()
            .HasFilter("\"DeletedAt\" IS NULL");
    }
}
