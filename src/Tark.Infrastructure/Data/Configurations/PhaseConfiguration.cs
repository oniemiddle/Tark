using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Tark.Domain.Entities;

namespace Tark.Infrastructure.Data.Configurations;

public sealed class PhaseConfiguration : IEntityTypeConfiguration<Phase>
{
    public void Configure(EntityTypeBuilder<Phase> builder)
    {
        builder.ToTable("Phases");

        builder.HasOne<Milestone>()
            .WithMany()
            .HasForeignKey(x => x.MilestoneId)
            .IsRequired()
            .OnDelete(DeleteBehavior.Cascade);

        // SQLite filter syntax; review this filter if the database provider changes.
        builder.HasIndex(x => x.MilestoneId)
            .IsUnique()
            .HasDatabaseName("IX_Phases_MilestoneId_SystemGenerated")
            .HasFilter("\"IsSystemGenerated\" = 1");
    }
}
