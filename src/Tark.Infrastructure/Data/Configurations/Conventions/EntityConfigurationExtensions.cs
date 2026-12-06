using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

using Tark.Domain.Common;
using Tark.Domain.Enums;

namespace Tark.Infrastructure.Data.Configurations.Conventions;

public static class EntityConfigurationExtensions
{
    public static EntityTypeBuilder<TEntity> ConfigureEntity<TEntity>(
        this EntityTypeBuilder<TEntity> builder,
        string tableName)
        where TEntity : Entity
    {
        builder.ToTable(tableName);
        builder.HasKey(entity => entity.Id);
        builder.Property(entity => entity.Id)
            .ValueGeneratedNever();
        builder.Property(entity => entity.CreatedAt)
            .IsRequired();
        builder.Property(entity => entity.UpdatedAt);
        builder.Property(entity => entity.DeletedAt);

        return builder;
    }

    public static PropertyBuilder<TEnum> ConfigureEnum<TEnum>(
        this PropertyBuilder<TEnum> builder)
        where TEnum : struct, Enum
    {
        return builder
            .HasConversion<string>()
            .HasMaxLength(32);
    }

    public static PropertyBuilder<string?> ConfigureJson(
        this PropertyBuilder<string?> builder)
    {
        return builder.HasColumnType("TEXT");
    }
}
