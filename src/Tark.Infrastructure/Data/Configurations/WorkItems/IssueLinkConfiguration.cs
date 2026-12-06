using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

using Tark.Domain.Entities.WorkItems;
using Tark.Infrastructure.Data.Configurations.Conventions;

namespace Tark.Infrastructure.Data.Configurations.WorkItems;

public sealed class IssueLinkConfiguration
    : IEntityTypeConfiguration<IssueLink>
{
    public void Configure(EntityTypeBuilder<IssueLink> builder)
    {
        builder.ConfigureEntity("IssueLinks");

        builder.Property(link => link.Title)
            .IsRequired()
            .HasMaxLength(200);
        builder.Property(link => link.Url)
            .IsRequired()
            .HasMaxLength(1000);

        builder.HasOne<Issue>()
            .WithMany()
            .HasForeignKey(link => link.IssueId)
            .OnDelete(DeleteBehavior.Cascade);

        builder.HasIndex(link => link.IssueId);
    }
}
