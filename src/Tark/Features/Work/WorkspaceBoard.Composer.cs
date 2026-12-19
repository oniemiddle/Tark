using System.Collections.ObjectModel;

using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;

using Microsoft.Extensions.Logging;

using Tark.Application.DTOs;
using Tark.Application.UseCases.Cycles;
using Tark.Application.UseCases.Issues;
using Tark.Application.UseCases.Modules;
using Tark.Domain.Enums;

namespace Tark.ViewModels;

public sealed partial class WorkspaceBoard
{
    private int _optionsLoad;

    [ObservableProperty] public partial IssueDetails? Details { get; private set; }
    [ObservableProperty] public partial bool ShowDetails { get; set; }

    partial void OnParentItemChanged(WorkRow? value)
    {
        if (Details is not null)
            Details.ParentId = value?.Item.Id;
    }

    [RelayCommand]
    private void OpenSection(string section)
    {
        if (Details is not { } details || section == "children" && !details.AllowChildren)
            return;
        details.Section = section;
        ShowDetails = true;
    }

    [RelayCommand]
    private void ShowDescription() => ShowDetails = false;

    public bool CreatingIssue => EditingIssue && _editing is null;
    public bool EditingExistingIssue => EditingIssue && _editing is not null;
    public bool IssueEditorOpen
    {
        get => EditorOpen && EditingIssue;
        set
        {
            if (EditingIssue)
                EditorOpen = value;
        }
    }
    public bool StandardEditorOpen
    {
        get => EditorOpen && !EditingIssue;
        set
        {
            if (!EditingIssue)
                EditorOpen = value;
        }
    }

    public IObservable<string?> CreateIssueLabel => IsDrafts ? Strings.Work_NewDraft : Strings.Work_CreateItem;
    public IReadOnlyList<WorkRow> Parents { get; private set; } = [];
    public ObservableCollection<LabelDto> SelectedLabels { get; } = [];

    [ObservableProperty] public partial string IssueKey { get; private set; } = "";
    [ObservableProperty] public partial bool CreateMore { get; set; }
    [ObservableProperty] public partial bool OptionsFailed { get; private set; }
    [ObservableProperty] public partial IssueOptions Options { get; private set; } = IssueOptions.Empty;
    [ObservableProperty] public partial IssueTypeDto? SelectedType { get; set; }
    [ObservableProperty] public partial WorkRow? ParentItem { get; set; }
    [ObservableProperty] public partial EstimateChoice? SelectedEstimate { get; set; }
    public ObservableCollection<CycleDto> SelectedCycles { get; } = [];
    public ObservableCollection<ModuleDto> SelectedModules { get; } = [];

    [RelayCommand]
    private void ClearEstimate() => SelectedEstimate = null;

    partial void OnEditorOpenChanged(bool value)
    {
        if (value && EditingIssue)
            LoadOptionsCommand.Execute(null);
        else
            LoadOptionsCommand.Cancel();
    }

    [RelayCommand(AllowConcurrentExecutions = true)]
    private async Task LoadOptionsAsync(CancellationToken token)
    {
        var load = ++_optionsLoad;
        Details = null;
        OptionsFailed = false;
        Options = IssueOptions.Empty;
        SelectedType = null;
        SelectedLabels.Clear();
        SelectedCycles.Clear();
        SelectedModules.Clear();
        SelectedEstimate = null;
        ParentItem = null;
        RefreshParents();
        if (SelectedProject is not { } project)
            return;

        var issue = EditingExistingIssue ? _editing : null;
        try
        {
            var options = await _dispatcher.SendAsync(new GetIssueOptionsQuery(project.WorkspaceId, project.Id), token);
            if (!IsCurrentLoad(load, token, project.Id, issue?.Id))
                return;

            if (issue is null)
            {
                Options = options;
                Details = new(project, null, IsDrafts, _rows, [], [], [], []);
                SelectedType = options.Types.FirstOrDefault();
                return;
            }

            var labels = await _dispatcher.SendAsync(new GetIssueLabelsQuery(issue.Id), token);
            var cycles = await _dispatcher.SendAsync(new GetIssueCyclesQuery(issue.Id), token);
            var modules = await _dispatcher.SendAsync(new GetIssueModulesQuery(issue.Id), token);
            var relations = await _dispatcher.SendAsync(new GetIssueRelationsQuery(issue.Id), token);
            var blockers = await _dispatcher.SendAsync(new GetIssueBlockersQuery(issue.Id), token);
            var blocking = await _dispatcher.SendAsync(new GetIssueBlockersQuery(issue.Id, BlocksTarget: true), token);
            var links = await _dispatcher.SendAsync(new GetIssueLinksQuery(issue.Id), token);
            if (!IsCurrentLoad(load, token, project.Id, issue.Id))
                return;

            Options = options;
            SelectedType = options.Types.FirstOrDefault(t => t.Id == issue.TypeId);
            var labelIds = labels.Select(l => l.Id).ToHashSet();
            foreach (var label in options.Labels.Where(l => labelIds.Contains(l.Id)))
                SelectedLabels.Add(label);
            var cycleIds = cycles.Select(c => c.Id).ToHashSet();
            foreach (var cycle in options.Cycles.Where(c => cycleIds.Contains(c.Id)))
                SelectedCycles.Add(cycle);
            var moduleIds = modules.Select(m => m.Id).ToHashSet();
            foreach (var module in options.Modules.Where(m => moduleIds.Contains(m.Id)))
                SelectedModules.Add(module);
            SelectedEstimate = options.Estimates.FirstOrDefault(e => e.Id == issue.EstimatePointId);
            ParentItem = Parents.FirstOrDefault(p => p.Item.Id == issue.ParentId);
            Details = new IssueDetails(project, issue, issue.IsDraft, _rows, relations, blockers, blocking, links);
            // Never turn an incomplete option list into implicit removals.
            if (SelectedLabels.Count != labelIds.Count || SelectedCycles.Count != cycleIds.Count
                || SelectedModules.Count != moduleIds.Count
                || SelectedEstimate?.Id != issue.EstimatePointId || ParentItem?.Item.Id != issue.ParentId)
                OptionsFailed = true;
        }
        catch (OperationCanceledException) when (token.IsCancellationRequested)
        {
        }
        catch (Exception error)
        {
            if (token.IsCancellationRequested || load != _optionsLoad)
                return;
            _logger.LogWarning(error, "Could not load work item options for project {ProjectId}.", project.Id);
            OptionsFailed = true;
        }
    }

    private bool IsCurrentLoad(int load, CancellationToken token, Guid projectId, Guid? issueId) =>
        !token.IsCancellationRequested && load == _optionsLoad && EditorOpen && EditingIssue
        && SelectedProject?.Id == projectId && _editing?.Id == issueId;

    private void PrepareNextItem()
    {
        ShowDetails = false;
        Details = new(SelectedProject!, null, IsDrafts, _rows, [], [], [], []);
        Name = "";
        DescriptionDocument = new(null);
        Start = "";
        Due = "";
        Priority = IssuePriority.None;
        SelectedState = AvailableStates.FirstOrDefault(s => s.Id == SelectedProject?.DefaultStateId);
        SelectedType = Options.Types.FirstOrDefault();
        SelectedLabels.Clear();
        SelectedCycles.Clear();
        SelectedModules.Clear();
        SelectedEstimate = null;
        ParentItem = null;
        RefreshParents();
    }

    private void RefreshParents()
    {
        var rows = _rows.Where(r => r.Project.Id == SelectedProject?.Id && !r.Item.IsDraft
            && (!r.Item.IsArchived || r.Item.Id == _editing?.ParentId)).ToArray();
        if (_editing is { } issue)
        {
            var excluded = new HashSet<Guid> { issue.Id };
            var expanded = true;
            while (expanded)
            {
                expanded = false;
                foreach (var row in rows)
                {
                    if (row.Item.ParentId is { } parentId && excluded.Contains(parentId) && excluded.Add(row.Item.Id))
                        expanded = true;
                }
            }
            rows = rows.Where(r => !excluded.Contains(r.Item.Id)).ToArray();
        }
        Parents = rows;
        OnPropertyChanged(nameof(Parents));
    }
}
