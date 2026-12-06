using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

using Tark.Domain.Entities.Projects;
using Tark.Domain.Entities.Workflow;
using Tark.Domain.Entities.WorkItems;
using Tark.Infrastructure.Data.Configurations.Conventions;

namespace Tark.Infrastructure.Data.Configurations.WorkItems;

public sealed class IssueConfiguration
    : IEntityTypeConfiguration<Issue>
{
    public void Configure(EntityTypeBuilder<Issue> builder)
    {
        builder.ConfigureEntity("Issues");

        builder.Property(issue => issue.Name)
            .IsRequired()
            .HasMaxLength(500);
        builder.Property(issue => issue.DescriptionJson)
            .ConfigureJson();
        builder.Property(issue => issue.DescriptionHtml)
            .ConfigureJson();
        builder.Property(issue => issue.DescriptionStripped)
            .ConfigureJson();
        builder.Property(issue => issue.Priority)
            .ConfigureEnum();
        builder.Property(issue => issue.StartDate)
            .HasColumnType("TEXT");
        builder.Property(issue => issue.TargetDate)
            .HasColumnType("TEXT");
        builder.Property(issue => issue.SortOrder)
            .IsRequired();
        builder.Property(issue => issue.ExternalSource)
            .HasMaxLength(100);
        builder.Property(issue => issue.ExternalId)
            .HasMaxLength(200);

        builder.Ignore(issue => issue.IsCompleted);
        builder.Ignore(issue => issue.IsArchived);

        builder.HasOne<Project>()
            .WithMany()
            .HasForeignKey(issue => issue.ProjectId)
            .OnDelete(DeleteBehavior.Cascade);

        builder.HasOne<Issue>()
            .WithMany()
            .HasForeignKey(issue => issue.ParentId)
            .IsRequired(false)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne<State>()
            .WithMany()
            .HasForeignKey(issue => issue.StateId)
            .IsRequired(false)
            .OnDelete(DeleteBehavior.SetNull);

        builder.HasOne<IssueType>()
            .WithMany()
            .HasForeignKey(issue => issue.TypeId)
            .IsRequired(false)
            .OnDelete(DeleteBehavior.SetNull);

        builder.HasOne<EstimatePoint>()
            .WithMany()
            .HasForeignKey(issue => issue.EstimatePointId)
            .IsRequired(false)
            .OnDelete(DeleteBehavior.SetNull);

        builder.HasIndex(issue => new
        {
            issue.ProjectId,
            issue.SequenceId
        })
            .IsUnique()
            .HasFilter("\"DeletedAt\" IS NULL");

        builder.HasIndex(issue => issue.ParentId);
        builder.HasIndex(issue => issue.StateId);
        builder.HasIndex(issue => issue.TypeId);
        builder.HasIndex(issue => issue.EstimatePointId);
    }
}
