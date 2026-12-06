using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

using Tark.Domain.Entities.Workflow;
using Tark.Domain.Entities.WorkItems;
using Tark.Infrastructure.Data.Configurations.Conventions;

namespace Tark.Infrastructure.Data.Configurations.WorkItems;

public sealed class IssueLabelConfiguration
    : IEntityTypeConfiguration<IssueLabel>
{
    public void Configure(EntityTypeBuilder<IssueLabel> builder)
    {
        builder.ConfigureEntity("IssueLabels");

        builder.HasOne<Issue>()
            .WithMany()
            .HasForeignKey(link => link.IssueId)
            .OnDelete(DeleteBehavior.Cascade);

        builder.HasOne<Label>()
            .WithMany()
            .HasForeignKey(link => link.LabelId)
            .OnDelete(DeleteBehavior.Cascade);

        builder.HasIndex(link => new
        {
            link.IssueId,
            link.LabelId
        })
            .IsUnique()
            .HasFilter("\"DeletedAt\" IS NULL");

        builder.HasIndex(link => link.LabelId);
    }
}
