using Tark.Domain;

namespace Tark.Application.Interfaces.Repositories;

public interface IApplicationSettingsRepository
{
    Task<ApplicationSettings> GetAsync(
        CancellationToken cancellationToken);

    Task SaveAsync(
        ApplicationSettings settings,
        CancellationToken cancellationToken);
}
