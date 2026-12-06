using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

using Tark.Domain.Entities.Projects;
using Tark.Domain.Entities.Workflow;
using Tark.Infrastructure.Data.Configurations.Conventions;

namespace Tark.Infrastructure.Data.Configurations.Workflow;

public sealed class IssueTypeConfiguration
    : IEntityTypeConfiguration<IssueType>
{
    public void Configure(EntityTypeBuilder<IssueType> builder)
    {
        builder.ConfigureEntity("IssueTypes");

        builder.Property(type => type.Name)
            .IsRequired()
            .HasMaxLength(100);
        builder.Property(type => type.Description)
            .HasMaxLength(1000);
        builder.Property(type => type.LogoPropsJson)
            .ConfigureJson();

        builder.HasOne<Project>()
            .WithMany()
            .HasForeignKey(type => type.ProjectId)
            .OnDelete(DeleteBehavior.Cascade);

        builder.HasIndex(type => new
        {
            type.ProjectId,
            type.Name
        })
            .IsUnique()
            .HasFilter("\"DeletedAt\" IS NULL");
    }
}
