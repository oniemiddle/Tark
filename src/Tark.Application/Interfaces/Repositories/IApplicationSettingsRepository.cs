using Tark.Domain;

namespace Tark.Application.Interfaces.Repositories;

public interface IApplicationSettingsRepository
{
    Task<ApplicationSettings?> FindAsync(
        CancellationToken cancellationToken);

    Task AddAsync(
        ApplicationSettings settings,
        CancellationToken cancellationToken);
}
