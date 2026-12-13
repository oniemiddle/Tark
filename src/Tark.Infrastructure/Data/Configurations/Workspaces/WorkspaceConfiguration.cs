using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

using Tark.Domain.Entities.Workspaces;
using Tark.Infrastructure.Data.Configurations.Conventions;

namespace Tark.Infrastructure.Data.Configurations.Workspaces;

public sealed class WorkspaceConfiguration
    : IEntityTypeConfiguration<Workspace>
{
    public void Configure(EntityTypeBuilder<Workspace> builder)
    {
        builder.ConfigureEntity("Workspaces");

        builder.Property(workspace => workspace.Name)
            .IsRequired()
            .HasMaxLength(Workspace.MaxNameLength);
        builder.Property(workspace => workspace.Slug)
            .IsRequired()
            .HasMaxLength(Workspace.MaxSlugLength);
        builder.Property(workspace => workspace.Logo)
            .HasMaxLength(500);
        builder.Property(workspace => workspace.Timezone)
            .HasMaxLength(100);

        builder.HasIndex(workspace => workspace.Slug)
            .IsUnique()
            .HasFilter("\"DeletedAt\" IS NULL");
    }
}
