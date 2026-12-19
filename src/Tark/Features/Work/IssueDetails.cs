using System.Collections.ObjectModel;

using Avalonia;

using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;

using Tark.Application.DTOs;
using Tark.Application.UseCases.Issues;
using Tark.Domain.Enums;

namespace Tark.ViewModels;

public sealed record ChildRow(Guid? Id, string Label, int Depth, WorkRow? Row = null)
{
    public Thickness Indent => new(Math.Min(Depth, 10) * 16, 0, 0, 0);
    public bool Direct => Depth == 0;
}

public sealed record ConnectionRow(IssueConnection Edge, string Label)
{
    public bool Dependency => Edge.Type == IssueRelationType.BlockedBy;
    public IObservable<string?> Kind => Edge.BlocksTarget ? ViewModelBase.Strings.Work_Blocks : Edge.Type switch
    {
        IssueRelationType.BlockedBy => ViewModelBase.Strings.Work_BlockedBy,
        IssueRelationType.Duplicate => ViewModelBase.Strings.Work_Duplicate,
        IssueRelationType.StartBefore => ViewModelBase.Strings.Work_StartBefore,
        IssueRelationType.FinishBefore => ViewModelBase.Strings.Work_FinishBefore,
        IssueRelationType.ImplementedBy => ViewModelBase.Strings.Work_ImplementedBy,
        _ => ViewModelBase.Strings.Work_RelatesTo
    };
}

public sealed record LinkRow(Guid? Id, string Title, string Url)
{
    public string? LocalPath => Url.StartsWith("file:///", StringComparison.OrdinalIgnoreCase)
        && Uri.TryCreate(Url, UriKind.Absolute, out var uri)
        && uri.IsFile && !uri.IsUnc && string.IsNullOrEmpty(uri.Host)
        && Path.IsPathFullyQualified(uri.LocalPath) && !uri.LocalPath.StartsWith(@"\\")
            ? uri.LocalPath : null;
    public bool Local => LocalPath is not null;
    public string Destination => LocalPath ?? Url;

    public static bool IsWebUrl(string url) =>
        Uri.TryCreate(url, UriKind.Absolute, out var uri) && uri.Scheme is "http" or "https"
        && !string.IsNullOrEmpty(uri.Host) && string.IsNullOrEmpty(uri.UserInfo);
}

public sealed partial class IssueDetails : ViewModelBase
{
    private readonly IssueConnection[] _originalEdges;
    private readonly List<Guid> _removedLinks = [];
    private readonly List<Guid> _detached = [];
    private readonly HashSet<Guid> _attached = [];
    private readonly ILookup<Guid?, WorkRow> _byParent;
    private readonly Dictionary<Guid, Guid?> _parents;
    private readonly Guid? _id;
    private WorkRow? _dependencyTarget;
    private WorkRow? _relationTarget;

    [ObservableProperty] public partial string Section { get; set; } = "children";
    [ObservableProperty] public partial string ChildMode { get; set; } = "existing";
    [ObservableProperty] public partial WorkRow? Existing { get; set; }
    [ObservableProperty] public partial string Direction { get; set; } = "blockedBy";
    [ObservableProperty] public partial Guid? ParentId { get; set; }
    [ObservableProperty] public partial bool FileFailed { get; set; }
    public bool ShowChildren => Section == "children";
    public bool ShowDependencies => Section == "dependencies";
    public bool ShowConnections => ShowRelations || ShowDependencies;
    public bool ShowRelations => Section == "relations";
    public bool ShowLinks => Section == "links";
    public bool HasChildren => Children.Count > 0;
    public bool HasLinks => Links.Count > 0;
    public bool PickExisting => ChildMode == "existing";
    public bool HasCandidates => Candidates.Count > 0;
    public IReadOnlyList<WorkRow> Candidates { get; private set; } = [];
    public IEnumerable<ConnectionRow> VisibleConnections => Connections.Where(c => c.Dependency == ShowDependencies);
    public bool HasConnections => VisibleConnections.Any();
    public int DependencyCount => Connections.Count(c => c.Dependency);
    public int RelationCount => Connections.Count - DependencyCount;
    public int ChildCount => Children.Count(c => c.Direct);

    partial void OnSectionChanged(string value)
    {
        DuplicateEdge = false;
        OnPropertyChanged(nameof(Target));
        OnPropertyChanged(nameof(ShowConnections));
        OnPropertyChanged(nameof(ShowChildren));
        OnPropertyChanged(nameof(ShowDependencies));
        OnPropertyChanged(nameof(ShowRelations));
        OnPropertyChanged(nameof(ShowLinks));
        RefreshConnections();
    }

    partial void OnChildModeChanged(string value) => OnPropertyChanged(nameof(PickExisting));
    partial void OnParentIdChanged(Guid? value) => RefreshCandidates();

    private void RefreshConnections()
    {
        OnPropertyChanged(nameof(VisibleConnections));
        OnPropertyChanged(nameof(HasConnections));
        OnPropertyChanged(nameof(DependencyCount));
        OnPropertyChanged(nameof(RelationCount));
    }

    private void RefreshCandidates()
    {
        var blocked = new HashSet<Guid>(_attached);
        var cursor = ParentId;
        while (cursor is { } id && blocked.Add(id))
            cursor = _parents.GetValueOrDefault(id);
        Candidates = Targets.Where(r => !blocked.Contains(r.Item.Id)
            && (r.Item.ParentId is null || _detached.Contains(r.Item.Id))).ToArray();
        if (Existing is not null && !Candidates.Contains(Existing))
            Existing = null;
        OnPropertyChanged(nameof(Candidates));
        OnPropertyChanged(nameof(HasCandidates));
    }

    public ObservableCollection<ChildRow> Children { get; } = [];
    public ObservableCollection<ConnectionRow> Connections { get; } = [];
    public ObservableCollection<LinkRow> Links { get; } = [];
    public IReadOnlyList<WorkRow> Targets { get; }
    public bool AllowChildren { get; }

    [ObservableProperty] public partial string ChildName { get; set; } = "";
    public WorkRow? Target
    {
        get => ShowDependencies ? _dependencyTarget : _relationTarget;
        set
        {
            if (ShowDependencies)
                SetProperty(ref _dependencyTarget, value);
            else
                SetProperty(ref _relationTarget, value);
            DuplicateEdge = false;
        }
    }
    [ObservableProperty] public partial IssueRelationType Relation { get; set; } = IssueRelationType.RelatesTo;
    [ObservableProperty] public partial string LinkTitle { get; set; } = "";
    [ObservableProperty] public partial string LinkUrl { get; set; } = "";
    [ObservableProperty] public partial bool InvalidLink { get; private set; }
    [ObservableProperty] public partial bool DuplicateEdge { get; private set; }
    [ObservableProperty] public partial bool OpenFailed { get; set; }

    public bool HasPendingInput => Existing is not null || !string.IsNullOrWhiteSpace(ChildName)
        || _dependencyTarget is not null || _relationTarget is not null
        || !string.IsNullOrWhiteSpace(LinkTitle) || !string.IsNullOrWhiteSpace(LinkUrl);

    public IssueDetails(ProjectDto project, IssueDto? issue, bool draft, IReadOnlyList<WorkRow> rows,
        IReadOnlyList<IssueRelationDto> relations, IReadOnlyList<IssueBlockerDto> blockers,
        IReadOnlyList<IssueBlockerDto> blocking, IReadOnlyList<IssueLinkDto> links)
    {
        AllowChildren = !draft;
        if (draft)
            Section = "dependencies";
        _id = issue?.Id;
        var identifier = project.Identifier;
        var projectRows = rows.Where(r => r.Project.Id == project.Id).ToArray();
        _parents = projectRows.ToDictionary(r => r.Item.Id, r => r.Item.ParentId);
        Targets = projectRows.Where(r => r.Item.Id != _id && !r.Item.IsDraft && !r.Item.IsArchived)
            .OrderBy(r => r.Item.SequenceId).ToArray();
        _byParent = Targets.ToLookup(r => r.Item.ParentId);
        ParentId = issue?.ParentId;
        RefreshCandidates();
        if (_id is { } root)
            foreach (var row in _byParent[root])
                AppendTree(row);

        foreach (var relation in relations)
            Connections.Add(new(new(relation.RelatedIssueId, relation.RelationType),
                $"{identifier}-{relation.SequenceId}  {relation.Name}"));
        foreach (var blocker in blockers)
            Connections.Add(new(new(blocker.BlockedById, IssueRelationType.BlockedBy),
                $"{identifier}-{blocker.SequenceId}  {blocker.Name}"));
        foreach (var target in blocking)
            Connections.Add(new(new(target.BlockedById, IssueRelationType.BlockedBy, true),
                $"{identifier}-{target.SequenceId}  {target.Name}"));
        _originalEdges = [.. Connections.Select(c => c.Edge)];
        foreach (var link in links)
            Links.Add(new(link.Id, link.Title, link.Url));
        Children.CollectionChanged += (_, _) =>
        {
            OnPropertyChanged(nameof(ChildCount));
            OnPropertyChanged(nameof(HasChildren));
        };
        Links.CollectionChanged += (_, _) => OnPropertyChanged(nameof(HasLinks));
        Connections.CollectionChanged += (_, _) => RefreshConnections();
    }

    private void AppendTree(WorkRow root)
    {
        var visited = new HashSet<Guid>();
        var stack = new Stack<(WorkRow Row, int Depth)>();
        stack.Push((root, 0));
        while (stack.TryPop(out var next))
        {
            var id = next.Row.Item.Id;
            if (id == _id || !visited.Add(id))
                continue;
            Children.Add(new(id, next.Row.ParentLabel, next.Depth, next.Row));
            foreach (var row in _byParent[id].Reverse())
                stack.Push((row, next.Depth + 1));
        }
    }

    [RelayCommand]
    private void Attach()
    {
        if (!AllowChildren || Existing is not { } row || !Candidates.Contains(row))
            return;
        if (!_detached.Remove(row.Item.Id))
            _attached.Add(row.Item.Id);
        AppendTree(row);
        Existing = null;
        RefreshCandidates();
    }

    [RelayCommand]
    private void AddChild()
    {
        if (!AllowChildren || string.IsNullOrWhiteSpace(ChildName))
            return;
        Children.Add(new(null, ChildName.Trim(), 0));
        ChildName = "";
    }

    [RelayCommand]
    private void Detach(ChildRow child)
    {
        var index = Children.IndexOf(child);
        if (index < 0 || !child.Direct)
            return;
        if (child.Id is { } id && !_attached.Remove(id))
            _detached.Add(id);
        Children.RemoveAt(index);
        while (index < Children.Count && !Children[index].Direct)
            Children.RemoveAt(index);
        RefreshCandidates();
    }

    partial void OnDirectionChanged(string value) => DuplicateEdge = false;
    partial void OnRelationChanged(IssueRelationType value) => DuplicateEdge = false;

    [RelayCommand]
    private void Connect()
    {
        if (Target is not { } target || !Targets.Contains(target))
            return;
        var edge = ShowDependencies
            ? new IssueConnection(target.Item.Id, IssueRelationType.BlockedBy, Direction == "blocks")
            : new IssueConnection(target.Item.Id, Relation);
        var duplicate = Connections.Any(c => c.Edge == edge);
        if (!duplicate)
            Connections.Add(new(edge, target.ParentLabel));
        Target = null;
        DuplicateEdge = duplicate;
    }

    [RelayCommand]
    private void Disconnect(ConnectionRow row) => Connections.Remove(row);

    partial void OnLinkUrlChanged(string value) => InvalidLink = false;

    [RelayCommand]
    private void AddLink()
    {
        var url = LinkUrl?.Trim() ?? "";
        InvalidLink = !LinkRow.IsWebUrl(url);
        if (InvalidLink)
            return;
        var title = string.IsNullOrWhiteSpace(LinkTitle) ? new Uri(url).Host : LinkTitle.Trim();
        Links.Add(new(null, title, url));
        LinkTitle = LinkUrl = "";
    }

    public void AddFile(string path)
    {
        var uri = new Uri(path, UriKind.Absolute);
        var row = new LinkRow(null, Path.GetFileName(path), uri.AbsoluteUri);
        FileFailed = !row.Local || row.Url.Length > 1000 || row.Title.Length > 200;
        if (!FileFailed && !Links.Any(l => l.Url == row.Url))
            Links.Add(row);
    }

    [RelayCommand]
    private void RemoveLink(LinkRow link)
    {
        if (Links.Remove(link) && link.Id is { } id)
            _removedLinks.Add(id);
    }

    public void RevealPendingInput()
    {
        if (Existing is not null || !string.IsNullOrWhiteSpace(ChildName))
        {
            Section = "children";
            ChildMode = Existing is null ? "new" : "existing";
        }
        else if (_dependencyTarget is not null || _relationTarget is not null)
            Section = _dependencyTarget is not null ? "dependencies" : "relations";
        else
            Section = "links";
    }

    public IssueDetailChanges? GetChanges()
    {
        var current = Connections.Select(c => c.Edge).ToHashSet();
        var additions = current.Except(_originalEdges).ToArray();
        var removals = _originalEdges.Except(current).ToArray();
        var children = Children.Where(c => c.Id is null).Select(c => c.Label).ToArray();
        var links = Links.Where(l => l.Id is null).Select(l => new NewIssueLink(l.Title, l.Url)).ToArray();
        if (children.Length + _attached.Count + _detached.Count + additions.Length + removals.Length + links.Length + _removedLinks.Count == 0)
            return null;
        return new(children, [.. _attached], [.. _detached], additions, removals, links, [.. _removedLinks]);
    }
}
