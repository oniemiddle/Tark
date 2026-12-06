using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

using Tark.Domain.Entities.Projects;
using Tark.Infrastructure.Data.Configurations.Conventions;

namespace Tark.Infrastructure.Data.Configurations.Projects;

public sealed class ProjectIdentifierConfiguration
    : IEntityTypeConfiguration<ProjectIdentifier>
{
    public void Configure(EntityTypeBuilder<ProjectIdentifier> builder)
    {
        builder.ConfigureEntity("ProjectIdentifiers");

        builder.Property(identifier => identifier.Identifier)
            .IsRequired()
            .HasMaxLength(12);

        builder.HasOne<Project>()
            .WithMany()
            .HasForeignKey(identifier => identifier.ProjectId)
            .OnDelete(DeleteBehavior.Cascade);

        builder.HasIndex(identifier => new
        {
            identifier.ProjectId,
            identifier.Identifier
        })
            .IsUnique()
            .HasFilter("\"DeletedAt\" IS NULL");
    }
}
