using Avalonia;

using CommunityToolkit.Mvvm.ComponentModel;

namespace Tark.Navigation;

public interface IViewFor<TViewModel> : IDataContextProvider where TViewModel : ObservableObject
{
    public TViewModel? ViewModel => DataContext as TViewModel;
}
