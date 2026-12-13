using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Tark.Application;
using Tark.Application.DTOs;
using Tark.Application.Interfaces;
using Tark.Application.Interfaces.Queries;
using Tark.Application.UseCases.Issues;
using Tark.Application.UseCases.Projects;
using Tark.Application.UseCases.Setup;
using Tark.Application.UseCases.States;
using Tark.Application.UseCases.Workspaces;
using Tark.Bootstrap;
using Tark.Domain.Enums;
using Tark.Infrastructure.Data;
using Tark.Services;

namespace Tark.Tests;

public class ApplicationTests : IAsyncLifetime
{
    private readonly DirectoryInfo _root = Directory.CreateTempSubdirectory("tark-host-");
    private readonly Prompt _prompt = new();
    private ServiceProvider _services = null!;
    private IUseCaseDispatcher Dispatcher => _services.GetRequiredService<IUseCaseDispatcher>();

    private sealed class Prompt : ISetupPrompt
    {
        public Queue<SetupDto?> Answers { get; } = new();
        public List<string?> Errors { get; } = [];

        public Task<SetupDto?> ShowAsync(CancellationToken cancellationToken, string? errorCode = null)
        {
            Errors.Add(errorCode);
            return Task.FromResult(Answers.Dequeue());
        }
    }

    public async Task InitializeAsync()
    {
        var builder = Host.CreateEmptyApplicationBuilder(new HostApplicationBuilderSettings());
        var paths = new ApplicationPaths(_root.FullName);
        builder.Configuration["ConnectionStrings:DefaultConnection"] =
            new SqliteConnectionStringBuilder { DataSource = paths.DatabaseFile, Pooling = false }.ToString();
        builder.RegisterServices();
        builder.Services.AddSingleton<IApplicationPaths>(paths);
        builder.Services.AddSingleton<ISetupPrompt>(_prompt);
        _services = builder.Services.BuildServiceProvider(new ServiceProviderOptions
        {
            ValidateScopes = true, ValidateOnBuild = true
        });
        await using var scope = _services.CreateAsyncScope();
        await scope.ServiceProvider.GetRequiredService<AppDbContext>().Database.MigrateAsync();
    }

    public async Task DisposeAsync()
    {
        await _services.DisposeAsync();
        _root.Delete(recursive: true);
    }

    [Fact]
    public async Task StartupCanCancelRetryAndRecoverFromDeletedWorkspace()
    {
        var startup = _services.GetRequiredService<ApplicationStartup>();
        _prompt.Answers.Enqueue(null);
        Assert.Null(await startup.RunAsync((_, _) => throw new InvalidOperationException()));
        Assert.False(await Dispatcher.SendAsync(new IsSetupCompletedQuery()));
        _prompt.Answers.Enqueue(new SetupDto(" "));
        _prompt.Answers.Enqueue(new SetupDto("My Space"));
        var model = await startup.RunAsync((_, _) => throw new InvalidOperationException());
        Assert.NotNull(model);
        Assert.Equal("workspace.name_required", _prompt.Errors.Last());
        Assert.Equal("home", model.PageHost.CurrentPath);
        var first = Assert.Single(model.Workspace.Workspaces);
        Assert.Equal("my-space", first.Slug);
        Assert.True(await Dispatcher.SendAsync(new IsSetupCompletedQuery()));
        Assert.True(await Dispatcher.SendAsync(new DeleteWorkspaceCommand(first.Id)));
        _prompt.Answers.Enqueue(new SetupDto("Replacement"));
        await startup.RunAsync((_, _) => throw new InvalidOperationException());
        Assert.Equal("Replacement", model.Workspace.Current?.Name);
    }

    [Fact]
    public async Task SetupQueryDoesNotWriteAndFailedInsertRollsBackSettings()
    {
        await using var scope = _services.CreateAsyncScope();
        var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();
        Assert.False(await Dispatcher.SendAsync(new IsSetupCompletedQuery()));
        Assert.False(await db.ApplicationSettings.AnyAsync());
        await db.Database.ExecuteSqlRawAsync(
            "CREATE TRIGGER reject BEFORE INSERT ON Workspaces BEGIN SELECT RAISE(ABORT, 'reject'); END");
        await Assert.ThrowsAsync<DbUpdateException>(() =>
            Dispatcher.SendAsync(new CompleteSetupCommand(new SetupDto("First"))).AsTask());
        Assert.False(await db.ApplicationSettings.AnyAsync());
        Assert.False(await db.Workspaces.AnyAsync());
    }

    [Fact]
    public async Task WorkspaceSelectionIsRestoredAndFallsBackWhenDeleted()
    {
        var a = await CreateWorkspace("A");
        var b = await CreateWorkspace("B");
        var workspace = _services.GetRequiredService<WorkspaceContext>();
        await workspace.InitializeAsync();
        Assert.Equal(a.Id, workspace.Current?.Id);
        workspace.Current = b;
        var restored = ActivatorUtilities.CreateInstance<WorkspaceContext>(_services);
        await restored.InitializeAsync();
        Assert.Equal(b.Id, restored.Current?.Id);
        await Dispatcher.SendAsync(new DeleteWorkspaceCommand(b.Id));
        await restored.InitializeAsync();
        Assert.Equal(a.Id, restored.Current?.Id);
    }

    [Fact]
    public async Task IssueWorkflowAndSequenceAreConsistentAcrossRequests()
    {
        var workspace = await CreateWorkspace("First");
        var project = await CreateProject(workspace.Id);
        var issue = await CreateIssue(project.Id);
        Assert.Equal(project.DefaultStateId, issue.StateId);
        Assert.True(await Dispatcher.SendAsync(new CompleteIssueCommand(issue.Id)));
        var completed = await Dispatcher.SendAsync(new GetIssueQuery(issue.Id));
        Assert.NotNull(completed?.CompletedAt);
        var child = await Dispatcher.SendAsync(new AddSubIssueCommand(issue.Id, "child"));
        Assert.True(child.IsCompleted);
        Assert.Equal(issue.SequenceId + 1, child.SequenceId);
        Assert.True(await Dispatcher.SendAsync(new ReopenIssueCommand(issue.Id)));
        Assert.Null((await Dispatcher.SendAsync(new GetIssueQuery(issue.Id)))?.CompletedAt);
        Assert.True(await Dispatcher.SendAsync(new MoveIssueStateCommand(issue.Id, completed.StateId)));
        Assert.True((await Dispatcher.SendAsync(new GetIssueQuery(issue.Id)))?.IsCompleted);
        var state = new StateUpdateDto("Reclassified", null, "#123456", 3, StateGroup.Started, false, false);
        Assert.True(await Dispatcher.SendAsync(new UpdateStateCommand(completed.StateId!.Value, state)));
        Assert.All(await Dispatcher.SendAsync(new GetIssuesQuery(project.Id)), i => Assert.False(i.IsCompleted));
        var invalid = await Dispatcher.TrySendAsync(new MoveIssueStateCommand(issue.Id, Guid.NewGuid()));
        Assert.Equal("issue.invalid_state", invalid.ErrorCode);
        var page = await Dispatcher.TrySendAsync(new GetIssuePageQuery(new GetIssuesQuery(project.Id), Limit: 501));
        Assert.Equal("issue.invalid_page", page.ErrorCode);
    }

    [Fact]
    public async Task WorkspaceFailureRollsBackProjectsThenSuccessHidesDependents()
    {
        var workspace = await CreateWorkspace("Workspace");
        var project = await CreateProject(workspace.Id);
        var issue = await CreateIssue(project.Id);
        await using var scope = _services.CreateAsyncScope();
        var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();
        await db.Database.ExecuteSqlRawAsync(
            "CREATE TRIGGER reject BEFORE UPDATE ON Workspaces BEGIN SELECT RAISE(ABORT, 'reject'); END");
        await Assert.ThrowsAsync<DbUpdateException>(() =>
            Dispatcher.SendAsync(new DeleteWorkspaceCommand(workspace.Id)).AsTask());
        Assert.NotNull(await Dispatcher.SendAsync(new GetIssueQuery(issue.Id)));
        Assert.True(await db.States.AnyAsync());
        await db.Database.ExecuteSqlRawAsync("DROP TRIGGER reject");
        Assert.True(await Dispatcher.SendAsync(new DeleteWorkspaceCommand(workspace.Id)));
        Assert.False(await db.Projects.AnyAsync());
        Assert.False(await db.Issues.AnyAsync());
        Assert.False(await db.IssueSequences.AnyAsync());
        Assert.False(await db.States.AnyAsync());
        Assert.NotNull((await db.Issues.IgnoreQueryFilters().SingleAsync()).DeletedAt);
    }

    [Fact]
    public async Task DispatcherDisposesEachRequestScope()
    {
        var builder = Host.CreateEmptyApplicationBuilder(new HostApplicationBuilderSettings());
        builder.RegisterServices();
        var instances = new List<Probe>();
        builder.Services.AddScoped<IWorkspaceQueries>(_ =>
        {
            var probe = new Probe();
            instances.Add(probe);
            return probe;
        });
        await using var provider = builder.Services.BuildServiceProvider(validateScopes: true);
        var dispatcher = provider.GetRequiredService<IUseCaseDispatcher>();
        await dispatcher.SendAsync(new GetWorkspacesQuery());
        Assert.True(Assert.Single(instances).Disposed);
        await dispatcher.SendAsync(new GetWorkspacesQuery());
        Assert.Equal(2, instances.Count);
        Assert.True(instances[1].Disposed);
    }

    private sealed class Probe : IWorkspaceQueries, IAsyncDisposable
    {
        public bool Disposed { get; private set; }
        public Task<IReadOnlyList<WorkspaceDto>> ListAsync(CancellationToken token) =>
            Task.FromResult<IReadOnlyList<WorkspaceDto>>([]);
        public Task<WorkspaceDto?> FindAsync(Guid id, CancellationToken token) => throw new NotSupportedException();

        public ValueTask DisposeAsync()
        {
            Disposed = true;
            return ValueTask.CompletedTask;
        }
    }

    private ValueTask<WorkspaceDto> CreateWorkspace(string name) =>
        Dispatcher.SendAsync(new CreateWorkspaceCommand(new WorkspaceCreateDto(name, name, null, null)));

    private ValueTask<ProjectDto> CreateProject(Guid id) =>
        Dispatcher.SendAsync(new CreateProjectCommand(new ProjectCreateDto(id, "Project", "APP", null, null, null, null)));

    private ValueTask<IssueDto> CreateIssue(Guid id) =>
        Dispatcher.SendAsync(new CreateIssueCommand(new IssueCreateDto(id, null, null, null, "Issue",
            null, null, null, default, null, null, null)));
}
