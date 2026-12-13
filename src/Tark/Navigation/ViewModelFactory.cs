using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;

using System.Diagnostics.CodeAnalysis;

using Tark.ViewModels;

namespace Tark.Navigation;

public class ViewModelFactory(
    IServiceProvider service,
    ILogger<ViewModelFactory> logger)
{
    public ViewModelBase Create(string pageKey)
    {
        try
        {
            return service.GetRequiredKeyedService<ViewModelBase>(pageKey);
        }
        catch (Exception ex)
        {
            logger.LogError(
                ex,
                "Failed to resolve the page view model for key '{PageKey}'.",
                pageKey);

            throw;
        }
    }

    public bool TryCreate(
        string pageKey,
        [NotNullWhen(true)] out ViewModelBase? viewModel)
    {
        viewModel = service.GetKeyedService<ViewModelBase>(pageKey);

        if (viewModel is not null)
        {
            return true;
        }

        logger.LogDebug(
            "No page view model is registered for key '{PageKey}'.",
            pageKey);

        return false;
    }
}
