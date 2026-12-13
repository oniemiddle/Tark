using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;

using Microsoft.Extensions.Logging;

using Tark.Application.UseCases.Cycles;
using Tark.Application.UseCases.Modules;

namespace Tark.ViewModels;

public sealed record PlanningRow(string Name, string? Description, DateOnly? Start, DateOnly? End)
{
    public string Dates => string.Join(" – ", new[] { Start, End }.OfType<DateOnly>().Select(d => d.ToString("d", ViewModelBase.Strings.CurrentCulture)));
}

public sealed partial class WorkspaceBoard
{
    public bool ShowPlanning => Project is not null && Section is "cycles" or "modules";

    [ObservableProperty] public partial IReadOnlyList<PlanningRow> PlanningItems { get; private set; } = [];
    public IReadOnlyList<PlanningRow> VisiblePlans => PlanningItems.Where(p =>
        p.Name.Contains(Query?.Trim() ?? "", StringComparison.OrdinalIgnoreCase)).ToArray();

    partial void OnPlanningItemsChanged(IReadOnlyList<PlanningRow> value)
    {
        OnPropertyChanged(nameof(VisiblePlans));
        OnPropertyChanged(nameof(IsEmpty));
    }
    [NotifyPropertyChangedFor(nameof(EmptyLabel))]
    [ObservableProperty] public partial bool PlanningFailed { get; private set; }

    [RelayCommand(AllowConcurrentExecutions = true)]
    private async Task LoadPlanningAsync(CancellationToken token)
    {
        if (Project is not { } project)
            return;
        PlanningFailed = false;
        try
        {
            var rows = Section == "cycles"
                ? (await _dispatcher.SendAsync(new GetCyclesQuery(project.Id), token))
                    .Select(c => new PlanningRow(c.Name, c.Description, c.StartDate, c.EndDate))
                : (await _dispatcher.SendAsync(new GetModulesQuery(project.Id), token))
                    .Select(m => new PlanningRow(m.Name, m.Description, m.StartDate, m.TargetDate));
            if (!token.IsCancellationRequested)
                PlanningItems = rows.ToArray();
        }
        catch (Exception error)
        {
            if (token.IsCancellationRequested)
                return;
            _logger.LogWarning(error, "Unable to load {Section} for {ProjectId}.", Section, project.Id);
            PlanningFailed = true;
        }
    }
}
