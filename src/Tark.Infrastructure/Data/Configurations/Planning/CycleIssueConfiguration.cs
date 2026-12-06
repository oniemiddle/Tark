using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

using Tark.Domain.Entities.Planning;
using Tark.Domain.Entities.WorkItems;
using Tark.Infrastructure.Data.Configurations.Conventions;

namespace Tark.Infrastructure.Data.Configurations.Planning;

public sealed class CycleIssueConfiguration
    : IEntityTypeConfiguration<CycleIssue>
{
    public void Configure(EntityTypeBuilder<CycleIssue> builder)
    {
        builder.ConfigureEntity("CycleIssues");

        builder.HasOne<Cycle>()
            .WithMany()
            .HasForeignKey(link => link.CycleId)
            .OnDelete(DeleteBehavior.Cascade);

        builder.HasOne<Issue>()
            .WithMany()
            .HasForeignKey(link => link.IssueId)
            .OnDelete(DeleteBehavior.Cascade);

        builder.HasIndex(link => new
        {
            link.CycleId,
            link.IssueId
        })
            .IsUnique()
            .HasFilter("\"DeletedAt\" IS NULL");

        builder.HasIndex(link => link.IssueId);
    }
}
