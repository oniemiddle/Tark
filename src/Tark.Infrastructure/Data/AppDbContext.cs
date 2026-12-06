using System.Linq.Expressions;

using Microsoft.EntityFrameworkCore;

using Tark.Domain.Common;
using Tark.Domain.Entities.Documents;
using Tark.Domain.Entities.Planning;
using Tark.Domain.Entities.Projects;
using Tark.Domain.Entities.Risks;
using Tark.Domain.Entities.Workflow;
using Tark.Domain.Entities.WorkItems;
using Tark.Domain.Entities.Workspaces;

namespace Tark.Infrastructure.Data;

public class AppDbContext(
    DbContextOptions<AppDbContext> options,
    TimeProvider timeProvider) : DbContext(options)
{
    public DbSet<Workspace> Workspaces => Set<Workspace>();

    public DbSet<Project> Projects => Set<Project>();

    public DbSet<ProjectIdentifier> ProjectIdentifiers => Set<ProjectIdentifier>();

    public DbSet<State> States => Set<State>();

    public DbSet<IssueType> IssueTypes => Set<IssueType>();

    public DbSet<Estimate> Estimates => Set<Estimate>();

    public DbSet<EstimatePoint> EstimatePoints => Set<EstimatePoint>();

    public DbSet<Label> Labels => Set<Label>();

    public DbSet<Issue> Issues => Set<Issue>();

    public DbSet<IssueLabel> IssueLabels => Set<IssueLabel>();

    public DbSet<IssueBlocker> IssueBlockers => Set<IssueBlocker>();

    public DbSet<IssueRelation> IssueRelations => Set<IssueRelation>();

    public DbSet<IssueSequence> IssueSequences => Set<IssueSequence>();

    public DbSet<IssueVersion> IssueVersions => Set<IssueVersion>();

    public DbSet<IssueDescriptionVersion> IssueDescriptionVersions => Set<IssueDescriptionVersion>();

    public DbSet<IssueLink> IssueLinks => Set<IssueLink>();

    public DbSet<Description> Descriptions => Set<Description>();

    public DbSet<Cycle> Cycles => Set<Cycle>();

    public DbSet<CycleIssue> CycleIssues => Set<CycleIssue>();

    public DbSet<Module> Modules => Set<Module>();

    public DbSet<ModuleIssue> ModuleIssues => Set<ModuleIssue>();

    public DbSet<ModuleLink> ModuleLinks => Set<ModuleLink>();

    public DbSet<Risk> Risks => Set<Risk>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);
        modelBuilder.ApplyConfigurationsFromAssembly(
            typeof(AppDbContext).Assembly);
        ApplySoftDeleteQueryFilters(modelBuilder);
    }

    public override int SaveChanges()
    {
        ApplyTimestampsAndSoftDelete();
        return base.SaveChanges();
    }

    public override int SaveChanges(bool acceptAllChangesOnSuccess)
    {
        ApplyTimestampsAndSoftDelete();
        return base.SaveChanges(acceptAllChangesOnSuccess);
    }

    public override Task<int> SaveChangesAsync(
        CancellationToken cancellationToken = default)
    {
        ApplyTimestampsAndSoftDelete();
        return base.SaveChangesAsync(cancellationToken);
    }

    public override Task<int> SaveChangesAsync(
        bool acceptAllChangesOnSuccess,
        CancellationToken cancellationToken = default)
    {
        ApplyTimestampsAndSoftDelete();
        return base.SaveChangesAsync(
            acceptAllChangesOnSuccess,
            cancellationToken);
    }

    private void ApplyTimestampsAndSoftDelete()
    {
        var now = timeProvider.GetUtcNow();

        foreach (var entry in ChangeTracker.Entries<Entity>())
        {
            switch (entry.State)
            {
                case EntityState.Added:
                    entry.Property(nameof(Entity.CreatedAt))
                        .CurrentValue = now;
                    entry.Property(nameof(Entity.UpdatedAt))
                        .CurrentValue = now;
                    break;

                case EntityState.Modified:
                    entry.Property(nameof(Entity.CreatedAt))
                        .IsModified = false;
                    entry.Property(nameof(Entity.UpdatedAt))
                        .CurrentValue = now;
                    break;

                case EntityState.Deleted:
                    entry.State = EntityState.Modified;
                    entry.Property(nameof(Entity.DeletedAt))
                        .CurrentValue = now;
                    entry.Property(nameof(Entity.UpdatedAt))
                        .CurrentValue = now;
                    break;
            }
        }
    }

    private static void ApplySoftDeleteQueryFilters(
        ModelBuilder modelBuilder)
    {
        foreach (var entityType in modelBuilder.Model.GetEntityTypes())
        {
            if (entityType.ClrType.IsAbstract ||
                !typeof(Entity).IsAssignableFrom(entityType.ClrType))
            {
                continue;
            }

            var parameter = Expression.Parameter(
                entityType.ClrType,
                "entity");
            var deletedAt = Expression.Call(
                typeof(EF),
                nameof(EF.Property),
                [typeof(DateTimeOffset?)],
                parameter,
                Expression.Constant(nameof(Entity.DeletedAt)));
            var body = Expression.Equal(
                deletedAt,
                Expression.Constant(null, typeof(DateTimeOffset?)));

            modelBuilder.Entity(entityType.ClrType)
                .HasQueryFilter(Expression.Lambda(body, parameter));
        }
    }
}
