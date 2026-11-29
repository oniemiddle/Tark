using Microsoft.EntityFrameworkCore;
using Tark.Domain.Entities;

namespace Tark.Infrastructure.Data;

public class AppDbContext(DbContextOptions<AppDbContext> options) : DbContext(options)
{
    public DbSet<Project> Projects => Set<Project>();

    public DbSet<Milestone> Milestones => Set<Milestone>();

    public DbSet<Phase> Phases => Set<Phase>();

    public DbSet<TaskItem> TaskItems => Set<TaskItem>();

    public DbSet<Risk> Risks => Set<Risk>();

    public DbSet<Issue> Issues => Set<Issue>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);
        modelBuilder.ApplyConfigurationsFromAssembly(typeof(AppDbContext).Assembly);
    }
}
