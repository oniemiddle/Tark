namespace Tark.Application.DTOs;

public sealed record SetupDto(
    string FirstWorkspace);

public sealed record StartupStateDto(
    bool IsSetupCompleted,
    IReadOnlyList<WorkspaceDto> Workspaces,
    Guid? LastWorkspaceId)
{
    public bool RequiresSetup => !IsSetupCompleted || Workspaces.Count == 0;
}
