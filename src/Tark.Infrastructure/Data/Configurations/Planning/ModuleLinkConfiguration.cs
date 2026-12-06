using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

using Tark.Domain.Entities.Planning;
using Tark.Infrastructure.Data.Configurations.Conventions;

namespace Tark.Infrastructure.Data.Configurations.Planning;

public sealed class ModuleLinkConfiguration
    : IEntityTypeConfiguration<ModuleLink>
{
    public void Configure(EntityTypeBuilder<ModuleLink> builder)
    {
        builder.ConfigureEntity("ModuleLinks");

        builder.Property(link => link.Title)
            .IsRequired()
            .HasMaxLength(200);
        builder.Property(link => link.Url)
            .IsRequired()
            .HasMaxLength(1000);

        builder.HasOne<Module>()
            .WithMany()
            .HasForeignKey(link => link.ModuleId)
            .OnDelete(DeleteBehavior.Cascade);

        builder.HasIndex(link => link.ModuleId);
    }
}
