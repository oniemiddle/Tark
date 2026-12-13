namespace Tark.Application.UseCases.Workspaces;

public sealed class DuplicateWorkspaceSlugException(string slug)
    : InvalidOperationException($"A workspace with slug '{slug}' already exists.")
{
    public string Slug { get; } = slug;
}
