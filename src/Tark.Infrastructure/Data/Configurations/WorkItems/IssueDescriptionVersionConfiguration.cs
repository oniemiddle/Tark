using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

using Tark.Domain.Entities.Documents;
using Tark.Domain.Entities.WorkItems;
using Tark.Infrastructure.Data.Configurations.Conventions;

namespace Tark.Infrastructure.Data.Configurations.WorkItems;

public sealed class IssueDescriptionVersionConfiguration
    : IEntityTypeConfiguration<IssueDescriptionVersion>
{
    public void Configure(
        EntityTypeBuilder<IssueDescriptionVersion> builder)
    {
        builder.ConfigureEntity("IssueDescriptionVersions");

        builder.HasOne<Issue>()
            .WithMany()
            .HasForeignKey(version => version.IssueId)
            .OnDelete(DeleteBehavior.Cascade);

        builder.HasOne<Description>()
            .WithMany()
            .HasForeignKey(version => version.DescriptionId)
            .OnDelete(DeleteBehavior.Cascade);

        builder.HasIndex(version => new
        {
            version.IssueId,
            version.DescriptionId
        })
            .IsUnique()
            .HasFilter("\"DeletedAt\" IS NULL");

        builder.HasIndex(version => version.DescriptionId);
    }
}
