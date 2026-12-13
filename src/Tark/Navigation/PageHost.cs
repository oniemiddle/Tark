using System.Collections.ObjectModel;

using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;

using Microsoft.Extensions.Logging;

using Tark.ViewModels;

namespace Tark.Navigation;

public sealed partial class PageHost : ObservableObject, IDisposable
{
    private sealed record ActivePage(NavigationPath Path, string Key, ViewModelBase Model)
    {
        public CancellationTokenSource Lifetime { get; } = new();
    }

    private readonly PageResolver _resolver;
    private readonly ILogger<PageHost> _logger;
    private readonly SidebarIndex _sidebar = new();
    private readonly NavigationHistory _history = new();
    private ActivePage? _active;
    private string? _sidebarKey;
    private bool _disposed;

    public PageHost(PageResolver resolver, ILogger<PageHost> logger)
    {
        _resolver = resolver;
        _logger = logger;
        _sidebar.Changed += OnSidebarChanged;
    }

    private NavigationPath Path => _active?.Path ?? NavigationPath.Empty;

    public ObservableCollection<SidebarSectionViewModel> SidebarSections => _sidebar.Sections;
    public string? PageKey => _active?.Key;
    public ViewModelBase? CurrentPage => _active?.Model;
    public string PagePart => Path.RelativeTo(_sidebarKey);
    public IReadOnlyList<string> Segments => Path.Segments;
    public IReadOnlyList<string> BreadcrumbItems => Segments;
    public IReadOnlyList<SidebarItemViewModel> SidebarTrail => _sidebar.Trail(Path);
    public bool CanGoBack => _history.CanGoBack;
    public bool CanGoForward => _history.CanGoForward;

    public string CurrentPath
    {
        get => Path.FullPath;
        set
        {
            if (!_disposed && !NavigateTo(value))
                OnPropertyChanged();
        }
    }

    public string? SidebarKey
    {
        get => _sidebarKey;
        set
        {
            if (!_disposed && !string.IsNullOrWhiteSpace(value) && !NavigateTo(value))
                OnPropertyChanged();
        }
    }

    public bool NavigateTo(string? path)
    {
        ObjectDisposedException.ThrowIf(_disposed, this);
        return NavigationPath.TryParse(path, out var target)
            && (target.FullPath == CurrentPath || TryNavigate(target, NavigationDirection.New));
    }

    [RelayCommand(CanExecute = nameof(CanGoBack))]
    public void GoBack() => NavigateHistory(NavigationDirection.Back);

    [RelayCommand(CanExecute = nameof(CanGoForward))]
    public void GoForward() => NavigateHistory(NavigationDirection.Forward);

    public void ClearHistory()
    {
        _history.Clear();
        NotifyHistoryChanged();
    }

    private void NavigateHistory(NavigationDirection direction)
    {
        ObjectDisposedException.ThrowIf(_disposed, this);
        while (_history.Peek(direction) is { } target)
        {
            if (TryNavigate(target, direction))
                return;
            _history.Skip(direction);
        }

        NotifyHistoryChanged();
    }

    private bool TryNavigate(NavigationPath target, NavigationDirection direction)
    {
        if (!_resolver.TryResolve(target, out var key, out var model))
        {
            UnknownPath(target.FullPath);
            return false;
        }

        var next = new ActivePage(target, key, model);
        try
        {
            model.Activate(next.Lifetime.Token);
        }
        catch
        {
            Release(next);
            throw;
        }

        var previous = _active;
        _history.Commit(Path, direction);
        _active = next;
        _sidebarKey = _sidebar.FindKey(target);
        if (previous is not null)
            Release(previous);

        OnPropertyChanged(nameof(CurrentPath));
        OnPropertyChanged(nameof(SidebarKey));
        OnPropertyChanged(nameof(PagePart));
        OnPropertyChanged(nameof(Segments));
        OnPropertyChanged(nameof(BreadcrumbItems));
        OnPropertyChanged(nameof(SidebarTrail));
        OnPropertyChanged(nameof(PageKey));
        OnPropertyChanged(nameof(CurrentPage));
        NotifyHistoryChanged();
        Navigated(target.FullPath, key);
        return true;
    }

    private void OnSidebarChanged()
    {
        if (SetProperty(ref _sidebarKey, _sidebar.FindKey(Path), nameof(SidebarKey)))
            OnPropertyChanged(nameof(PagePart));
        OnPropertyChanged(nameof(SidebarTrail));
    }

    private void NotifyHistoryChanged()
    {
        OnPropertyChanged(nameof(CanGoBack));
        OnPropertyChanged(nameof(CanGoForward));
        GoBackCommand.NotifyCanExecuteChanged();
        GoForwardCommand.NotifyCanExecuteChanged();
    }

    private void Release(ActivePage page)
    {
        using var lifetime = page.Lifetime;
        try { lifetime.Cancel(); }
        catch (AggregateException error) { CleanupFailed(error, page.Key); }
        try { page.Model.Deactivate(); }
        catch (Exception error) { CleanupFailed(error, page.Key); }
    }

    public void Dispose()
    {
        if (_disposed)
            return;

        _disposed = true;
        _sidebar.Changed -= OnSidebarChanged;
        _sidebar.Dispose();
        var previous = _active;
        _active = null;
        _sidebarKey = null;
        if (previous is not null)
            Release(previous);
        ClearHistory();
        OnPropertyChanged(string.Empty);
    }

    [LoggerMessage(Level = LogLevel.Debug, Message = "Ignored unresolvable path '{Path}'.")]
    private partial void UnknownPath(string path);

    [LoggerMessage(Level = LogLevel.Debug, Message = "Navigated to '{Path}' (page '{PageKey}').")]
    private partial void Navigated(string path, string pageKey);

    [LoggerMessage(Level = LogLevel.Warning, Message = "Failed to release page '{PageKey}'.")]
    private partial void CleanupFailed(Exception error, string pageKey);
}
