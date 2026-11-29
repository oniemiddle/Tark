using Microsoft.Extensions.DependencyInjection;

using Tark.ViewModels;

namespace Tark;

public static class DependencyInjection
{
    public static IServiceCollection AddTarkDendencies(this IServiceCollection services)
    {
        services.AddPages();

        return services;
    }

    private static IServiceCollection AddPages(this IServiceCollection services)
    {
        services.AddKeyedTransient<ViewModelBase, HomePageViewModel>("home");

        return services;
    }
}
