using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

using Tark.Domain.Entities.Planning;
using Tark.Domain.Entities.Projects;
using Tark.Domain.Entities.Risks;
using Tark.Domain.Entities.WorkItems;
using Tark.Infrastructure.Data.Configurations.Conventions;

namespace Tark.Infrastructure.Data.Configurations.Risks;

public sealed class RiskConfiguration
    : IEntityTypeConfiguration<Risk>
{
    public void Configure(EntityTypeBuilder<Risk> builder)
    {
        builder.ConfigureEntity("Risks");

        builder.Property(risk => risk.Name)
            .IsRequired()
            .HasMaxLength(200);
        builder.Property(risk => risk.Description)
            .HasMaxLength(4000);
        builder.Property(risk => risk.Mitigation)
            .HasMaxLength(4000);
        builder.Property(risk => risk.DueDate)
            .HasColumnType("TEXT");
        builder.Property(risk => risk.Probability)
            .ConfigureEnum();
        builder.Property(risk => risk.Impact)
            .ConfigureEnum();
        builder.Property(risk => risk.Severity)
            .ConfigureEnum();
        builder.Property(risk => risk.Status)
            .ConfigureEnum();

        builder.HasOne<Project>()
            .WithMany()
            .HasForeignKey(risk => risk.ProjectId)
            .OnDelete(DeleteBehavior.Cascade);

        builder.HasOne<Issue>()
            .WithMany()
            .HasForeignKey(risk => risk.IssueId)
            .IsRequired(false)
            .OnDelete(DeleteBehavior.SetNull);

        builder.HasOne<Module>()
            .WithMany()
            .HasForeignKey(risk => risk.ModuleId)
            .IsRequired(false)
            .OnDelete(DeleteBehavior.SetNull);

        builder.HasOne<Cycle>()
            .WithMany()
            .HasForeignKey(risk => risk.CycleId)
            .IsRequired(false)
            .OnDelete(DeleteBehavior.SetNull);

        builder.HasIndex(risk => risk.ProjectId);
        builder.HasIndex(risk => risk.IssueId);
        builder.HasIndex(risk => risk.ModuleId);
        builder.HasIndex(risk => risk.CycleId);
    }
}
