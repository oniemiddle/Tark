namespace Tark.Application.UseCases.Projects;

/// <summary>Updates the full aggregate in the transaction owned by the calling handler.</summary>
public interface IProjectCascadeDeleter
{
    Task DeleteAsync(Guid projectId, CancellationToken token);
}
