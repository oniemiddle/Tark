using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging.Abstractions;
using Tark.Navigation;
using Tark.ViewModels;

namespace Tark.Tests;

public class ShellTests
{
    private sealed class Page : ViewModelBase
    {
        public CancellationToken Lifetime { get; private set; }
        public bool Inactive { get; private set; }

        public override void Activate(CancellationToken lifetime) => Lifetime = lifetime;
        public override void Deactivate() => Inactive = true;
    }

    [Fact]
    public void NavigationReusesSamePathAndReleasesPreviousPage()
    {
        using var services = new ServiceCollection()
            .AddKeyedTransient<ViewModelBase>("projects", (_, _) => new Page())
            .AddKeyedTransient<ViewModelBase>("projects/info", (_, _) => new Page())
            .BuildServiceProvider();
        var factory = new ViewModelFactory(services, NullLogger<ViewModelFactory>.Instance);
        using var host = new PageHost(factory, NullLogger<PageHost>.Instance);
        var section = new SidebarSectionViewModel { Children = [] };
        host.SidebarSections.Add(section);
        Assert.True(host.NavigateTo("/projects//info/5/"));
        var first = Assert.IsType<Page>(host.CurrentPage);
        Assert.Equal("projects/info", host.PageKey);
        Assert.Null(host.SidebarKey);
        section.Children.Add(new SidebarItemViewModel(ViewModelBase.Strings.MainView_Home, "projects"));
        Assert.Equal("projects", host.SidebarKey);
        Assert.Equal("info/5", host.PagePart);
        Assert.True(host.NavigateTo("projects/info/5"));
        Assert.Same(first, host.CurrentPage);
        Assert.False(host.CanGoBack);
        Assert.False(host.NavigateTo("unknown"));
        Assert.True(host.NavigateTo("projects"));
        Assert.True(first.Lifetime.IsCancellationRequested);
        Assert.True(first.Inactive);
        host.GoBack();
        Assert.Equal("projects/info/5", host.CurrentPath);
        host.GoForward();
        Assert.Equal("projects", host.CurrentPath);
        host.GoBack();
        Assert.True(host.NavigateTo("projects/2"));
        Assert.False(host.CanGoForward);
        host.ClearHistory();
        Assert.False(host.CanGoBack);
        var last = Assert.IsType<Page>(host.CurrentPage);
        host.Dispose();
        Assert.True(last.Lifetime.IsCancellationRequested);
        Assert.True(last.Inactive);
    }

    [Fact]
    public void SetupRejectsBlankNamesAndTrimsInput()
    {
        var model = new SetupViewModel { FirstWorkspace = "  " };
        Assert.False(model.CompletedCommand.CanExecute(null));
        string? name = null;
        model.OnCompleted += (_, data) => name = data.FirstWorkspace;
        model.FirstWorkspace = "  Work  ";
        Assert.True(model.CompletedCommand.CanExecute(null));
        model.CompletedCommand.Execute(null);
        Assert.Equal("Work", name);
    }

    [Fact]
    public void ViewModelsDoNotInjectPersistenceOrRootServices()
    {
        var dependencies = typeof(ViewModelBase).Assembly.GetTypes()
            .Where(t => t.IsSubclassOf(typeof(ViewModelBase)))
            .SelectMany(t => t.GetConstructors()).SelectMany(c => c.GetParameters())
            .Select(p => p.ParameterType);
        Assert.DoesNotContain(dependencies, t =>
            t == typeof(IServiceProvider) || t == typeof(IServiceScopeFactory) ||
            t == typeof(Tark.Application.Interfaces.IUnitOfWork) ||
            t.Namespace is "Mediator" ||
            t.Namespace?.StartsWith("Tark.Application.Interfaces.Repositories") == true ||
            t.Namespace?.StartsWith("Tark.Infrastructure") == true ||
            t.Namespace?.StartsWith("Microsoft.EntityFrameworkCore") == true);
    }
}
