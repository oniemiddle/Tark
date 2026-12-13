using System.Collections.ObjectModel;

using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using Microsoft.Extensions.Logging;

using Tark.Application.DTOs;
using Tark.Application.UseCases.Issues;
using Tark.Domain.Enums;

namespace Tark.ViewModels;

public sealed partial class WorkspaceBoard
{
    public bool CreatingIssue => EditingIssue && _editing is null;
    public bool ComposerOpen
    {
        get => EditorOpen && CreatingIssue;
        set
        {
            if (CreatingIssue)
                EditorOpen = value;
        }
    }
    public bool StandardEditorOpen
    {
        get => EditorOpen && !CreatingIssue;
        set
        {
            if (!CreatingIssue)
                EditorOpen = value;
        }
    }

    public IObservable<string?> CreateIssueLabel => IsDrafts ? Strings.Work_NewDraft : Strings.Work_CreateItem;
    public IReadOnlyList<WorkRow> Parents { get; private set; } = [];
    public ObservableCollection<LabelDto> SelectedLabels { get; } = [];

    [ObservableProperty] public partial bool CreateMore { get; set; }
    [ObservableProperty] public partial bool OptionsFailed { get; private set; }
    [ObservableProperty] public partial IssueOptions Options { get; private set; } = new([], [], [], []);
    [ObservableProperty] public partial IssueTypeDto? SelectedType { get; set; }
    [ObservableProperty] public partial WorkRow? ParentItem { get; set; }
    [ObservableProperty] public partial CycleDto? SelectedCycle { get; set; }
    [ObservableProperty] public partial ModuleDto? SelectedModule { get; set; }

    partial void OnEditorOpenChanged(bool value)
    {
        if (value && CreatingIssue)
            LoadOptionsCommand.Execute(null);
        else
            LoadOptionsCommand.Cancel();
    }

    [RelayCommand(AllowConcurrentExecutions = true)]
    private async Task LoadOptionsAsync(CancellationToken token)
    {
        OptionsFailed = false;
        SelectedType = null;
        SelectedLabels.Clear();
        SelectedCycle = null;
        SelectedModule = null;
        ParentItem = null;
        Options = new([], [], [], []);
        RefreshParents();
        if (SelectedProject is not { } project)
            return;

        try
        {
            var options = await _dispatcher.SendAsync(new GetIssueOptionsQuery(project.WorkspaceId, project.Id), token);
            if (token.IsCancellationRequested)
                return;

            Options = options;
            SelectedType = options.Types.FirstOrDefault();
        }
        catch (Exception error)
        {
            if (token.IsCancellationRequested)
                return;
            _logger.LogWarning(error, "Could not load work item options for project {ProjectId}.", project.Id);
            OptionsFailed = true;
        }
    }

    private void PrepareNextItem()
    {
        Name = "";
        NewDescription = new(null);
        Start = "";
        Due = "";
        Priority = IssuePriority.None;
        SelectedState = AvailableStates.FirstOrDefault(s => s.Id == SelectedProject?.DefaultStateId);
        SelectedLabels.Clear();
        SelectedCycle = null;
        SelectedModule = null;
        ParentItem = null;
        RefreshParents();
    }

    private void RefreshParents()
    {
        Parents = _rows.Where(r => r.Project.Id == SelectedProject?.Id && !r.Item.IsDraft).ToArray();
        OnPropertyChanged(nameof(Parents));
    }
}
