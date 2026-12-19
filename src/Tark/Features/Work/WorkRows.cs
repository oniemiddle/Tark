using Avalonia.Media;

using CommunityToolkit.Mvvm.ComponentModel;

using Tark.Application.DTOs;
using Tark.Application.UseCases.Issues;
using Tark.Domain.Enums;

namespace Tark.ViewModels;

public sealed record ProjectRow(ProjectDto Project, int Total, int Completed)
{
    public IBrush Cover { get; } = CreateCover(Project.Id);

    private static LinearGradientBrush CreateCover(Guid projectId)
    {
        // Mix all 16 bytes so projects created close together also get distinct hues.
        Span<byte> bytes = stackalloc byte[16];
        projectId.TryWriteBytes(bytes);
        uint seed = 2166136261;
        foreach (var value in bytes)
            seed = unchecked((seed ^ value) * 16777619);

        var hue = seed % 360;
        var spread = 36 + (int)(seed >> 12) % 30;
        if ((seed & 0x80000000) != 0)
            spread = -spread;

        Color Tone(double offset, double saturation, double lightness) =>
            new HslColor(1, (hue + offset * spread + 360) % 360, saturation, lightness).ToRgb();

        return new LinearGradientBrush
        {
            StartPoint = new Avalonia.RelativePoint(0, 0.15, Avalonia.RelativeUnit.Relative),
            EndPoint = new Avalonia.RelativePoint(1, 0.85, Avalonia.RelativeUnit.Relative),
            GradientStops =
            [
                new(Tone(-0.5, 0.55, 0.56), 0),
                new(Tone(-0.1, 0.70, 0.72), 0.38),
                new(Tone(0.25, 0.75, 0.81), 0.68),
                new(Tone(0.5, 0.64, 0.67), 1)
            ]
        };
    }

    public string Progress => $"{Completed} / {Total}";
    public double Percentage => Total == 0 ? 0 : Completed * 100d / Total;
    public string Icon => string.IsNullOrWhiteSpace(Project.Emoji)
        ? Project.Identifier[..1] : Project.Emoji;
}

public sealed partial class WorkRow(WorkItemSummary item, ProjectDto project, WorkflowState? state) : ObservableObject
{
    public WorkItemSummary Item { get; } = item;
    public ProjectDto Project { get; } = project;
    public WorkflowState? State { get; } = state;
    [ObservableProperty] public partial WorkspaceBoard? Actions { get; internal set; }
    public IObservable<string?> CompletionLabel => Item.IsCompleted
        ? ViewModelBase.Strings.Work_Reopen : ViewModelBase.Strings.Work_Complete;
    public IObservable<string?> ArchiveLabel => Item.IsArchived
        ? ViewModelBase.Strings.Work_Unarchive : ViewModelBase.Strings.Work_Archive;
    public string Key => $"{Project.Identifier}-{Item.SequenceId}";
    public string ParentLabel => $"{Key}  {Item.Name}";
    public string StateName => State?.Name ?? "–";
    public string? Due => Item.TargetDate?.ToString("d", ViewModelBase.Strings.CurrentCulture);
    public bool IsOpen => !Item.IsCompleted && State?.Group != StateGroup.Cancelled;
    public bool Overdue => IsOpen && Item.TargetDate < DateOnly.FromDateTime(DateTime.Today);
    public IBrush StateBrush { get; } = Color.TryParse(state?.Color, out var color)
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
