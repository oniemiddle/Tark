using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

using Tark.Domain.Entities.Planning;
using Tark.Domain.Entities.WorkItems;
using Tark.Infrastructure.Data.Configurations.Conventions;

namespace Tark.Infrastructure.Data.Configurations.Planning;

public sealed class ModuleIssueConfiguration
    : IEntityTypeConfiguration<ModuleIssue>
{
    public void Configure(EntityTypeBuilder<ModuleIssue> builder)
    {
        builder.ConfigureEntity("ModuleIssues");

        builder.HasOne<Module>()
            .WithMany()
            .HasForeignKey(link => link.ModuleId)
            .OnDelete(DeleteBehavior.Cascade);

        builder.HasOne<Issue>()
            .WithMany()
            .HasForeignKey(link => link.IssueId)
            .OnDelete(DeleteBehavior.Cascade);

        builder.HasIndex(link => new
        {
            link.ModuleId,
            link.IssueId
        })
            .IsUnique()
            .HasFilter("\"DeletedAt\" IS NULL");

        builder.HasIndex(link => link.IssueId);
    }
}
