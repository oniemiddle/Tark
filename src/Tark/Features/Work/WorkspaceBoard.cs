using System.ComponentModel;

using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;

using Microsoft.Extensions.Logging;

using Tark.Application.DTOs;
using Tark.Application.Interfaces;
using Tark.Application.UseCases.Issues;
using Tark.Navigation;

namespace Tark.ViewModels;

public sealed partial class WorkspaceBoard : ViewModelBase, IDisposable
{
    private readonly PageHost _host;
    private readonly IUseCaseDispatcher _dispatcher;
    private readonly ILogger<WorkspaceBoard> _logger;
    private IReadOnlyList<WorkRow> _rows = [];
    private Guid? _workspaceId;

    public WorkspaceBoard(PageHost host, IUseCaseDispatcher dispatcher, ILogger<WorkspaceBoard> logger)
    {
        _host = host;
        _dispatcher = dispatcher;
        _logger = logger;
        _host.PropertyChanged += OnNavigation;
    }

    public IReadOnlyList<ProjectDto> Projects { get; private set; } = [];
    public IReadOnlyList<WorkflowState> States { get; private set; } = [];
    public IReadOnlyList<ProjectRow> ProjectRows { get; private set; } = [];
    public IReadOnlyList<WorkRow> Items { get; private set; } = [];
    public IReadOnlyList<WorkGroup> Groups { get; private set; } = [];
    public ProjectDto? Project { get; private set; }
    public bool HasProjects => Projects.Count > 0;
    public bool ShowProjects => _host.CurrentPath == "workspace/projects";
    public bool ShowOverview => Project is not null && Section == "overview";
    public bool ShowWork => Section is "your-work" or "work-items" or "drafts" or "views";
    public bool ShowPlaceholder => !ShowProjects && !ShowSummary && !ShowWork && !ShowPlanning;
    public bool IsDrafts => Section == "drafts";
    public bool IsHome => _host.CurrentPath == "home";
    public bool ShowSummary => IsHome || ShowOverview;
    public bool ShowStats => ShowSummary && HasProjects && !LoadFailed;
    public bool ShowFilters => ShowWork && HasProjects;
    public bool ShowBoard => ShowWork && Layout == "board";
    public bool ShowItems => (ShowSummary || ShowWork) && Items.Count > 0;
    public string? Description => ShowOverview ? Project?.Description : null;
    public bool HasDescription => !string.IsNullOrWhiteSpace(Description);
    public bool Filtered => !string.IsNullOrWhiteSpace(Query) || Filter != "all";
    public bool CanCreate => _workspaceId.HasValue && !ShowPlaceholder;
    public bool ProjectLoadFailed => _host.SidebarSections.LastOrDefault()?.LoadFailed == true;
    public bool IsEmpty => ShowPlaceholder || ShowProjects && ProjectRows.Count == 0
        || ShowPlanning && VisiblePlans.Count == 0
        || (ShowSummary || ShowWork) && Items.Count == 0 && !LoadFailed;

    public IObservable<string?> Title => ShowOverview && _host.SidebarTrail is [.., var parent, _] ? parent.Header
        : _host.SidebarTrail.LastOrDefault()?.Header ?? Strings.MainView_Workspace;
    public IObservable<string?> CreateLabel => ShowProjects || !HasProjects ? Strings.Work_NewProject
        : ShowPlanning ? Section == "cycles" ? Strings.Work_NewCycle : Strings.Work_NewModule
        : IsDrafts ? Strings.Work_NewDraft : Strings.Work_NewItem;
    public IObservable<string?> EmptyLabel => ProjectLoadFailed ? Strings.MainView_LoadFailed
        : ShowPlaceholder ? Strings.MainView_NotAvailable
        : PlanningFailed ? Strings.Work_PlanFailed
        : Filtered ? Strings.Work_EmptySearch
        : !HasProjects ? Strings.Work_CreateFirst
        : ShowPlanning ? Strings.Work_EmptyPlan
        : IsDrafts ? Strings.Work_NoDrafts : Strings.Work_Empty;
    public IReadOnlyList<WorkRow> ListItems => ShowBoard ? [] : Items;

    public string Section => _host.Segments.LastOrDefault() ?? "";
    public int Open { get; private set; }
    public int Completed { get; private set; }
    public int Overdue { get; private set; }
    public string Today => DateTime.Today.ToString("D", Strings.CurrentCulture);
    public event Action? ProjectCreated;

    [ObservableProperty] public partial bool LoadFailed { get; private set; }
    [ObservableProperty] public partial string Query { get; set; } = "";
    [ObservableProperty] public partial string Filter { get; set; } = "all";
    [ObservableProperty] public partial string Layout { get; set; } = "list";

    partial void OnQueryChanged(string value) => ApplyFilters();
    partial void OnFilterChanged(string value) => ApplyFilters();
    partial void OnLayoutChanged(string value) => ApplyFilters();

    internal void SetProjects(Guid? workspaceId, IReadOnlyList<ProjectDto> projects)
    {
        RefreshCommand.Cancel();
        ResetPage();
        _workspaceId = workspaceId;
        Projects = projects;
        _rows = [];
        States = [];
        LoadFailed = false;
        ApplyFilters();
        if (ShowPlanning)
            _ = LoadPlanningCommand.ExecuteAsync(null);
    }

    [RelayCommand(AllowConcurrentExecutions = true)]
    private async Task RefreshAsync(CancellationToken token)
    {
        if (_workspaceId is not { } id || !HasProjects)
            return;
        try
        {
            var data = await _dispatcher.SendAsync(new GetWorkspaceWorkQuery(id), token);
            if (token.IsCancellationRequested)
                return;
            var projects = Projects.ToDictionary(p => p.Id);
            States = data.States;
            var states = States.ToDictionary(s => s.Id);
            _rows = data.Items.Where(i => projects.ContainsKey(i.ProjectId))
                .OrderByDescending(i => i.LastChanged)
                .Select(i => new WorkRow(i, projects[i.ProjectId], states.GetValueOrDefault(i.StateId ?? Guid.Empty)))
                .ToArray();
            LoadFailed = false;
        }
        catch (Exception error)
        {
            if (token.IsCancellationRequested)
                return;
            _logger.LogWarning(error, "Failed to load work for workspace {WorkspaceId}.", id);
            LoadFailed = true;
        }
        ApplyFilters();
    }

    private void OnNavigation(object? sender, PropertyChangedEventArgs args)
    {
        if (args.PropertyName != nameof(PageHost.CurrentPath))
            return;
        ResetPage();
        Layout = Section == "views" ? "board" : "list";
        ApplyFilters();
        if (ShowPlanning)
            _ = LoadPlanningCommand.ExecuteAsync(null);
    }

    private void ResetPage()
    {
        CloseActions();
        ApplyActionCommand.Cancel();
        EditorOpen = false;
        LoadPlanningCommand.Cancel();
        PlanningItems = [];
        PlanningFailed = false;
        ClearFilters();
    }

    private void ApplyFilters()
    {
        CloseActions();
        Project = _host.Segments is ["workspace", "projects", var key, ..] && Guid.TryParse(key, out var id)
            ? Projects.FirstOrDefault(p => p.Id == id) : null;
        var term = Query?.Trim() ?? "";
        ProjectRows = ShowProjects ? FindProjects(term) : [];
        if (!ShowSummary && !ShowWork)
        {
            Items = [];
            Groups = [];
            OnPropertyChanged(string.Empty);
            return;
        }

        var rows = _rows.Where(r => r.Item.IsArchived == (Filter == "archived")
                && r.Item.IsDraft == IsDrafts && (Project is null || r.Project.Id == Project.Id))
            .Where(r => r.Matches(term)).ToArray();
        Open = rows.Count(r => r.IsOpen);
        Completed = rows.Count(r => r.Item.IsCompleted);
        Overdue = rows.Count(r => r.Overdue);
        Items = Filter switch
        {
            "open" => rows.Where(r => r.IsOpen).ToArray(),
            "done" => rows.Where(r => r.Item.IsCompleted).ToArray(),
            "overdue" => rows.Where(r => r.Overdue).ToArray(),
            _ => rows
        };
        if (ShowSummary && term.Length == 0)
            Items = Items.Take(10).ToArray();

        Groups = !ShowBoard ? [] : Items.GroupBy(r => (r.State?.Name, r.State?.Group))
            .OrderBy(group => group.First().State?.Sequence)
            .Select(group => new WorkGroup(group.Key.Name ?? "–", group.First().StateBrush, group.ToArray()))
            .ToArray();
        OnPropertyChanged(string.Empty);
    }

    private ProjectRow[] FindProjects(string term)
    {
        var issues = _rows.Where(r => !r.Item.IsDraft && !r.Item.IsArchived).ToLookup(r => r.Item.ProjectId);
        return Projects.Where(p => p.Name.Contains(term, StringComparison.OrdinalIgnoreCase)
                || p.Identifier.Contains(term, StringComparison.OrdinalIgnoreCase))
            .Select(p => new ProjectRow(p, issues[p.Id].Count(), issues[p.Id].Count(r => r.Item.IsCompleted)))
            .ToArray();
    }

    [RelayCommand]
    private void ClearFilters()
    {
        Query = "";
        Filter = "all";
    }

    [RelayCommand]
    private void OpenProject(ProjectRow row) => _host.NavigateTo($"workspace/projects/{row.Project.Id:D}/overview");

    [RelayCommand]
    private void ViewWork(string? filter)
    {
        var query = Query;
        if (_host.NavigateTo(Project is null ? "workspace/your-work" : $"workspace/projects/{Project.Id:D}/work-items"))
        {
            Query = query;
            Filter = filter ?? "all";
        }
    }

    [RelayCommand]
    private void ViewProjects() => _host.NavigateTo("workspace/projects");

    public void Dispose()
    {
        _host.PropertyChanged -= OnNavigation;
        ApplyActionCommand.Cancel();
        LoadOptionsCommand.Cancel();
        RefreshCommand.Cancel();
        LoadPlanningCommand.Cancel();
        EditItemCommand.Cancel();
    }
}
