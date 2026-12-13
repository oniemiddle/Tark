using System.Collections.ObjectModel;

using R3;

using TKCode.Arc.Icons.Lucide;

namespace Tark.ViewModels;

public record SidebarItemViewModel(
    IObservable<string?> Header,
    string Key)
{
    public LucideIconKind? Icon { get; init; }

    public string? Emoji { get; init; }

    public bool IsEnabled { get; init; } = true;

    public string? Badge { get; init; }

    public ObservableCollection<SidebarItemViewModel>? Children { get; init; }
}

public record SidebarSectionViewModel(IObservable<string?> Header)
{
    public SidebarSectionViewModel() : this(Observable.Return<string?>(null).AsSystemObservable()) { }

    public bool IsCollapsible { get; init; }

    public bool LoadFailed { get; init; }

    public ObservableCollection<SidebarItemViewModel>? Children { get; init; }
}
