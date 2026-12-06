using Tark.Pages;
using Tark.ViewModels;

namespace Tark.Navigation;

public interface IPageFor<TViewModel> : IViewFor<TViewModel> where TViewModel : ViewModelBase
{
    public static abstract AppPage PageKey { get; }
}
