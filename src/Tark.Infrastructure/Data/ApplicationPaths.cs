using Microsoft.Data.Sqlite;
using Tark.Application.Interfaces;

namespace Tark.Infrastructure.Data;

public sealed class ApplicationPaths(string root) : IApplicationPaths
{
    public static ApplicationPaths Default
    {
        get
        {
            var directory = Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData);
            if (string.IsNullOrWhiteSpace(directory))
                throw new InvalidOperationException("Local application data directory is unavailable.");
            return new ApplicationPaths(Path.Combine(directory, "Tark"));
        }
    }

    public string DataDirectory { get; } = Path.GetFullPath(root);
    public string DatabaseFile => Path.Combine(DataDirectory, "db.sqlite");
    public string LogsDirectory => Path.Combine(DataDirectory, "logs");
    public string BackupsDirectory => Path.Combine(DataDirectory, "backups");

    public static string Resolve(string? configured, IApplicationPaths paths) =>
        string.IsNullOrWhiteSpace(configured)
            ? new SqliteConnectionStringBuilder { DataSource = paths.DatabaseFile }.ToString()
            : configured;
}
