using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

using Tark.Domain.Entities.WorkItems;
using Tark.Infrastructure.Data.Configurations.Conventions;

namespace Tark.Infrastructure.Data.Configurations.WorkItems;

public sealed class IssueBlockerConfiguration
    : IEntityTypeConfiguration<IssueBlocker>
{
    public void Configure(EntityTypeBuilder<IssueBlocker> builder)
    {
        builder.ConfigureEntity("IssueBlockers");

        builder.HasOne<Issue>()
            .WithMany()
            .HasForeignKey(blocker => blocker.BlockId)
            .OnDelete(DeleteBehavior.Cascade);

        builder.HasOne<Issue>()
            .WithMany()
            .HasForeignKey(blocker => blocker.BlockedById)
            .OnDelete(DeleteBehavior.Cascade);

        builder.HasIndex(blocker => new
        {
            blocker.BlockId,
            blocker.BlockedById
        })
            .IsUnique()
            .HasFilter("\"DeletedAt\" IS NULL");

        builder.HasIndex(blocker => blocker.BlockedById);
    }
}
