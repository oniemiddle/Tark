using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

using Tark.Domain.Entities.Projects;
using Tark.Domain.Entities.WorkItems;
using Tark.Infrastructure.Data.Configurations.Conventions;

namespace Tark.Infrastructure.Data.Configurations.WorkItems;

public sealed class IssueSequenceConfiguration
    : IEntityTypeConfiguration<IssueSequence>
{
    public void Configure(EntityTypeBuilder<IssueSequence> builder)
    {
        builder.ConfigureEntity("IssueSequences");

        builder.HasOne<Project>()
            .WithMany()
            .HasForeignKey(sequence => sequence.ProjectId)
            .OnDelete(DeleteBehavior.Cascade);

        builder.HasOne<Issue>()
            .WithMany()
            .HasForeignKey(sequence => sequence.IssueId)
            .OnDelete(DeleteBehavior.Cascade);

        builder.HasIndex(sequence => new
        {
            sequence.ProjectId,
            sequence.Sequence
        })
            .IsUnique()
            .HasFilter("\"DeletedAt\" IS NULL");

        builder.HasIndex(sequence => sequence.IssueId)
            .IsUnique()
            .HasFilter("\"DeletedAt\" IS NULL");
    }
}
