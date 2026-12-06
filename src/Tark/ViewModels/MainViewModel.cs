using Avalonia.Data.Converters;

using CommunityToolkit.Mvvm.ComponentModel;

using Microsoft.Extensions.DependencyInjection;

using Tark.Pages;

namespace Tark.ViewModels;

public partial class MainViewModel(IServiceProvider service) : ViewModelBase
{
    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(Page))]
    public partial AppPage PageKey { get; set; } = AppPage.Home;
    private const string HomePageKey = "home";

    public static readonly FuncValueConverter<AppPage, string> PageKeyConverter = new(
        page => Enum.GetName(page)?.ToLower() ?? HomePageKey,
        key => Enum.Parse<AppPage>(key ?? HomePageKey, true)
    );

    public ViewModelBase Page => service.GetRequiredKeyedService<ViewModelBase>(PageKey);
}
