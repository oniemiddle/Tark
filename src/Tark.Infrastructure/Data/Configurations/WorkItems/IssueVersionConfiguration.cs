using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

using Tark.Domain.Entities.WorkItems;
using Tark.Infrastructure.Data.Configurations.Conventions;

namespace Tark.Infrastructure.Data.Configurations.WorkItems;

public sealed class IssueVersionConfiguration
    : IEntityTypeConfiguration<IssueVersion>
{
    public void Configure(EntityTypeBuilder<IssueVersion> builder)
    {
        builder.ConfigureEntity("IssueVersions");

        builder.Property(version => version.Name)
            .IsRequired()
            .HasMaxLength(500);
        builder.Property(version => version.DescriptionJson)
            .ConfigureJson();
        builder.Property(version => version.PropertiesJson)
            .ConfigureJson();

        builder.HasOne<Issue>()
            .WithMany()
            .HasForeignKey(version => version.IssueId)
            .OnDelete(DeleteBehavior.Cascade);

        builder.HasIndex(version => new
        {
            version.IssueId,
            version.Version
        })
            .IsUnique()
            .HasFilter("\"DeletedAt\" IS NULL");
    }
}
