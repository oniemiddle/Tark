using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

using Tark.Domain;

namespace Tark.Infrastructure.Data.Configurations;

public sealed class ApplicationSettingsConfiguration
    : IEntityTypeConfiguration<ApplicationSettings>
{
    public void Configure(
        EntityTypeBuilder<ApplicationSettings> builder)
    {
        builder.ToTable("ApplicationSettings");

        builder.HasKey(x => x.Id);

        builder.Property(x => x.Id)
            .ValueGeneratedNever();

        builder.Property(x => x.DataDirectory)
            .IsRequired();

        builder.Property(x => x.Theme)
            .IsRequired()
            .HasMaxLength(32);

        builder.Property(x => x.IsSetupCompleted)
            .IsRequired();
    }
}
