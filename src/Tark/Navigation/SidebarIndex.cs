using System.Collections.ObjectModel;
using System.Collections.Specialized;
using Tark.ViewModels;

namespace Tark.Navigation;

internal sealed class SidebarIndex : IDisposable
{
    private readonly HashSet<INotifyCollectionChanged> _observedCollections =
        new(ReferenceEqualityComparer.Instance);

    public ObservableCollection<SidebarSectionViewModel> SidebarSections { get; } = [];
    public IReadOnlySet<string> Keys { get; private set; } = new HashSet<string>();
    public event Action? Changed;

    public SidebarIndex() => RefreshSidebarSubscriptions();

    private void RefreshSidebarSubscriptions()
    {
        foreach (var collection in _observedCollections)
        {
            collection.CollectionChanged -= OnSidebarCollectionChanged;
        }

        _observedCollections.Clear();

        ObserveSections(SidebarSections);
        Keys = GetSidebarKeySet();
    }

    private void ObserveSections(
        ObservableCollection<SidebarSectionViewModel> sections)
    {
        ObserveCollection(sections);

        foreach (var section in sections)
        {
            if (section.Children is not null)
            {
                ObserveItems(section.Children);
            }
        }
    }

    private void ObserveItems(
        ObservableCollection<SidebarItemViewModel> items)
    {
        ObserveCollection(items);

        foreach (var item in items)
        {
            if (item.Children is not null)
            {
                ObserveItems(item.Children);
            }
        }
    }

    private void ObserveCollection(INotifyCollectionChanged collection)
    {
        if (!_observedCollections.Add(collection))
        {
            return;
        }

        collection.CollectionChanged += OnSidebarCollectionChanged;
    }

    private void OnSidebarCollectionChanged(
        object? sender,
        NotifyCollectionChangedEventArgs e)
    {
        RefreshSidebarSubscriptions();
        Changed?.Invoke();
    }



    private HashSet<string> GetSidebarKeySet()
    {
        var keys = new HashSet<string>(StringComparer.Ordinal);

        void Visit(IEnumerable<SidebarItemViewModel>? items)
        {
            if (items is null)
            {
                return;
            }

            foreach (var item in items)
            {
                if (!string.IsNullOrWhiteSpace(item.Key))
                {
                    keys.Add(item.Key);
                }

                Visit(item.Children);
            }
        }

        foreach (var section in SidebarSections)
        {
            Visit(section.Children);
        }

        return keys;
    }


    public void Dispose()
    {
        foreach (var collection in _observedCollections)
        {
            collection.CollectionChanged -= OnSidebarCollectionChanged;
        }

        _observedCollections.Clear();
    }
}
