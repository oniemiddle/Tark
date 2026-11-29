using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Tark.Domain.Entities;

namespace Tark.Infrastructure.Data.Configurations;

public sealed class MilestoneConfiguration : IEntityTypeConfiguration<Milestone>
{
    public void Configure(EntityTypeBuilder<Milestone> builder)
    {
        builder.ToTable("Milestones");

        builder.HasOne<Project>()
            .WithMany()
            .HasForeignKey(x => x.ProjectId)
            .OnDelete(DeleteBehavior.Cascade);

        // SQLite filter syntax; review this filter if the database provider changes.
        builder.HasIndex(x => x.ProjectId)
            .IsUnique()
            .HasDatabaseName("IX_Milestones_ProjectId_SystemGenerated")
            .HasFilter("\"IsSystemGenerated\" = 1");
    }
}
