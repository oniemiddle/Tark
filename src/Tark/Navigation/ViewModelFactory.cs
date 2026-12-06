using Microsoft.Extensions.DependencyInjection;

using System.Diagnostics.CodeAnalysis;

using Tark.ViewModels;

namespace Tark.Navigation;

public class ViewModelFactory(IServiceProvider service)
{
    public ViewModelBase Create(string pageKey)
    {
        return service.GetRequiredKeyedService<ViewModelBase>(pageKey);
    }

    public bool TryCreate(string pageKey, [NotNullWhen(true)] out ViewModelBase? viewModel)
    {
        viewModel = service.GetKeyedService<ViewModelBase>(pageKey);
        return viewModel is not null;
    }
}
