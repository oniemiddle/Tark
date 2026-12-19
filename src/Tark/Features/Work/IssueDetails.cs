using System.Collections.ObjectModel;

using Avalonia;

using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;

using Tark.Application.DTOs;
using Tark.Application.UseCases.Issues;
using Tark.Domain.Enums;

namespace Tark.ViewModels;

public sealed record ChildRow(Guid? Id, string Label, int Depth)
{
    public Thickness Indent => new(Math.Min(Depth, 10) * 16, 0, 0, 0);
    public bool Direct => Depth == 0;
}

public sealed record ConnectionRow(IssueConnection Edge, string Label)
{
    public IObservable<string?> Kind => Edge.Type switch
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
    public static bool IsWebUrl(string url) =>
        Uri.TryCreate(url, UriKind.Absolute, out var uri) && uri.Scheme is "http" or "https"
        && !string.IsNullOrEmpty(uri.Host) && string.IsNullOrEmpty(uri.UserInfo);
}

public sealed partial class IssueDetails : ViewModelBase
{
    private readonly IssueConnection[] _originalEdges;
    private readonly List<Guid> _removedLinks = [];
    private readonly List<Guid> _detached = [];

    public ObservableCollection<ChildRow> Children { get; } = [];
    public ObservableCollection<ConnectionRow> Connections { get; } = [];
    public ObservableCollection<LinkRow> Links { get; } = [];
    public IReadOnlyList<WorkRow> Targets { get; }
    public bool AllowChildren { get; }

    [ObservableProperty] public partial string ChildName { get; set; } = "";
    [ObservableProperty] public partial WorkRow? Target { get; set; }
    [ObservableProperty] public partial IssueRelationType Relation { get; set; } = IssueRelationType.RelatesTo;
    [ObservableProperty] public partial string LinkTitle { get; set; } = "";
    [ObservableProperty] public partial string LinkUrl { get; set; } = "";
    [ObservableProperty] public partial bool InvalidLink { get; private set; }
    [ObservableProperty] public partial bool DuplicateEdge { get; private set; }
    [ObservableProperty] public partial bool OpenFailed { get; set; }

    public bool HasPendingInput => !string.IsNullOrWhiteSpace(ChildName) || Target is not null
        || !string.IsNullOrWhiteSpace(LinkTitle) || !string.IsNullOrWhiteSpace(LinkUrl);

    public IssueDetails(IssueDto issue, string identifier, IReadOnlyList<WorkRow> rows,
        IReadOnlyList<IssueRelationDto> relations, IReadOnlyList<IssueBlockerDto> blockers,
        IReadOnlyList<IssueLinkDto> links)
    {
        AllowChildren = !issue.IsDraft;
        Targets = rows.Where(r => r.Project.Id == issue.ProjectId && r.Item.Id != issue.Id
            && !r.Item.IsDraft && !r.Item.IsArchived).OrderBy(r => r.Item.SequenceId).ToArray();
        var byParent = Targets.ToLookup(r => r.Item.ParentId);
        var visited = new HashSet<Guid> { issue.Id };
        var stack = new Stack<(WorkRow Row, int Depth)>();
        foreach (var row in byParent[issue.Id].Reverse())
            stack.Push((row, 0));
        while (stack.TryPop(out var next))
        {
            var id = next.Row.Item.Id;
            if (!visited.Add(id))
                continue;
            Children.Add(new(id, next.Row.ParentLabel, next.Depth));
            foreach (var row in byParent[id].Reverse())
                stack.Push((row, next.Depth + 1));
        }

        foreach (var relation in relations)
            Connections.Add(new(new(relation.RelatedIssueId, relation.RelationType),
                $"{identifier}-{relation.SequenceId}  {relation.Name}"));
        foreach (var blocker in blockers)
            Connections.Add(new(new(blocker.BlockedById, IssueRelationType.BlockedBy),
                $"{identifier}-{blocker.SequenceId}  {blocker.Name}"));
        _originalEdges = [.. Connections.Select(c => c.Edge)];
        foreach (var link in links)
            Links.Add(new(link.Id, link.Title, link.Url));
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
        if (child.Id is { } id)
            _detached.Add(id);
        Children.RemoveAt(index);
        while (index < Children.Count && !Children[index].Direct)
            Children.RemoveAt(index);
    }

    partial void OnTargetChanged(WorkRow? value) => DuplicateEdge = false;
    partial void OnRelationChanged(IssueRelationType value) => DuplicateEdge = false;

    [RelayCommand]
    private void Connect()
    {
        if (Target is not { } target)
            return;
        var edge = new IssueConnection(target.Item.Id, Relation);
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

    [RelayCommand]
    private void RemoveLink(LinkRow link)
    {
        if (Links.Remove(link) && link.Id is { } id)
            _removedLinks.Add(id);
    }

    public IssueDetailChanges? GetChanges()
    {
        var current = Connections.Select(c => c.Edge).ToHashSet();
        var additions = current.Except(_originalEdges).ToArray();
        var removals = _originalEdges.Except(current).ToArray();
        var children = Children.Where(c => c.Id is null).Select(c => c.Label).ToArray();
        var links = Links.Where(l => l.Id is null).Select(l => new NewIssueLink(l.Title, l.Url)).ToArray();
        if (children.Length + _detached.Count + additions.Length + removals.Length + links.Length + _removedLinks.Count == 0)
            return null;
        return new(children, [.. _detached], additions, removals, links, [.. _removedLinks]);
    }
}
