using Mediator;

using Tark.Application.Interfaces.Repositories;
using Tark.Domain.Enums;

namespace Tark.Application.UseCases.Issues;

public sealed record IssueConnection(Guid TargetId, IssueRelationType Type, bool BlocksTarget = false);
public sealed record NewIssueLink(string Title, string Url);

/// <summary>Only explicit edits, committed with the parent work item.</summary>
public sealed record IssueDetailChanges(
    IReadOnlyList<string> Children,
    IReadOnlyList<Guid> Attach,
    IReadOnlyList<Guid> Detach,
    IReadOnlyList<IssueConnection> Connect,
    IReadOnlyList<IssueConnection> Disconnect,
    IReadOnlyList<NewIssueLink> Links,
    IReadOnlyList<Guid> RemoveLinks)
{
    internal async Task ApplyAsync(Guid id, IIssueRepository repository, ISender sender, CancellationToken token)
    {
        if (Detach.Count > 0)
        {
            var children = await repository.ListSubIssuesAsync(id, token);
            foreach (var childId in Detach)
                if (!children.Any(c => c.Id == childId) || !await sender.Send(new RemoveSubIssueCommand(childId), token))
                    throw new InvalidOperationException("Sub-item no longer belongs to this issue.");
        }
        foreach (var childId in Attach)
            await sender.Send(new AttachSubIssueCommand(id, childId), token);
        foreach (var name in Children)
            await sender.Send(new AddSubIssueCommand(id, name), token);

        foreach (var edge in Disconnect)
        {
            var removed = edge.Type == IssueRelationType.BlockedBy
                ? await sender.Send(new RemoveIssueBlockerCommand(
                    edge.BlocksTarget ? edge.TargetId : id, edge.BlocksTarget ? id : edge.TargetId), token)
                : await sender.Send(new RemoveIssueRelationCommand(id, edge.TargetId, edge.Type), token);
            if (!removed)
                throw new InvalidOperationException("Relation no longer exists.");
        }
        foreach (var edge in Connect)
        {
            var added = edge.Type == IssueRelationType.BlockedBy
                ? await sender.Send(new AddIssueBlockerCommand(
                    edge.BlocksTarget ? edge.TargetId : id, edge.BlocksTarget ? id : edge.TargetId), token)
                : await sender.Send(new AddIssueRelationCommand(id, edge.TargetId, edge.Type), token);
            if (!added)
                throw new InvalidOperationException("Related issue no longer exists.");
        }

        if (RemoveLinks.Count > 0)
        {
            var links = await repository.ListLinksAsync(id, token);
            foreach (var linkId in RemoveLinks)
                if (!links.Any(l => l.Id == linkId) || !await sender.Send(new RemoveIssueLinkCommand(linkId), token))
                    throw new InvalidOperationException("Link no longer belongs to this issue.");
        }
        foreach (var link in Links)
            await sender.Send(new AddIssueLinkCommand(new(id, link.Title, link.Url)), token);
    }
}
