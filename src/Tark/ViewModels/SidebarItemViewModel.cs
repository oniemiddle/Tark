using System.Collections.ObjectModel;

using R3;

namespace Tark.ViewModels;

public record SidebarItemViewModel(
    IObservable<string?> Header,
    string Key)
{
    public object? Icon { get; init; }

    public string? Badge { get; init; }

    public ObservableCollection<SidebarItemViewModel>? Children { get; init; }
}

public record SidebarSectionViewModel(IObservable<string?> Header)
{
    public SidebarSectionViewModel() : this(Observable.Return<string?>(null).AsSystemObservable()) { }

    public ObservableCollection<SidebarItemViewModel>? Children { get; init; }
}
