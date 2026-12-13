using System.Diagnostics.CodeAnalysis;

using Microsoft.Extensions.DependencyInjection;

using Tark.ViewModels;

namespace Tark.Navigation;

public sealed class PageResolver(IServiceProvider services)
{
    public bool TryResolve(NavigationPath path, [NotNullWhen(true)] out string? key,
        [NotNullWhen(true)] out ViewModelBase? page)
    {
        foreach (var prefix in path.Prefixes())
        {
            if (services.GetKeyedService<ViewModelBase>(prefix) is { } match)
            {
                key = prefix;
                page = match;
                return true;
            }
        }

        key = null;
        page = null;
        return false;
    }
}
