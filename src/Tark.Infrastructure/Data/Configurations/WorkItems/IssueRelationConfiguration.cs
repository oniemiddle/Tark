using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

using Tark.Domain.Entities.WorkItems;
using Tark.Infrastructure.Data.Configurations.Conventions;

namespace Tark.Infrastructure.Data.Configurations.WorkItems;

public sealed class IssueRelationConfiguration
    : IEntityTypeConfiguration<IssueRelation>
{
    public void Configure(EntityTypeBuilder<IssueRelation> builder)
    {
        builder.ConfigureEntity("IssueRelations");

        builder.Property(relation => relation.RelationType)
            .ConfigureEnum();

        builder.HasOne<Issue>()
            .WithMany()
            .HasForeignKey(relation => relation.IssueId)
            .OnDelete(DeleteBehavior.Cascade);

        builder.HasOne<Issue>()
            .WithMany()
            .HasForeignKey(relation => relation.RelatedIssueId)
            .OnDelete(DeleteBehavior.Cascade);

        builder.HasIndex(relation => new
        {
            relation.IssueId,
            relation.RelatedIssueId,
            relation.RelationType
        })
            .IsUnique()
            .HasFilter("\"DeletedAt\" IS NULL");

        builder.HasIndex(relation => relation.RelatedIssueId);
    }
}
