using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

using Tark.Domain.Entities.Projects;
using Tark.Domain.Entities.Workflow;
using Tark.Infrastructure.Data.Configurations.Conventions;

namespace Tark.Infrastructure.Data.Configurations.Workflow;

public sealed class StateConfiguration
    : IEntityTypeConfiguration<State>
{
    public void Configure(EntityTypeBuilder<State> builder)
    {
        builder.ConfigureEntity("States");

        builder.Property(state => state.Name)
            .IsRequired()
            .HasMaxLength(100);
        builder.Property(state => state.Description)
            .HasMaxLength(1000);
        builder.Property(state => state.Color)
            .IsRequired()
            .HasMaxLength(32);
        builder.Property(state => state.Slug)
            .IsRequired()
            .HasMaxLength(100);
        builder.Property(state => state.Group)
            .ConfigureEnum();

        builder.HasOne<Project>()
            .WithMany()
            .HasForeignKey(state => state.ProjectId)
            .OnDelete(DeleteBehavior.Cascade);

        builder.HasIndex(state => new
        {
            state.ProjectId,
            state.Slug
        })
            .IsUnique()
            .HasFilter("\"DeletedAt\" IS NULL");

        builder.HasIndex(state => state.ProjectId)
            .IsUnique()
            .HasDatabaseName("IX_States_ProjectId_Default")
            .HasFilter("\"IsDefault\" = 1 AND \"DeletedAt\" IS NULL");
    }
}
