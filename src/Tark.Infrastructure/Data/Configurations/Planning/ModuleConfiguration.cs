using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

using Tark.Domain.Entities.Planning;
using Tark.Domain.Entities.Projects;
using Tark.Infrastructure.Data.Configurations.Conventions;

namespace Tark.Infrastructure.Data.Configurations.Planning;

public sealed class ModuleConfiguration
    : IEntityTypeConfiguration<Module>
{
    public void Configure(EntityTypeBuilder<Module> builder)
    {
        builder.ConfigureEntity("Modules");

        builder.Property(module => module.Name)
            .IsRequired()
            .HasMaxLength(200);
        builder.Property(module => module.Description)
            .HasMaxLength(2000);
        builder.Property(module => module.StartDate)
            .HasColumnType("TEXT");
        builder.Property(module => module.TargetDate)
            .HasColumnType("TEXT");
        builder.Property(module => module.Status)
            .ConfigureEnum();

        builder.HasOne<Project>()
            .WithMany()
            .HasForeignKey(module => module.ProjectId)
            .OnDelete(DeleteBehavior.Cascade);

        builder.HasIndex(module => new
        {
            module.ProjectId,
            module.Name
        })
            .IsUnique()
            .HasFilter("\"DeletedAt\" IS NULL");
    }
}
