using System.Collections.ObjectModel;

namespace Tark.ViewModels;

public record SidebarItemViewModel(
    IObservable<string?> Header,
    string Key)
{
    public object? Icon { get; init; }

    public string? Badge { get; init; }

    public ObservableCollection<SidebarItemViewModel>? Children { get; init; }
}

public record SidebarSectionViewModel(
    IObservable<string?>? Header = null)
{
    public ObservableCollection<SidebarItemViewModel>? Children { get; init; }
}
