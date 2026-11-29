using CommunityToolkit.Mvvm.ComponentModel;

using Microsoft.Extensions.DependencyInjection;

namespace Tark.ViewModels;

public partial class MainViewModel(IServiceProvider service) : ViewModelBase
{
    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(Page))]
    public partial string PageKey { get; set; } = "home";

    public ViewModelBase Page => service.GetRequiredKeyedService<ViewModelBase>(PageKey);
}
