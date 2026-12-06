using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

using Tark.Domain.Entities.Projects;
using Tark.Domain.Entities.Workflow;
using Tark.Domain.Entities.Workspaces;
using Tark.Infrastructure.Data.Configurations.Conventions;

namespace Tark.Infrastructure.Data.Configurations.Projects;

public sealed class ProjectConfiguration
    : IEntityTypeConfiguration<Project>
{
    public void Configure(EntityTypeBuilder<Project> builder)
    {
        builder.ConfigureEntity("Projects");

        builder.Property(project => project.Name)
            .IsRequired()
            .HasMaxLength(200);
        builder.Property(project => project.Description)
            .HasMaxLength(4000);
        builder.Property(project => project.Identifier)
            .IsRequired()
            .HasMaxLength(12);
        builder.Property(project => project.Emoji)
            .HasMaxLength(32);
        builder.Property(project => project.CoverImage)
            .HasMaxLength(500);
        builder.Property(project => project.Timezone)
            .HasMaxLength(100);

        builder.HasOne<Workspace>()
            .WithMany()
            .HasForeignKey(project => project.WorkspaceId)
            .OnDelete(DeleteBehavior.Cascade);

        builder.HasOne<Estimate>()
            .WithMany()
            .HasForeignKey(project => project.EstimateId)
            .IsRequired(false)
            .OnDelete(DeleteBehavior.SetNull);

        builder.HasOne<State>()
            .WithMany()
            .HasForeignKey(project => project.DefaultStateId)
            .IsRequired(false)
            .OnDelete(DeleteBehavior.SetNull);

        builder.HasIndex(project => project.WorkspaceId);
        builder.HasIndex(project => new
        {
            project.WorkspaceId,
            project.Identifier
        })
            .IsUnique()
            .HasFilter("\"DeletedAt\" IS NULL");
    }
}
