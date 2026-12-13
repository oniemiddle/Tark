using System.Collections.ObjectModel;
using System.Collections.Specialized;

using Tark.ViewModels;

namespace Tark.Navigation;

internal sealed class SidebarIndex : IDisposable
{
    private readonly HashSet<INotifyCollectionChanged> _observed = [with(ReferenceEqualityComparer.Instance)];
    private readonly Dictionary<string, SidebarItemViewModel> _items = new(StringComparer.Ordinal);

    public SidebarIndex() => Observe(Sections);

    public ObservableCollection<SidebarSectionViewModel> Sections { get; } = [];
    public event Action? Changed;

    public string? FindKey(NavigationPath path) => path.Prefixes().FirstOrDefault(_items.ContainsKey);

    public IReadOnlyList<SidebarItemViewModel> Trail(NavigationPath path) =>
        [.. path.Prefixes().Where(_items.ContainsKey).Reverse().Select(key => _items[key])];

    private void OnCollectionChanged(object? sender, NotifyCollectionChangedEventArgs args)
    {
        Clear();
        Observe(Sections);
        foreach (var section in Sections)
            Visit(section.Children);

        Changed?.Invoke();
    }

    private void Visit(ObservableCollection<SidebarItemViewModel>? items)
    {
        if (items is null || !Observe(items))
            return;

        foreach (var item in items)
        {
            if (!string.IsNullOrWhiteSpace(item.Key))
                _items.TryAdd(item.Key, item);
            Visit(item.Children);
        }
    }

    private bool Observe(INotifyCollectionChanged collection)
    {
        if (!_observed.Add(collection))
            return false;

        collection.CollectionChanged += OnCollectionChanged;
        return true;
    }

    private void Clear()
    {
        foreach (var collection in _observed)
            collection.CollectionChanged -= OnCollectionChanged;
        _observed.Clear();
        _items.Clear();
    }

    public void Dispose() => Clear();
}
