using System.Globalization;

using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;

using Microsoft.Extensions.Logging;

using R3;

using Tark.Application.DTOs;
using Tark.Application.UseCases.Cycles;
using Tark.Application.UseCases.Issues;
using Tark.Application.UseCases.Modules;
using Tark.Application.UseCases.Projects;
using Tark.Domain.Enums;

namespace Tark.ViewModels;

public sealed partial class WorkspaceBoard
{
    private enum EditorKind { Project, Issue, Module, Cycle }
    private EditorKind _kind;
    private IssueDto? _editing;

    [NotifyPropertyChangedFor(nameof(StandardEditorOpen), nameof(IssueEditorOpen))]
    [ObservableProperty] public partial bool EditorOpen { get; set; }
    [ObservableProperty] public partial string Name { get; set; } = "";
    [ObservableProperty] public partial string Identifier { get; set; } = "";
    [ObservableProperty] public partial string Notes { get; set; } = "";
    [ObservableProperty] public partial string Start { get; set; } = "";
    [ObservableProperty] public partial string Due { get; set; } = "";
    [ObservableProperty] public partial ProjectDto? SelectedProject { get; set; }
    [ObservableProperty] public partial WorkflowState? SelectedState { get; set; }
    [ObservableProperty] public partial IssuePriority Priority { get; set; }
    [NotifyPropertyChangedFor(nameof(ValidationMessage))]
    [ObservableProperty] public partial IObservable<string?>? ErrorMessage { get; private set; }
    public IObservable<string?> ValidationMessage => ErrorMessage ?? NoValidationError;
    private static readonly IObservable<string?> NoValidationError = Observable.Return<string?>(null).AsSystemObservable();

    public bool EditingDraft => _editing?.IsDraft == true;

    public bool EditingProject => _kind == EditorKind.Project;
    public bool EditingIssue => _kind == EditorKind.Issue;
    public bool CanChooseProject => EditingIssue && _editing is null && Project is null;
    [ObservableProperty] public partial IssueDescription? DescriptionDocument { get; private set; }
    public IReadOnlyList<WorkflowState> AvailableStates { get; private set; } = [];
    public IObservable<string?> EditorTitle => _kind switch
    {
        EditorKind.Project => Strings.Work_NewProject,
        EditorKind.Module => Strings.Work_NewModule,
        EditorKind.Cycle => Strings.Work_NewCycle,
        _ => _editing is null ? CreateLabel : Strings.Work_EditItem
    };

    partial void OnSelectedProjectChanged(ProjectDto? value)
    {
        AvailableStates = States.Where(s => s.ProjectId == value?.Id).ToArray();
        OnPropertyChanged(nameof(AvailableStates));
        SelectedState = AvailableStates.FirstOrDefault(s => s.Id == value?.DefaultStateId);
        if (IssueEditorOpen && _editing is null)
            LoadOptionsCommand.Execute(null);
    }

    [RelayCommand]
    private void Create()
    {
        EditItemCommand.Cancel();
        var kind = Section switch
        {
            "cycles" => EditorKind.Cycle,
            "modules" => EditorKind.Module,
            "projects" => EditorKind.Project,
            _ => HasProjects ? EditorKind.Issue : EditorKind.Project
        };
        OpenEditor(kind);
    }

    [RelayCommand(AllowConcurrentExecutions = true)]
    private async Task EditItemAsync(WorkRow row, CancellationToken token)
    {
        if (ApplyActionCommand.IsRunning || EditorOpen)
            return;
        try
        {
            var issue = await _dispatcher.SendAsync(new GetIssueQuery(row.Item.Id), token);
            if (!token.IsCancellationRequested && issue is not null && Projects.Any(p => p.Id == issue.ProjectId))
                OpenEditor(EditorKind.Issue, issue);
        }
        catch (Exception error)
        {
            if (token.IsCancellationRequested)
                return;
            _logger.LogWarning(error, "Cannot open work item {Id}.", row.Item.Id);
            LoadFailed = true;
            OnPropertyChanged(nameof(IsEmpty));
        }
    }

    private void OpenEditor(EditorKind kind, IssueDto? issue = null)
    {
        CloseActions();
        ShowDetails = false;
        Details = null;
        CreateMore = false;
        _kind = kind;
        _editing = issue;
        ErrorMessage = null;
        Name = issue?.Name ?? "";
        Identifier = "";
        Notes = "";
        DescriptionDocument = kind == EditorKind.Issue ? new IssueDescription(issue) : null;
        IssueKey = issue is not null && Projects.FirstOrDefault(p => p.Id == issue.ProjectId) is { } owner
            ? $"{owner.Identifier}-{issue.SequenceId}"
            : "";
        Start = issue?.StartDate?.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture) ?? "";
        Due = issue?.TargetDate?.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture) ?? "";
        Priority = issue?.Priority ?? IssuePriority.None;
        SelectedProject = issue is null ? Project ?? Projects.FirstOrDefault() : Projects.First(p => p.Id == issue.ProjectId);
        OnSelectedProjectChanged(SelectedProject);
        if (issue is not null)
            SelectedState = AvailableStates.FirstOrDefault(s => s.Id == issue.StateId);
        RefreshParents();
        OnPropertyChanged(string.Empty);
        EditorOpen = true;
    }

    private static bool ParseDate(string? text, out DateOnly? result)
    {
        result = null;
        if (string.IsNullOrWhiteSpace(text))
            return true;
        if (!DateOnly.TryParseExact(text.Trim(), "yyyy-MM-dd", CultureInfo.InvariantCulture, DateTimeStyles.None, out var date))
            return false;
        result = date;
        return true;
    }

    [RelayCommand]
    private async Task SaveAsync(bool? publish)
    {
        if (_workspaceId is not { } workspaceId || !EditorOpen || EditingIssue && LoadOptionsCommand.IsRunning)
            return;
        ErrorMessage = null;
        var name = Name?.Trim();
        var code = Identifier?.Trim().ToUpperInvariant();
        if (string.IsNullOrEmpty(name))
        {
            ShowDetails = false;
            ErrorMessage = Strings.Work_NameRequired;
        }
        else if (EditingProject && (string.IsNullOrEmpty(code) || code.Length > 12 ||
            code.Any(c => !char.IsAsciiLetterOrDigit(c) && c != '-')))
            ErrorMessage = Strings.Work_InvalidCode;
        else if (EditingProject && Projects.Any(p => string.Equals(p.Identifier, code, StringComparison.OrdinalIgnoreCase)))
            ErrorMessage = Strings.Work_DuplicateCode;
        else if (!EditingProject && SelectedProject is null)
            ErrorMessage = Strings.Work_ChooseProject;
        else if (EditingIssue && (OptionsFailed || Details is null))
            ErrorMessage = Strings.Work_OptionsError;
        else if (EditingIssue && Details is { HasPendingInput: true })
        {
            ShowDetails = true;
            Details.RevealPendingInput();
            ErrorMessage = Strings.Work_PendingDetail;
        }
        if (ErrorMessage is not null)
            return;
        if (!ParseDate(Start, out var start) || !ParseDate(Due, out var due) || start > due)
        {
            ErrorMessage = Strings.Work_InvalidDate;
            return;
        }

        var notes = string.IsNullOrWhiteSpace(Notes) ? null : Notes.Trim();
        var projectId = SelectedProject?.Id ?? Guid.Empty;
        ProjectDto? created = null;
        try
        {
            switch (_kind)
            {
                case EditorKind.Project:
                    created = await _dispatcher.SendAsync(new CreateProjectCommand(
                        new(workspaceId, name!, code!, notes, null, null, null)));
                    break;
                case EditorKind.Cycle:
                    await _dispatcher.SendAsync(new CreateCycleCommand(new(projectId, name!, notes, start, due, 0)));
                    break;
                case EditorKind.Module:
                    await _dispatcher.SendAsync(new CreateModuleCommand(new(projectId, name!, notes, start, due, ModuleStatus.Planned, 0)));
                    break;
                case EditorKind.Issue when _editing is { } issue:
                    var description = DescriptionDocument ?? new IssueDescription(null);
                    var update = new IssueUpdateDto(name!, description.Json, description.Html,
                        description.Text, Priority, start, due,
                        ParentId: ParentItem?.Item.Id, StateId: SelectedState?.Id, TypeId: SelectedType?.Id ?? issue.TypeId,
                        EstimatePointId: SelectedEstimate?.Id, Point: issue.Point, SortOrder: issue.SortOrder)
                    {
                        PublishDraft = issue.IsDraft && publish == true
                    };
                    var command = new UpdateIssueCommand(issue.Id, update)
                    {
                        Details = Details?.GetChanges(),
                        LabelIds = [.. SelectedLabels.Select(l => l.Id)],
                        CycleIds = [.. SelectedCycles.Select(c => c.Id)],
                        ModuleIds = [.. SelectedModules.Select(m => m.Id)]
                    };
                    if (!await _dispatcher.SendAsync(command))
                    {
                        ErrorMessage = Strings.Work_SaveFailed;
                        return;
                    }
                    break;
                case EditorKind.Issue:
                    var newDescription = DescriptionDocument ?? new IssueDescription(null);
                    await _dispatcher.SendAsync(new CreateIssueCommand(new(projectId, ParentItem?.Item.Id, SelectedState?.Id,
                        SelectedType?.Id, name!, null, newDescription.Html, newDescription.Text, Priority, start, due, SelectedEstimate?.Id)
                    { IsDraft = IsDrafts })
                    {
                        Details = Details?.GetChanges(),
                        LabelIds = [.. SelectedLabels.Select(l => l.Id)],
                        CycleIds = [.. SelectedCycles.Select(c => c.Id)],
                        ModuleIds = [.. SelectedModules.Select(m => m.Id)]
                    });
                    break;
            }
        }
        catch (InvalidSubIssueException)
        {
            OpenSection("children");
            ErrorMessage = Strings.Work_InvalidChild;
            return;
        }
        catch (BlockerCycleException)
        {
            OpenSection("dependencies");
            ErrorMessage = Strings.Work_BlockerCycle;
            return;
        }
        catch (Exception error)
        {
            _logger.LogWarning(error, "Unable to save {Kind}.", _kind);
            ErrorMessage = Strings.Work_SaveFailed;
            return;
        }
        if (_workspaceId != workspaceId)
            return;
        if (CreatingIssue && CreateMore)
        {
            await RefreshCommand.ExecuteAsync(null);
            if (CreatingIssue && _workspaceId == workspaceId)
                PrepareNextItem();
            return;
        }
        EditorOpen = false;
        if (!EditingExistingIssue)
            ClearFilters();
        if (created is not null)
        {
            Projects = Projects.Append(created).OrderBy(p => p.Name).ToArray();
            ProjectCreated?.Invoke();
            _host.NavigateTo($"workspace/projects/{created.Id:D}/overview");
        }
        if (publish == true && IsDrafts)
            ViewWork(null);
        if (ShowPlanning)
            await LoadPlanningCommand.ExecuteAsync(null);
        else
            await RefreshCommand.ExecuteAsync(null);
    }
}
