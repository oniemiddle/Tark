using System.Diagnostics;
using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Diagnostics;
using Tark.Application.UseCases.Issues;
using Tark.Domain.Entities.Planning;
using Tark.Domain.Entities.Projects;
using Tark.Domain.Entities.WorkItems;
using Tark.Domain.Entities.Workspaces;
using Tark.Infrastructure.Data;
using Tark.Infrastructure.Queries;
using Tark.Infrastructure.Repositories.Projects;
using Xunit.Abstractions;

namespace Tark.Infrastructure.Tests;

public class DatabaseTests(ITestOutputHelper output) : IDisposable
{
    private readonly DirectoryInfo _root = Directory.CreateTempSubdirectory("tark-sqlite-");
    private int _commands;

    private string FilePath(string name) => Path.Combine(_root.FullName, name);

    private AppDbContext Open(string name = "source.sqlite")
    {
        var connection = new SqliteConnectionStringBuilder { DataSource = FilePath(name), Pooling = false };
        var options = new DbContextOptionsBuilder<AppDbContext>()
            .UseSqlite(connection.ToString())
            .LogTo(_ => _commands++, [RelationalEventId.CommandExecuted])
            .Options;
        return new AppDbContext(options, TimeProvider.System);
    }

    [Fact]
    public async Task BackupIncludesCommittedDataAndNeverOverwritesAnotherDatabase()
    {
        await using var db = Open();
        await db.Database.MigrateAsync();
        await db.Database.OpenConnectionAsync();
        db.Workspaces.Add(new Workspace("Original", "original"));
        await db.SaveChangesAsync();
        var source = FilePath("source.sqlite");
        var target = FilePath("copy.sqlite");
        DatabaseInitializer.Import(source, target);
        db.Workspaces.Add(new Workspace("Second", "second"));
        await db.SaveChangesAsync();
        Assert.Throws<IOException>(() => DatabaseInitializer.Import(source, target));
        await using var copy = Open("copy.sqlite");
        Assert.Equal("Original", (await copy.Workspaces.SingleAsync()).Name);
        Assert.Equal(2, await db.Workspaces.CountAsync());
    }

    [Fact]
    public async Task InvalidSourceLeavesNoTarget()
    {
        await using var db = Open();
        await db.Database.ExecuteSqlRawAsync("CREATE TABLE Unrelated (Id INTEGER PRIMARY KEY)");
        var target = FilePath("copy.sqlite");
        Assert.Throws<InvalidDataException>(() => DatabaseInitializer.Import(FilePath("source.sqlite"), target));
        Assert.False(File.Exists(target));
        Assert.Empty(_root.GetFiles("*.tmp"));
    }

    [Fact]
    public async Task ExplicitConnectionSkipsLegacyDiscovery()
    {
        var paths = new ApplicationPaths(_root.FullName);
        await using var db = Open();
        var initializer = new DatabaseInitializer(paths, false);
        Assert.True(await initializer.InitializeAsync(db, (_, _) => throw new InvalidOperationException(), default));
        Assert.False(File.Exists(paths.DatabaseFile));
        Assert.Empty(await db.Database.GetPendingMigrationsAsync());
    }

    [Fact]
    public async Task FiltersIntersectAndProjectionDoesNotTrackRows()
    {
        await using var db = Open();
        await db.Database.MigrateAsync();
        var project = SeedProject(db);
        var cycle = new Cycle(project.Id, "Cycle");
        var module = new Module(project.Id, "Module");
        var parent = new Issue(project.Id, 1, "Parent");
        var child = new Issue(project.Id, 2, "Both", parent.Id);
        var other = new Issue(project.Id, 3, "Cycle only", parent.Id);
        var archived = new Issue(project.Id, 4, "Archived", parent.Id);
        archived.Archive(DateTimeOffset.UtcNow);
        db.AddRange(cycle, module, parent, child, other, archived,
            new CycleIssue(cycle.Id, child.Id), new ModuleIssue(module.Id, child.Id),
            new CycleIssue(cycle.Id, other.Id), new CycleIssue(cycle.Id, archived.Id),
            new ModuleIssue(module.Id, archived.Id));
        await db.SaveChangesAsync();
        db.ChangeTracker.Clear();

        var queries = new IssueQueries(db);
        var filter = new GetIssuesQuery(project.Id, cycle.Id, module.Id, parent.Id);
        Assert.Equal(child.Id, Assert.Single(await queries.ListAsync(filter, default)).Id);
        var page = new GetIssuePageQuery(filter with { IncludeArchived = true }, 1, 1);
        Assert.Equal(archived.Id, Assert.Single(await queries.PageAsync(page, default)).Id);
        Assert.Empty(await queries.ListAsync(filter with { ParentId = Guid.NewGuid() }, default));
        Assert.Empty(db.ChangeTracker.Entries());
    }

    [Theory]
    [InlineData(1000)]
    [InlineData(10000)]
    public async Task ProjectDeletionUsesFixedStatementCountAndRollsBack(int size)
    {
        await using var db = Open();
        await db.Database.MigrateAsync();
        var project = SeedProject(db);
        db.Issues.AddRange(Enumerable.Range(1, size).Select(i => new Issue(project.Id, i, $"Issue {i}")));
        await db.SaveChangesAsync();
        db.ChangeTracker.Clear();
        var deleter = new ProjectCascadeDeleter(db, TimeProvider.System);
        var queries = new IssueQueries(db);
        var page = new GetIssuePageQuery(new GetIssuesQuery(project.Id));
        await queries.PageAsync(page, default);
        _commands = 0;
        var timer = Stopwatch.StartNew();
        var results = await queries.PageAsync(page, default);
        timer.Stop();
        output.WriteLine($"Rows={size}, page SQL={_commands}, page ms={timer.Elapsed.TotalMilliseconds:F2}");
        Assert.Equal(50, results.Count);
        Assert.Equal(1, _commands);
        await using (var transaction = await db.Database.BeginTransactionAsync())
        {
            _commands = 0;
            timer.Restart();
            await deleter.DeleteAsync(project.Id, default);
            timer.Stop();
            output.WriteLine($"Rows={size}, delete SQL={_commands}, delete ms={timer.Elapsed.TotalMilliseconds:F2}");
            Assert.Equal(17, _commands);
            Assert.Empty(db.ChangeTracker.Entries());
            Assert.False(await db.Issues.AnyAsync());
            Assert.False(await db.Projects.AnyAsync());
            await transaction.RollbackAsync();
        }
        Assert.Equal(size, await db.Issues.CountAsync());
        Assert.True(await db.Projects.AnyAsync());
    }

    private static Project SeedProject(AppDbContext db)
    {
        var workspace = new Workspace("Workspace", "workspace");
        var project = new Project(workspace.Id, "Project", "PRJ");
        db.AddRange(workspace, project);
        return project;
    }

    public void Dispose() => _root.Delete(recursive: true);
}
