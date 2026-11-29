using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Tark.Domain.Entities;

namespace Tark.Infrastructure.Data.Configurations;

public sealed class TaskItemConfiguration : IEntityTypeConfiguration<TaskItem>
{
    public void Configure(EntityTypeBuilder<TaskItem> builder)
    {
        builder.ToTable("TaskItems");

        builder.HasOne<Phase>()
            .WithMany()
            .HasForeignKey(x => x.PhaseId)
            .OnDelete(DeleteBehavior.Cascade);

        builder.Ignore(x => x.PlannedStart);
        builder.Ignore(x => x.PlannedEnd);
        builder.OwnsOne(x => x.PlannedPeriod, period =>
        {
            period.Property(x => x.Start)
                .HasColumnName("PlannedStart");
            period.Property(x => x.End)
                .HasColumnName("PlannedEnd");
        });
        builder.Navigation(x => x.PlannedPeriod)
            .IsRequired(false);

        builder.HasMany<TaskItem>("_predecessors")
            .WithMany()
            .UsingEntity<Dictionary<string, object>>(
                "TaskItemPredecessor",
                right => right
                    .HasOne<TaskItem>()
                    .WithMany()
                    .HasForeignKey("PredecessorId")
                    .OnDelete(DeleteBehavior.Cascade),
                left => left
                    .HasOne<TaskItem>()
                    .WithMany()
                    .HasForeignKey("TaskItemId")
                    .OnDelete(DeleteBehavior.Cascade),
                join =>
                {
                    join.ToTable("TaskItemPredecessors");
                    join.HasKey("TaskItemId", "PredecessorId");
                });
        builder.Navigation("_predecessors")
            .UsePropertyAccessMode(PropertyAccessMode.Field);

        builder.OwnsMany<TaskItem.SubTask>(
            "_subTasks",
            subTasks =>
            {
                subTasks.ToTable("TaskSubTasks");

                var ownerRelationship = subTasks.WithOwner()
                    .HasForeignKey("TaskItemId");
                ownerRelationship.Metadata.DeleteBehavior = DeleteBehavior.Cascade;

                subTasks.Property<Guid>("Id");
                subTasks.HasKey("TaskItemId", "Id");
                subTasks.Property<string>("Name").IsRequired();
                subTasks.Property<bool>("IsCompleted");
            });
        builder.Navigation("_subTasks")
            .UsePropertyAccessMode(PropertyAccessMode.Field);
    }
}
