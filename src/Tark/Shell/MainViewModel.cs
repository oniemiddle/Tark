using System.ComponentModel;

using CommunityToolkit.Mvvm.Input;

using Microsoft.Extensions.Logging;

using R3;

using Tark.Application.DTOs;
using Tark.Application.Interfaces;
using Tark.Application.UseCases.Projects;
using Tark.Navigation;
using Tark.Services;

using TKCode.Arc.Icons.Lucide;

namespace Tark.ViewModels;

public sealed partial class MainViewModel(
    PageHost pageHost,
    WorkspaceContext workspace,
    WorkspaceBoard board,
    IUseCaseDispatcher dispatcher,
    ILogger<MainViewModel> logger) : ViewModelBase, IDisposable
{
    public PageHost PageHost { get; } = pageHost;
    public WorkspaceContext Workspace { get; } = workspace;
    public WorkspaceBoard Board { get; } = board;

    public async Task InitializeAsync(StartupStateDto state, CancellationToken token = default)
    {
        Workspace.PropertyChanged -= OnWorkspaceChanged;
        Board.ProjectCreated -= OnProjectCreated;
        await Workspace.InitializeAsync(state.Workspaces, state.LastWorkspaceId, token);
        if (PageHost.SidebarSections.Count == 0)
        {
            PageHost.SidebarSections.Add(new()
            {
                Children =
                [
                    new(Strings.MainView_Home, "home") { Icon = LucideIconKind.House },
                    new(Strings.MainView_Drafts, "workspace/drafts") { Icon = LucideIconKind.FilePenLine },
                    new(Strings.MainView_YourWork, "workspace/your-work") { Icon = LucideIconKind.BriefcaseBusiness },
                    new(Strings.MainView_Stickies, "workspace/stickies") { Icon = LucideIconKind.StickyNote }
                ]
            });
            PageHost.SidebarSections.Add(new(Strings.MainView_Workspace)
            {
                IsCollapsible = true,
                Children =
                [
                    new(Strings.MainView_Projects, "workspace/projects") { Icon = LucideIconKind.Layers },
                    new(Strings.MainView_More, "workspace/more") { Icon = LucideIconKind.Ellipsis }
                ]
            });
            PageHost.SidebarSections.Add(new(Strings.MainView_Projects) { IsCollapsible = true });
        }

        if (PageHost.CurrentPage is null && !PageHost.NavigateTo("home"))
            throw new InvalidOperationException("The home page is not registered.");

        Workspace.PropertyChanged += OnWorkspaceChanged;
        Board.ProjectCreated += OnProjectCreated;
        using var registration = token.Register(ReloadProjectsCommand.Cancel);
        await ReloadProjectsCommand.ExecuteAsync(null);
        token.ThrowIfCancellationRequested();
    }

    private void OnWorkspaceChanged(object? sender, PropertyChangedEventArgs args)
    {
        if (args.PropertyName != nameof(WorkspaceContext.Current))
            return;

        if (PageHost.CurrentPath.StartsWith("workspace/projects/", StringComparison.Ordinal))
            PageHost.NavigateTo("home");
        PageHost.ClearHistory();
        _ = ReloadProjectsCommand.ExecuteAsync(null);
    }

    [RelayCommand(AllowConcurrentExecutions = true)]
    private async Task ReloadProjectsAsync(CancellationToken token)
    {
        var section = new SidebarSectionViewModel(Strings.MainView_Projects) { IsCollapsible = true };
        PageHost.SidebarSections[^1] = section;
        Board.SetProjects(null, []);
        if (Workspace.Current is not { } current)
            return;

        IReadOnlyList<ProjectDto> projects;
        try
        {
            projects = await dispatcher.SendAsync(new GetProjectsQuery(current.Id), token);
        }
        catch (OperationCanceledException) when (token.IsCancellationRequested)
        {
            return;
        }
        catch (Exception error)
        {
            if (token.IsCancellationRequested)
                return;

            logger.LogWarning(error, "Cannot load projects for workspace {WorkspaceId}.", current.Id);
            PageHost.SidebarSections[^1] = section with
            {
                LoadFailed = true,
                Children = [new(Strings.MainView_LoadFailed, string.Empty) { IsEnabled = false }]
            };
            Board.SetProjects(null, []);
            return;
        }

        if (token.IsCancellationRequested)
            return;

        Board.SetProjects(current.Id, projects.Where(p => !p.IsArchived).ToArray());
        UpdateProjectSection(section);
        await Board.RefreshCommand.ExecuteAsync(null);
    }

    private void OnProjectCreated() => UpdateProjectSection(PageHost.SidebarSections[^1]);

    private void UpdateProjectSection(SidebarSectionViewModel section)
    {
        PageHost.SidebarSections[^1] = section with
        {
            Children = !Board.HasProjects
                ? [new(Strings.MainView_NoProjects, string.Empty) { IsEnabled = false }]
                : [.. Board.Projects.Select(CreateProjectItem)]
        };
    }

    private static SidebarItemViewModel CreateProjectItem(ProjectDto project)
    {
        var key = $"workspace/projects/{project.Id:D}";
        return new(Observable.Return<string?>(project.Name).AsSystemObservable(), key)
        {
            Icon = LucideIconKind.Box,
            Emoji = project.Emoji,
            Children =
            [
                new(Strings.MainView_Overview, $"{key}/overview") { Icon = LucideIconKind.LayoutDashboard },
                new(Strings.MainView_WorkItems, $"{key}/work-items") { Icon = LucideIconKind.CircleDashed },
                new(Strings.MainView_Cycles, $"{key}/cycles") { Icon = LucideIconKind.ChartPie },
                new(Strings.MainView_Modules, $"{key}/modules") { Icon = LucideIconKind.Boxes },
                new(Strings.MainView_Views, $"{key}/views") { Icon = LucideIconKind.Layers2 },
                new(Strings.MainView_Pages, $"{key}/pages") { Icon = LucideIconKind.FileText }
            ]
        };
    }

    public void Dispose()
    {
        Board.ProjectCreated -= OnProjectCreated;
        Workspace.PropertyChanged -= OnWorkspaceChanged;
        ReloadProjectsCommand.Cancel();
    }
}
