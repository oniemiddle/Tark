using System.Collections.ObjectModel;

using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;

using Tark.ViewModels;

namespace Tark.Navigation;

/// <summary>
/// Owns the navigation state of the shell: the current path, the page resolved for it
/// and the back/forward history.
/// </summary>
public sealed partial class PageHost : ObservableObject
{
    private const char PathSeparator = '/';

    private readonly ViewModelFactory _viewModels;
    private readonly Stack<string> _backStack = [];
    private readonly Stack<string> _forwardStack = [];

    private string _currentPath = string.Empty;
    private string? _sidebarKey;
    private string[] _sidebarKeys = [];

    public PageHost(ViewModelFactory viewModels)
    {
        _viewModels = viewModels;
        GoBackCommand = new RelayCommand(() => GoBack(), () => CanGoBack);
        GoForwardCommand = new RelayCommand(() => GoForward(), () => CanGoForward);
    }

    /// <summary>
    /// Gets or sets the current navigation path. Assigning a path navigates to it; the
    /// value is normalized and ignored when no registered page handles it.
    /// </summary>
    public string CurrentPath
    {
        get => _currentPath;
        set
        {
            if (!NavigateTo(value))
            {
                // Reject the change and let two-way bindings restore the current path.
                OnPropertyChanged(nameof(CurrentPath));
            }
        }
    }

    /// <summary>
    /// Gets the key of the registered page that handles <see cref="CurrentPath"/>.
    /// </summary>
    [ObservableProperty]
    public partial string? PageKey { get; private set; }

    /// <summary>
    /// Gets or sets the key of the sidebar item that represents <see cref="CurrentPath"/>.
    /// </summary>
    /// <remarks>
    /// A route can be deeper than the sidebar (for example <c>projects/atlas/123</c>), so
    /// the full path is not a valid sidebar key. This value is the longest registered
    /// sidebar key that is a prefix of the current path. Assigning a key navigates to it;
    /// assigning a key the shell cannot navigate to restores the previous selection.
    /// </remarks>
    public string? SidebarKey
    {
        get => _sidebarKey;
        set
        {
            if (string.IsNullOrEmpty(value))
            {
                return;
            }

            if (!NavigateTo(value))
            {
                // Reject the change and let two-way bindings restore the current selection.
                OnPropertyChanged(nameof(SidebarKey));
            }
        }
    }

    /// <summary>
    /// Gets the page view model rendered for <see cref="CurrentPath"/>.
    /// </summary>
    [ObservableProperty]
    public partial ViewModelBase? CurrentPage { get; private set; }

    /// <summary>
    /// Gets the current path split into its segments, for example
    /// <c>["projects", "atlas"]</c>.
    /// </summary>
    public IReadOnlyList<string> Segments =>
        _currentPath.Length == 0 ? [] : _currentPath.Split(PathSeparator);

    /// <summary>
    /// Gets the crumbs of the current path, for example
    /// <c>["projects", "atlas"]</c> for <c>projects/atlas</c>.
    /// </summary>
    public ObservableCollection<string> BreadcrumbItems { get; } = [];

    public bool CanGoBack => _backStack.Count > 0;

    public bool CanGoForward => _forwardStack.Count > 0;

    public IRelayCommand GoBackCommand { get; }

    public IRelayCommand GoForwardCommand { get; }

    /// <summary>
    /// Registers the keys of the selectable sidebar items. The sidebar reports these from
    /// its item tree; they are used to keep the sidebar selection in step with deep routes.
    /// </summary>
    public void SetSidebarKeys(IEnumerable<string> keys)
    {
        // TODO: 这个实现实在是不怎么优雅，待重构
        _sidebarKeys = keys
            .Where(static key => !string.IsNullOrWhiteSpace(key))
            .Distinct(StringComparer.Ordinal)
            .OrderByDescending(static key => key.Length)
            .ToArray();

        UpdateSidebarKey();
    }

    /// <summary>
    /// Navigates to <paramref name="path"/>. Paths are compositional: the registered page
    /// with the longest key that is a prefix of the path is displayed, so
    /// <c>projects/atlas</c> can be handled by a page registered as <c>projects</c>.
    /// </summary>
    /// <returns><see langword="true"/> when the path was resolved; otherwise <see langword="false"/>.</returns>
    public bool NavigateTo(string? path)
    {
        var normalizedPath = NormalizePath(path);

        if (normalizedPath.Length == 0 ||
            !TryResolve(normalizedPath, out var pageKey, out var page))
        {
            return false;
        }

        if (string.Equals(_currentPath, normalizedPath, StringComparison.Ordinal))
        {
            return true;
        }

        if (_currentPath.Length > 0)
        {
            _backStack.Push(_currentPath);
        }

        _forwardStack.Clear();
        Apply(normalizedPath, pageKey, page);

        return true;
    }

    /// <summary>
    /// Navigates to the previous path.
    /// </summary>
    /// <returns><see langword="true"/> when a previous entry existed.</returns>
    /// 
    public bool GoBack()
    {
        while (_backStack.TryPop(out var path))
        {
            if (!TryResolve(path, out var pageKey, out var page))
            {
                continue;
            }

            if (_currentPath.Length > 0)
            {
                _forwardStack.Push(_currentPath);
            }

            Apply(path, pageKey, page);
            return true;
        }

        NotifyHistoryChanged();
        return false;
    }

    /// <summary>
    /// Navigates to the path that was active before the most recent back navigation.
    /// </summary>
    /// <returns><see langword="true"/> when a forward entry existed.</returns>
    public bool GoForward()
    {
        while (_forwardStack.TryPop(out var path))
        {
            if (!TryResolve(path, out var pageKey, out var page))
            {
                continue;
            }

            if (_currentPath.Length > 0)
            {
                _backStack.Push(_currentPath);
            }

            Apply(path, pageKey, page);
            return true;
        }

        NotifyHistoryChanged();
        return false;
    }

    /// <summary>
    /// Clears the back and forward history without changing the current page.
    /// </summary>
    public void ClearHistory()
    {
        _backStack.Clear();
        _forwardStack.Clear();
        NotifyHistoryChanged();
    }

    private bool TryResolve(
        string path,
        out string pageKey,
        out ViewModelBase page)
    {
        var candidate = path;

        while (candidate.Length > 0)
        {
            if (_viewModels.TryCreate(candidate, out var viewModel))
            {
                pageKey = candidate;
                page = viewModel;
                return true;
            }

            var separatorIndex = candidate.LastIndexOf(PathSeparator);
            candidate = separatorIndex < 0 ? string.Empty : candidate[..separatorIndex];
        }

        pageKey = string.Empty;
        page = null!;
        return false;
    }

    private void Apply(string path, string pageKey, ViewModelBase page)
    {
        _currentPath = path;

        UpdateBreadcrumbItems();

        OnPropertyChanged(nameof(CurrentPath));
        OnPropertyChanged(nameof(Segments));
        UpdateSidebarKey();

        PageKey = pageKey;
        CurrentPage = page;

        NotifyHistoryChanged();
    }

    private void UpdateBreadcrumbItems()
    {
        BreadcrumbItems.Clear();

        if (_currentPath.Length == 0)
        {
            return;
        }

        foreach (var segment in _currentPath.Split(
                     PathSeparator,
                     StringSplitOptions.RemoveEmptyEntries))
        {
            BreadcrumbItems.Add(segment);
        }
    }

    private void UpdateSidebarKey()
    {
        SetProperty(
            ref _sidebarKey,
            ResolveSidebarKey(_currentPath),
            nameof(SidebarKey));
    }

    private string? ResolveSidebarKey(string path)
    {
        // Keys are ordered longest first, so the first prefix match is the most specific
        // sidebar item that can represent the route.
        foreach (var key in _sidebarKeys)
        {
            if (path.Equals(key, StringComparison.Ordinal) ||
                (path.Length > key.Length &&
                 path[key.Length] == PathSeparator &&
                 path.StartsWith(key, StringComparison.Ordinal)))
            {
                return key;
            }
        }

        return null;
    }

    private void NotifyHistoryChanged()
    {
        OnPropertyChanged(nameof(CanGoBack));
        OnPropertyChanged(nameof(CanGoForward));

        GoBackCommand.NotifyCanExecuteChanged();
        GoForwardCommand.NotifyCanExecuteChanged();
    }

    private static string NormalizePath(string? path)
    {
        if (string.IsNullOrWhiteSpace(path))
        {
            return string.Empty;
        }

        var segments = path.Split(
            PathSeparator,
            StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries);

        return string.Join(PathSeparator, segments);
    }
}
