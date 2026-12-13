using Microsoft.Extensions.Logging;
using Tark.Application.Interfaces;

namespace Tark.Services;

public sealed class SettingsService(IApplicationPaths paths, ILogger<SettingsService> logger)
{
    private string WorkspaceFile => Path.Combine(paths.DataDirectory, "last-workspace");

    public Guid? LastWorkspace
    {
        get
        {
            try
            {
                if (File.Exists(WorkspaceFile) && Guid.TryParse(File.ReadAllText(WorkspaceFile), out var id))
                    return id;
            }
            catch (Exception ex) when (ex is IOException or UnauthorizedAccessException)
            {
                logger.LogWarning(ex, "Cannot read workspace preference.");
            }
            return null;
        }
        set
        {
            try
            {
                Directory.CreateDirectory(paths.DataDirectory);
                File.WriteAllText(WorkspaceFile, value.ToString());
            }
            catch (Exception ex) when (ex is IOException or UnauthorizedAccessException)
            {
                logger.LogWarning(ex, "Cannot save workspace preference.");
            }
        }
    }
}
