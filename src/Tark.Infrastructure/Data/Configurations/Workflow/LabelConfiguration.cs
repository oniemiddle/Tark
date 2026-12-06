using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

using Tark.Domain.Entities.Projects;
using Tark.Domain.Entities.Workflow;
using Tark.Domain.Entities.Workspaces;
using Tark.Infrastructure.Data.Configurations.Conventions;

namespace Tark.Infrastructure.Data.Configurations.Workflow;

public sealed class LabelConfiguration
    : IEntityTypeConfiguration<Label>
{
    public void Configure(EntityTypeBuilder<Label> builder)
    {
        builder.ConfigureEntity("Labels");

        builder.Property(label => label.Name)
            .IsRequired()
            .HasMaxLength(100);
        builder.Property(label => label.Description)
            .HasMaxLength(1000);
        builder.Property(label => label.Color)
            .IsRequired()
            .HasMaxLength(32);

        builder.HasOne<Workspace>()
            .WithMany()
            .HasForeignKey(label => label.WorkspaceId)
            .OnDelete(DeleteBehavior.Cascade);

        builder.HasOne<Project>()
            .WithMany()
            .HasForeignKey(label => label.ProjectId)
            .IsRequired(false)
            .OnDelete(DeleteBehavior.Cascade);

        builder.HasOne<Label>()
            .WithMany()
            .HasForeignKey(label => label.ParentId)
            .IsRequired(false)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasIndex(label => new
        {
            label.WorkspaceId,
            label.Name
        })
            .IsUnique()
            .HasDatabaseName("IX_Labels_Workspace_Name")
            .HasFilter("\"ProjectId\" IS NULL AND \"DeletedAt\" IS NULL");

        builder.HasIndex(label => new
        {
            label.ProjectId,
            label.Name
        })
            .IsUnique()
            .HasDatabaseName("IX_Labels_Project_Name")
            .HasFilter("\"ProjectId\" IS NOT NULL AND \"DeletedAt\" IS NULL");

        builder.HasIndex(label => label.ParentId);
    }
}
