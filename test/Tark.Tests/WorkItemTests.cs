using Avalonia;
using Avalonia.Controls;
using Avalonia.Headless;
using Avalonia.Input;
using Avalonia.Threading;
using Avalonia.VisualTree;

using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging.Abstractions;

using Tark.Application;
using Tark.Application.DTOs;
using Tark.Application.UseCases.Cycles;
using Tark.Application.UseCases.EstimatePoints;
using Tark.Application.UseCases.Estimates;
using Tark.Application.UseCases.Issues;
using Tark.Application.UseCases.Modules;
using Tark.Application.UseCases.Projects;
using Tark.Application.UseCases.Workspaces;
using Tark.Domain.Entities.WorkItems;
using Tark.Domain.Enums;
using Tark.Infrastructure;
using Tark.Infrastructure.Data;
using Tark.Navigation;
using Tark.Services;
using Tark.ViewModels;
using Tark.Views;

using Xunit;

namespace Tark.Tests;

public sealed class WorkItemTests : IAsyncLifetime
{
    private sealed class TestPage : ViewModelBase;

    private readonly DirectoryInfo _directory = Directory.CreateTempSubdirectory("tark-test-");
    private ServiceProvider _services = null!;
    private UseCaseDispatcher _dispatcher = null!;
    private ProjectDto _project = null!;
    private WorkspaceBoard _board = null!;
    private PageHost _host = null!;

    public async Task InitializeAsync()
    {
        var config = new ConfigurationBuilder().AddInMemoryCollection(new Dictionary<string, string?>
        {
            ["ConnectionStrings:DefaultConnection"] = $"Data Source={_directory.FullName}/test.db;Pooling=False"
        }).Build();
        var services = new ServiceCollection();
        services.AddMediator();
        services.AddApplicationDependencies();
        services.AddInfrastructureDependencies(config);
        services.AddKeyedTransient<ViewModelBase, TestPage>("workspace");
        _services = services.BuildServiceProvider(validateScopes: true);
        await using var scope = _services.CreateAsyncScope();
        await scope.ServiceProvider.GetRequiredService<AppDbContext>().Database.MigrateAsync();
        _dispatcher = new(_services.GetRequiredService<IServiceScopeFactory>());
        var workspace = await _dispatcher.SendAsync(new CreateWorkspaceCommand(new("Local", "local", null, null)));
        _project = await _dispatcher.SendAsync(new CreateProjectCommand(
            new(workspace.Id, "Example", "EX", null, null, null, null)));
        _host = new(new PageResolver(_services), NullLogger<PageHost>.Instance);
        Assert.True(_host.NavigateTo("workspace/your-work"));
        _board = new(_host, _dispatcher, NullLogger<WorkspaceBoard>.Instance);
        _board.SetProjects(workspace.Id, [_project]);
        await _board.RefreshCommand.ExecuteAsync(null);
    }

    public async Task DisposeAsync()
    {
        _board?.Dispose();
        _host?.Dispose();
        if (_services is not null)
            await _services.DisposeAsync();
        _directory.Delete(recursive: true);
    }

    private Task<IssueDto> Create(string name) => _dispatcher.SendAsync(new CreateIssueCommand(
        new(_project.Id, null, null, null, name, null, null, null, IssuePriority.None, null, null, null))).AsTask();

    private WorkRow Row(Guid id) => _board.Items.Single(r => r.Item.Id == id);

    private async Task<IssueDetails> Edit(Guid id)
    {
        await _board.RefreshCommand.ExecuteAsync(null);
        await _board.EditItemCommand.ExecuteAsync(Row(id));
        await _board.LoadOptionsCommand.ExecutionTask!;
        Assert.False(_board.OptionsFailed);
        return Assert.IsType<IssueDetails>(_board.Details);
    }

    [Fact]
    public async Task EditorKeepsParentStateEstimateAndMultiplePlansIndependent()
    {
        var parent = await Create("Parent");
        foreach (var i in new[] { 1, 2 })
        {
            await _dispatcher.SendAsync(new CreateCycleCommand(new(_project.Id, $"Sprint {i}", null, null, null, i)));
            await _dispatcher.SendAsync(new CreateModuleCommand(new(_project.Id, $"Module {i}", null, null, null, ModuleStatus.Planned, i)));
        }
        var estimate = await _dispatcher.SendAsync(new CreateEstimateCommand(new(_project.Id, "Size", EstimateType.Points, null)));
        var point = await _dispatcher.SendAsync(new CreateEstimatePointCommand(new(estimate.Id, 1, 3, "Small")));
        await _board.RefreshCommand.ExecuteAsync(null);
        _board.CreateCommand.Execute(null);
        await _board.LoadOptionsCommand.ExecutionTask!;
        _board.Name = "Child";
        _board.ParentItem = Row(parent.Id);
        _board.SelectedEstimate = Assert.Single(_board.Options.Estimates);
        foreach (var cycle in _board.Options.Cycles)
            _board.SelectedCycles.Add(cycle);
        foreach (var module in _board.Options.Modules)
            _board.SelectedModules.Add(module);
        await _board.SaveCommand.ExecuteAsync(null);
        Assert.Null(_board.ErrorMessage);
        var id = _board.Items.Single(r => r.Item.Name == "Child").Item.Id;
        await Edit(id);
        Assert.Equal(2, _board.SelectedCycles.Count);
        Assert.Equal(2, _board.SelectedModules.Count);
        Assert.Equal(point.Id, _board.SelectedEstimate?.Id);
        var state = _board.AvailableStates.Single(s => s.Group == StateGroup.Started);
        _board.SelectedState = state;
        _board.Name = "Renamed";
        await _board.SaveCommand.ExecuteAsync(null);
        Assert.Null(_board.ErrorMessage);
        await Edit(id);
        Assert.Equal(parent.Id, _board.ParentItem?.Item.Id);
        Assert.Equal(state.Id, _board.SelectedState?.Id);
        Assert.Equal(2, _board.SelectedCycles.Count);
        Assert.Equal(2, _board.SelectedModules.Count);
        _board.SelectedCycles.RemoveAt(0);
        _board.SelectedModules.Clear();
        _board.ClearEstimateCommand.Execute(null);
        await _board.SaveCommand.ExecuteAsync(null);
        await Edit(id);
        Assert.Single(_board.SelectedCycles);
        Assert.Empty(_board.SelectedModules);
        Assert.Null(_board.SelectedEstimate);
    }

    [Fact]
    public async Task DetailEditsAreStagedAndDetachKeepsDescendants()
    {
        var issue = await Create("Parent");
        var other = await Create("Other");
        var details = await Edit(issue.Id);
        details.ChildName = "Ignored";
        details.AddChildCommand.Execute(null);
        _board.EditorOpen = false;
        details = await Edit(issue.Id);
        Assert.Empty(details.Children);
        details.ChildName = "Child";
        details.AddChildCommand.Execute(null);
        details.LinkUrl = "https://example.org/";
        details.AddLinkCommand.Execute(null);
        details.Target = Row(other.Id);
        details.ConnectCommand.Execute(null);
        await _board.SaveCommand.ExecuteAsync(null);
        Assert.Null(_board.ErrorMessage);
        var child = _board.Items.Single(r => r.Item.ParentId == issue.Id);
        var grandchild = await _dispatcher.SendAsync(new AddSubIssueCommand(child.Item.Id, "Grandchild"));
        details = await Edit(issue.Id);
        Assert.Equal([0, 1], details.Children.Select(c => c.Depth));
        details.DetachCommand.Execute(details.Children[0]);
        Assert.Empty(details.Children);
        details.RemoveLinkCommand.Execute(Assert.Single(details.Links));
        details.DisconnectCommand.Execute(Assert.Single(details.Connections));
        await _board.SaveCommand.ExecuteAsync(null);
        Assert.Null(_board.ErrorMessage);
        Assert.Null(Row(child.Item.Id).Item.ParentId);
        Assert.Equal(child.Item.Id, Row(grandchild.Id).Item.ParentId);
        details = await Edit(issue.Id);
        Assert.Empty(details.Connections);
        Assert.Empty(details.Links);
    }

    [Fact]
    public async Task BlockerCycleRollsBackTitleAndChildCreation()
    {
        var first = await Create("First");
        var second = await Create("Second");
        await _dispatcher.SendAsync(new AddIssueBlockerCommand(second.Id, first.Id));
        var details = await Edit(first.Id);
        _board.Name = "Must roll back";
        details.ChildName = "Must roll back too";
        details.AddChildCommand.Execute(null);
        details.Section = "dependencies";
        details.Target = Row(second.Id);
        details.ConnectCommand.Execute(null);
        await _board.SaveCommand.ExecuteAsync(null);
        Assert.True(_board.EditorOpen);
        Assert.NotNull(_board.ErrorMessage);
        var all = await _dispatcher.SendAsync(new GetIssuesQuery(_project.Id));
        Assert.Equal(2, all.Count);
        Assert.Equal("First", all.Single(r => r.Id == first.Id).Name);
        Assert.Empty(await _dispatcher.SendAsync(new GetIssueBlockersQuery(first.Id)));
    }

    [Fact]
    public async Task ActionsUpdateBoardAndRequireConfirmationBeforeDelete()
    {
        var item = await Create("Visible");
        var child = await _dispatcher.SendAsync(new AddSubIssueCommand(item.Id, "Child"));
        await _board.RefreshCommand.ExecuteAsync(null);
        _board.Layout = "board";
        _board.Query = "Vis";
        async Task Apply(WorkAction action)
        {
            _board.SelectActionRowCommand.Execute(Row(item.Id));
            await _board.ApplyActionCommand.ExecuteAsync(action);
            Assert.Null(_board.ActionError);
        }

        await Apply(WorkAction.Toggle);
        Assert.True(Assert.Single(Assert.Single(_board.Groups).Rows).Item.IsCompleted);
        await Apply(WorkAction.Toggle);
        Assert.False(Row(item.Id).Item.IsCompleted);
        _board.SelectActionRowCommand.Execute(Row(item.Id));
        _board.NextState = _board.ActionStates.Single(s => s.Group == StateGroup.Started);
        await _board.ApplyActionCommand.ExecuteAsync(WorkAction.Move);
        Assert.Equal(StateGroup.Started, Row(item.Id).State?.Group);
        await Apply(WorkAction.Archive);
        Assert.Empty(_board.Items);
        _board.Filter = "archived";
        await Apply(WorkAction.Archive);
        Assert.Empty(_board.Items);
        _board.Filter = "all";
        await Apply(WorkAction.Delete);
        Assert.True(_board.ConfirmingDelete);
        Assert.NotNull(await _dispatcher.SendAsync(new GetIssueQuery(item.Id)));
        await _board.ApplyActionCommand.ExecuteAsync(WorkAction.Delete);
        Assert.Null(await _dispatcher.SendAsync(new GetIssueQuery(item.Id)));
        var remaining = await _dispatcher.SendAsync(new GetIssueQuery(child.Id));
        Assert.NotNull(remaining);
        Assert.Null(remaining.ParentId);
    }

    [Fact]
    public async Task DraftCanBePublishedWithItsBlockerAndThenUnblocked()
    {
        var other = await Create("Dependency");
        Assert.True(_host.NavigateTo("workspace/drafts"));
        _board.CreateCommand.Execute(null);
        await _board.LoadOptionsCommand.ExecutionTask!;
        _board.Name = "Draft";
        await _board.SaveCommand.ExecuteAsync(null);
        var id = Assert.Single(_board.Items).Item.Id;
        var details = await Edit(id);
        Assert.False(details.AllowChildren);
        details.Section = "dependencies";
        details.Target = Assert.Single(details.Targets);
        details.ConnectCommand.Execute(null);
        await _board.SaveCommand.ExecuteAsync(true);
        Assert.False(_board.IsDrafts);
        Assert.False(Row(id).Item.IsDraft);
        details = await Edit(id);
        var blocker = Assert.Single(details.Connections);
        Assert.Equal(other.Id, blocker.Edge.TargetId);
        Assert.Equal(IssueRelationType.BlockedBy, blocker.Edge.Type);
        details.DisconnectCommand.Execute(blocker);
        await _board.SaveCommand.ExecuteAsync(null);
        Assert.Empty(await _dispatcher.SendAsync(new GetIssueBlockersQuery(id)));
    }

    [Fact]
    public async Task InvalidInputsAndMissingMembershipDoNotPartiallySave()
    {
        var issue = await Create("Original");
        var details = await Edit(issue.Id);
        _board.Start = "2026-12-20";
        _board.Due = "2026-12-19";
        await _board.SaveCommand.ExecuteAsync(null);
        Assert.NotNull(_board.ErrorMessage);
        Assert.True(_board.EditorOpen);
        _board.Due = "";
        details.LinkUrl = "file:///C:/local";
        details.AddLinkCommand.Execute(null);
        Assert.True(details.InvalidLink);
        Assert.Empty(details.Links);
        await _board.SaveCommand.ExecuteAsync(null);
        Assert.NotNull(_board.ErrorMessage);
        _board.EditorOpen = false;
        var cycle = await _dispatcher.SendAsync(new CreateCycleCommand(new(_project.Id, "First", null, null, null, 0)));
        var create = new CreateIssueCommand(new(_project.Id, null, null, null, "Invalid", null, null, null,
            IssuePriority.None, null, null, null)) { CycleIds = [cycle.Id, Guid.NewGuid()] };
        await Assert.ThrowsAsync<KeyNotFoundException>(() => _dispatcher.SendAsync(create).AsTask());
        Assert.Equal(issue.Id, Assert.Single(await _dispatcher.SendAsync(new GetIssuesQuery(_project.Id))).Id);
    }

    [Fact]
    public async Task CreateWithExistingAndNewChildrenBothDependencyDirectionsAndLinks()
    {
        var existing = await Create("Candidate");
        var nested = await _dispatcher.SendAsync(new AddSubIssueCommand(existing.Id, "Nested"));
        var before = await Create("Before");
        var after = await Create("After");
        await _board.RefreshCommand.ExecuteAsync(null);
        _board.CreateCommand.Execute(null);
        await _board.LoadOptionsCommand.ExecutionTask!;
        _board.Name = "New parent";
        _board.CreateMore = true;
        _board.OpenSectionCommand.Execute("children");
        var details = Assert.IsType<IssueDetails>(_board.Details);
        Assert.DoesNotContain(details.Candidates, r => r.Item.Id == nested.Id);
        details.Existing = Row(existing.Id);
        details.AttachCommand.Execute(null);
        Assert.Equal([0, 1], details.Children.Select(r => r.Depth));
        Assert.DoesNotContain(details.Candidates, r => r.Item.Id == existing.Id);
        details.ChildMode = "new";
        details.ChildName = "Fresh child";
        details.AddChildCommand.Execute(null);
        _board.OpenSectionCommand.Execute("dependencies");
        details.Target = Row(before.Id);
        details.ConnectCommand.Execute(null);
        details.Direction = "blocks";
        details.Target = Row(after.Id);
        details.Section = "relations";
        Assert.Null(details.Target);
        details.RevealPendingInput();
        Assert.Equal("dependencies", details.Section);
        Assert.Equal(after.Id, details.Target?.Item.Id);
        details.ConnectCommand.Execute(null);
        Assert.Equal(2, details.VisibleConnections.Count());
        _board.OpenSectionCommand.Execute("relations");
        Assert.Empty(details.VisibleConnections);
        details.Target = Row(existing.Id);
        details.ConnectCommand.Execute(null);
        _board.OpenSectionCommand.Execute("links");
        details.LinkUrl = "https://example.org";
        details.AddLinkCommand.Execute(null);
        var page = Path.Combine(_directory.FullName, "Local note.md");
        await File.WriteAllTextAsync(page, "Hello");
        details.AddFile(page);
        await _board.SaveCommand.ExecuteAsync(null);
        Assert.Null(_board.ErrorMessage);
        Assert.True(_board.CreatingIssue);
        Assert.False(_board.ShowDetails);
        Assert.Null(_board.Details!.GetChanges());
        _board.EditorOpen = false;
        var id = _board.Items.Single(r => r.Item.Name == "New parent").Item.Id;
        Assert.Equal(id, Row(existing.Id).Item.ParentId);
        Assert.Equal(existing.Id, Row(nested.Id).Item.ParentId);
        details = await Edit(id);
        Assert.Equal(2, details.ChildCount);
        Assert.Equal(2, details.DependencyCount);
        Assert.Equal(1, details.RelationCount);
        Assert.Equal(2, details.Links.Count);
        Assert.Equal(page, Assert.Single(details.Links, l => l.Local).LocalPath);
        Assert.Equal(id, Assert.Single(await _dispatcher.SendAsync(new GetIssueBlockersQuery(after.Id))).BlockedById);
        details.DisconnectCommand.Execute(Assert.Single(details.Connections, r => r.Edge.BlocksTarget));
        await _board.SaveCommand.ExecuteAsync(null);
        Assert.Empty(await _dispatcher.SendAsync(new GetIssueBlockersQuery(after.Id)));
        Assert.Equal(before.Id, Assert.Single(await _dispatcher.SendAsync(new GetIssueBlockersQuery(id))).BlockedById);
    }

    [Fact]
    public async Task AttachingAnAncestorOrAlreadyParentedItemRollsBackTheWholeSave()
    {
        var root = await Create("Root");
        var child = await _dispatcher.SendAsync(new AddSubIssueCommand(root.Id, "Child"));
        var free = await Create("Free");
        var details = await Edit(child.Id);
        Assert.DoesNotContain(details.Candidates, row => row.Item.Id == root.Id);
        await Assert.ThrowsAsync<InvalidSubIssueException>(() =>
            _dispatcher.SendAsync(new AttachSubIssueCommand(child.Id, root.Id)).AsTask());
        Assert.Null((await _dispatcher.SendAsync(new GetIssueQuery(root.Id)))!.ParentId);
        _board.EditorOpen = false;
        _board.CreateCommand.Execute(null);
        await _board.LoadOptionsCommand.ExecutionTask!;
        _board.Name = "Stale save";
        details = _board.Details!;
        details.Existing = Row(free.Id);
        details.AttachCommand.Execute(null);
        details.DetachCommand.Execute(Assert.Single(details.Children));
        Assert.Null(details.GetChanges());
        details.Existing = Row(free.Id);
        details.AttachCommand.Execute(null);
        await _dispatcher.SendAsync(new AttachSubIssueCommand(root.Id, free.Id));
        await _board.SaveCommand.ExecuteAsync(null);
        Assert.True(_board.EditorOpen);
        Assert.NotNull(_board.ErrorMessage);
        Assert.Equal(root.Id, (await _dispatcher.SendAsync(new GetIssueQuery(free.Id)))!.ParentId);
        Assert.Equal(3, (await _dispatcher.SendAsync(new GetIssuesQuery(_project.Id))).Count);
    }

    [Fact]
    public async Task HeadlessViewsRenderListBoardAndDetails()
    {
        var issue = await Create("Test");
        await _dispatcher.SendAsync(new AddSubIssueCommand(issue.Id, "Nested"));
        await _dispatcher.SendAsync(new AddIssueLinkCommand(new(issue.Id, "Example", "https://example.org")));
        var details = await Edit(issue.Id);
        _board.EditorOpen = false;
        AppBuilder.Configure<Avalonia.Application>().UseHeadless(new AvaloniaHeadlessPlatformOptions())
            .UseArcApp().SetupWithoutStarting();
        var window = new Window { Width = 1100, Height = 720 };
        try
        {
            var surface = new WorkSurface { DataContext = _board };
            window.Content = surface;
            window.Show();
            window.UpdateLayout();
            Assert.Contains(surface.GetVisualDescendants().OfType<TextBlock>(), t => t.Text == "Test");
            var rowButton = surface.GetVisualDescendants().OfType<Button>()
                .First(b => b.Command == _board.EditItemCommand && b.CommandParameter == Row(issue.Id));
            var menu = TKCode.Arc.ContextMenu.GetMenu(rowButton);
            Assert.NotNull(menu);
            var bounds = rowButton.Bounds;
            void RightClick(Control control)
            {
                var point = control.TranslatePoint(new Point(10, 10), window)!.Value;
                window.MouseDown(point, MouseButton.Right);
                window.MouseUp(point, MouseButton.Right);
                Dispatcher.UIThread.RunJobs();
            }
            RightClick(rowButton);
            window.UpdateLayout();
            Assert.True(menu.IsOpen);
            var states = Assert.Single(menu.Items.OfType<TKCode.Arc.MenuEntry>(), entry => entry.HasSubmenu);
            Assert.Equal(_board.States.Count, states.Items.Count);
            Assert.All(menu.Items.OfType<TKCode.Arc.MenuEntry>(), entry => Assert.False(string.IsNullOrWhiteSpace(entry.Header?.ToString())));
            Assert.Equal(bounds, rowButton.Bounds);
            menu.Close();
            Assert.False(menu.IsOpen);
            void Press(Key key, KeyModifiers modifiers = KeyModifiers.None) =>
                rowButton.RaiseEvent(new KeyEventArgs { RoutedEvent = InputElement.KeyDownEvent, Key = key, KeyModifiers = modifiers });
            Press(Key.Delete);
            Press(Key.Delete);
            Assert.True(_board.ConfirmingDelete);
            Press(Key.Escape);
            Assert.Null(_board.ActionRow);
            Press(Key.Enter, KeyModifiers.Control);
            Dispatcher.UIThread.RunJobs();
            Assert.False(_board.EditorOpen);
            Assert.True(Row(issue.Id).Item.IsCompleted);
            _board.Layout = "board";
            window.UpdateLayout();
            Assert.Contains(surface.GetVisualDescendants().OfType<TextBlock>(), t => t.Text == "Test");
            var card = surface.GetVisualDescendants().OfType<Button>()
                .First(b => b.IsEffectivelyVisible && b.Command == _board.EditItemCommand && b.CommandParameter == Row(issue.Id));
            var cardMenu = TKCode.Arc.ContextMenu.GetMenu(card);
            Assert.NotNull(cardMenu);
            var originalSize = card.Bounds;
            RightClick(card);
            Assert.True(cardMenu.IsOpen);
            Assert.Equal(originalSize, card.Bounds);
            cardMenu.Close();
            var pane = new IssueDetailsPane { DataContext = details };
            window.Content = pane;
            window.UpdateLayout();
            Assert.True(pane.Bounds.Height > 0);
            Assert.Contains(pane.GetVisualDescendants().OfType<TKCode.Arc.Button>(),
                b => b.Command == details.DetachCommand && b.CommandParameter is ChildRow);
            var editor = new IssueEditor { DataContext = _board };
            window.Content = editor;
            _board.EditorOpen = true;
            Dispatcher.UIThread.RunJobs();
            window.UpdateLayout();
            var dialog = editor.FindControl<TKCode.Arc.Dialog>("EditorDialog");
            Assert.NotNull(dialog?.Surface);
            Assert.True(dialog.IsOpen);
            var root = editor.FindControl<Grid>("Root")!;
            var editorMenu = TKCode.Arc.ContextMenu.GetMenu(root);
            Assert.NotNull(editorMenu);
            RightClick(root);
            Assert.True(editorMenu.IsOpen);
            var groups = editorMenu.Items.OfType<TKCode.Arc.MenuEntry>().Where(entry => entry.HasSubmenu).ToArray();
            Assert.Equal([2, 2, 5], groups.Select(group => group.Items.Count));
            void KeyStroke(PhysicalKey key)
            {
                window.KeyPressQwerty(key, RawInputModifiers.None);
                window.KeyReleaseQwerty(key, RawInputModifiers.None);
                Dispatcher.UIThread.RunJobs();
            }
            KeyStroke(PhysicalKey.Home);
            KeyStroke(PhysicalKey.ArrowRight);
            KeyStroke(PhysicalKey.ArrowDown);
            KeyStroke(PhysicalKey.Enter);
            Assert.False(editorMenu.IsOpen);
            Assert.True(_board.ShowDetails);
            Assert.Equal("new", _board.Details!.ChildMode);
            Dispatcher.UIThread.RunJobs();
            window.UpdateLayout();
            Assert.Contains(dialog.Surface.GetVisualDescendants().OfType<IssueDetailsPane>(),
                d => d.IsEffectivelyVisible && d.Bounds.Width > 200);
            _board.OpenSectionCommand.Execute("links");
            window.UpdateLayout();
            Assert.Equal(2, dialog.Surface.GetVisualDescendants().OfType<TKCode.Arc.Input>()
                .Count(i => i.IsEffectivelyVisible && i.Bounds is { Height: > 15, Width: > 80 }));
            _board.EditorOpen = false;
            Dispatcher.UIThread.RunJobs();
        }
        finally
        {
            window.Close();
        }
    }
}

public sealed class DomainTests
{
    [Theory]
    [InlineData("file:///C:/test")]
    [InlineData("javascript:void(0)")]
    [InlineData("https://user:pass@example.org")]
    [InlineData("relative/path")]
    public void ExternalLinksRejectUnsafeSchemesAndCredentials(string url) =>
        Assert.False(LinkRow.IsWebUrl(url));

    [Fact]
    public void CompletedTimeIsStableUntilReopened()
    {
        var issue = new Issue(Guid.NewGuid(), 1, "Example");
        var now = DateTimeOffset.UtcNow;
        var state = Guid.NewGuid();
        issue.ChangeState(state, StateGroup.Completed, now);
        issue.ChangeState(state, StateGroup.Completed, now.AddHours(1));
        Assert.Equal(now, issue.CompletedAt);
        issue.ChangeState(Guid.NewGuid(), StateGroup.Unstarted, now.AddHours(2));
        Assert.Null(issue.CompletedAt);
        Assert.Throws<InvalidOperationException>(() => issue.SetParent(issue.Id));
    }
}
