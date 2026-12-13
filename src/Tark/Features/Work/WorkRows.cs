using Avalonia.Media;

using Tark.Application.DTOs;
using Tark.Application.UseCases.Issues;
using Tark.Domain.Enums;

namespace Tark.ViewModels;

public sealed record ProjectRow(ProjectDto Project, int Total, int Completed)
{
    private static readonly IBrush[] Covers =
    [
        Gradient("#93C9C8", "#315C71"), Gradient("#DBB590", "#AD6064"),
        Gradient("#ADC5F4", "#675C96"), Gradient("#CDDB9B", "#558779"),
        Gradient("#A2B7C5", "#42639A"), Gradient("#F5C581", "#CE8462")
    ];

    private static LinearGradientBrush Gradient(string start, string end) => new()
    {
        StartPoint = Avalonia.RelativePoint.TopLeft,
        EndPoint = Avalonia.RelativePoint.BottomRight,
        GradientStops = [new(Color.Parse(start), 0), new(Color.Parse(end), 1)]
    };

    public IBrush Cover => Covers[(uint)Project.Id.GetHashCode() % Covers.Length];
    public string Progress => $"{Completed} / {Total}";
    public double Percentage => Total == 0 ? 0 : Completed * 100d / Total;
    public string Icon => string.IsNullOrWhiteSpace(Project.Emoji)
        ? Project.Identifier[..1] : Project.Emoji;
}

public sealed record WorkRow(WorkItemSummary Item, ProjectDto Project, WorkflowState? State)
{
    public string Key => $"{Project.Identifier}-{Item.SequenceId}";
    public string StateName => State?.Name ?? "–";
    public string? Due => Item.TargetDate?.ToString("d", ViewModelBase.Strings.CurrentCulture);
    public bool IsOpen => !Item.IsCompleted && State?.Group != StateGroup.Cancelled;
    public bool Overdue => IsOpen && Item.TargetDate < DateOnly.FromDateTime(DateTime.Today);
    public IBrush StateBrush { get; } = Color.TryParse(State?.Color, out var color)
        ? new SolidColorBrush(color) : Brushes.Gray;
    public IObservable<string?> Priority => Item.Priority switch
    {
        IssuePriority.Urgent => ViewModelBase.Strings.Work_Urgent,
        IssuePriority.High => ViewModelBase.Strings.Work_High,
        IssuePriority.Medium => ViewModelBase.Strings.Work_Medium,
        IssuePriority.Low => ViewModelBase.Strings.Work_Low,
        _ => ViewModelBase.Strings.Work_None
    };

    public bool Matches(string query) => Item.Name.Contains(query, StringComparison.OrdinalIgnoreCase)
        || Key.Contains(query, StringComparison.OrdinalIgnoreCase)
        || Project.Name.Contains(query, StringComparison.OrdinalIgnoreCase);
}

public sealed record WorkGroup(string Name, IBrush Brush, IReadOnlyList<WorkRow> Rows);
