using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

using Tark.Domain.Entities.Projects;
using Tark.Domain.Entities.Workflow;
using Tark.Infrastructure.Data.Configurations.Conventions;

namespace Tark.Infrastructure.Data.Configurations.Workflow;

public sealed class EstimateConfiguration
    : IEntityTypeConfiguration<Estimate>
{
    public void Configure(EntityTypeBuilder<Estimate> builder)
    {
        builder.ConfigureEntity("Estimates");

        builder.Property(estimate => estimate.Name)
            .IsRequired()
            .HasMaxLength(100);
        builder.Property(estimate => estimate.Description)
            .HasMaxLength(1000);
        builder.Property(estimate => estimate.Type)
            .ConfigureEnum();

        builder.HasOne<Project>()
            .WithMany()
            .HasForeignKey(estimate => estimate.ProjectId)
            .OnDelete(DeleteBehavior.Cascade);

        builder.HasIndex(estimate => new
        {
            estimate.ProjectId,
            estimate.Name
        })
            .IsUnique()
            .HasFilter("\"DeletedAt\" IS NULL");
    }
}
