
using System.Collections.ObjectModel;

using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;

using Microsoft.Extensions.Logging;

using Tark.ViewModels;

namespace Tark.Navigation;

/// <summary>
/// Owns the navigation state of the shell: the current path, the page resolved for it
/// and the back/forward history.
/// </summary>
public sealed partial class PageHost : ObservableObject, IDisposable
{
    private readonly PageResolver _resolver;
    private readonly SidebarIndex _sidebar = new();
    private readonly NavigationHistory _history = new();
    private CancellationTokenSource? _pageLifetime;
    private readonly ILogger<PageHost> _logger;
    private NavigationPath _navigationPath = NavigationPath.Empty;

    public PageHost(
        ViewModelFactory viewModels,
        ILogger<PageHost> logger)
    {
        _resolver = new PageResolver(viewModels);
        _logger = logger;

        _sidebar.Changed += OnSidebarChanged;

        GoBackCommand = new RelayCommand(
            GoBack,
            () => CanGoBack);

        GoForwardCommand = new RelayCommand(
            GoForward,
            () => CanGoForward);
    }

    /// <summary>
    /// The hierarchical Sidebar definition.
    /// </summary>
    public ObservableCollection<SidebarSectionViewModel> SidebarSections => _sidebar.SidebarSections;

    public string CurrentPath
    {
        get => _navigationPath.FullPath;
        set
        {
            if (!NavigateTo(value))
            {
                OnPropertyChanged(nameof(CurrentPath));
            }
        }
    }

    public string? SidebarKey
    {
        get => _navigationPath.SidebarPart;
        set
        {
            if (string.IsNullOrWhiteSpace(value))
            {
                return;
            }

            if (!NavigateTo(value))
            {
                OnPropertyChanged(nameof(SidebarKey));
            }
        }
    }

    [ObservableProperty]
    public partial string? PageKey { get; private set; }

    [ObservableProperty]
    public partial ViewModelBase? CurrentPage { get; private set; }

    public string PagePart => _navigationPath.PagePart;

    public IReadOnlyList<string> Segments =>
        CurrentPath.Length == 0
            ? []
            : CurrentPath.Split('/');

    public ObservableCollection<string> BreadcrumbItems { get; } = [];

    public bool CanGoBack => _history.Back.Count > 0;

    public bool CanGoForward => _history.Forward.Count > 0;

    public IRelayCommand GoBackCommand { get; }

    public IRelayCommand GoForwardCommand { get; }

    public bool NavigateTo(string? path)
    {
        var normalizedPath = NavigationPath.Normalize(path);
        if (normalizedPath.Length == 0)
            return false;
        if (CurrentPath == normalizedPath)
            return true;
        if (!_resolver.TryResolve(normalizedPath, out var pageKey, out var page))
        {
            _logger.LogDebug("Ignored unresolvable path '{Path}'.", path);
            return false;
        }
        _history.Record(CurrentPath);
        Apply(normalizedPath, pageKey, page);

        _logger.LogDebug(
            "Navigated to '{Path}' (page '{PageKey}').",
            normalizedPath,
            pageKey);

        return true;
    }

    public void GoBack() =>
        NavigateHistory(_history.Back, _history.Forward);

    public void GoForward() =>
        NavigateHistory(_history.Forward, _history.Back);

    public void ClearHistory()
    {
        _history.Clear();

        NotifyHistoryChanged();
    }

    private bool NavigateHistory(
        Stack<string> source,
        Stack<string> destination)
    {
        while (source.TryPop(out var path))
        {
            if (!_resolver.TryResolve(path, out var pageKey, out var page))
            {
                _logger.LogDebug(
                    "Skipping unresolvable history entry '{Path}'.",
                    path);

                continue;
            }

            if (CurrentPath.Length > 0)
            {
                destination.Push(CurrentPath);
            }

            Apply(path, pageKey, page);

            return true;
        }

        NotifyHistoryChanged();

        return false;
    }

    private void Apply(
        string path,
        string pageKey,
        ViewModelBase page)
    {
        ReleasePage();
        _pageLifetime = new CancellationTokenSource();
        page.Activate(_pageLifetime.Token);
        UpdateNavigationPath(path);

        UpdateBreadcrumbItems();

        PageKey = pageKey;
        CurrentPage = page;

        NotifyHistoryChanged();
    }

    private void UpdateNavigationPath(string path)
    {
        var newPath = NavigationPath.Parse(path, _sidebar.Keys);

        if (_navigationPath == newPath)
        {
            return;
        }

        _navigationPath = newPath;

        OnPropertyChanged(nameof(CurrentPath));
        OnPropertyChanged(nameof(SidebarKey));
        OnPropertyChanged(nameof(PagePart));
        OnPropertyChanged(nameof(Segments));
    }

    private void OnSidebarChanged() => UpdateNavigationPath(CurrentPath);

    private void UpdateBreadcrumbItems()
    {
        BreadcrumbItems.Clear();

        foreach (var segment in CurrentPath.Split(
                     '/',
                     StringSplitOptions.RemoveEmptyEntries))
        {
            BreadcrumbItems.Add(segment);
        }
    }

    private void NotifyHistoryChanged()
    {
        OnPropertyChanged(nameof(CanGoBack));
        OnPropertyChanged(nameof(CanGoForward));

        GoBackCommand.NotifyCanExecuteChanged();
        GoForwardCommand.NotifyCanExecuteChanged();
    }

    private void ReleasePage()
    {
        _pageLifetime?.Cancel();
        _pageLifetime?.Dispose();
        _pageLifetime = null;
        CurrentPage?.Deactivate();
    }

    public void Dispose()
    {
        _sidebar.Changed -= OnSidebarChanged;
        _sidebar.Dispose();
        ReleasePage();
        CurrentPage = null;
    }
}
