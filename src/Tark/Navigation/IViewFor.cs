using Avalonia;

using Tark.ViewModels;

namespace Tark.Navigation;

public interface IViewFor<TViewModel> : IDataContextProvider where TViewModel : ViewModelBase
{
    public TViewModel? ViewModel => DataContext as TViewModel;
}
