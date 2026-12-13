using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;
using Tark.Application.Interfaces;

namespace Tark.Infrastructure.Data;

public sealed class DatabaseInitializer(IApplicationPaths paths, bool useDefaultLocation)
{
    public async Task<bool> InitializeAsync(AppDbContext context,
        Func<string, string, Task<bool>> confirmImport, CancellationToken token)
    {
        if (useDefaultLocation)
        {
            Directory.CreateDirectory(paths.DataDirectory);
            var target = paths.DatabaseFile;
            if (!File.Exists(target))
            {
                var candidates = new[] { Environment.CurrentDirectory, AppContext.BaseDirectory }
                    .Select(dir => Path.GetFullPath(Path.Combine(dir, "db.sqlite")))
                    .Distinct(OperatingSystem.IsWindows() ? StringComparer.OrdinalIgnoreCase : StringComparer.Ordinal)
                    .Where(File.Exists).ToArray();
                if (candidates.Length > 1)
                    throw new InvalidOperationException("Multiple databases found. Set ConnectionStrings__DefaultConnection to select one. " +
                        string.Join(", ", candidates));
                if (candidates.Length == 1)
                {
                    if (!await confirmImport(candidates[0], target))
                        return false;
                    await Task.Run(() => Import(candidates[0], target), token);
                }
            }
        }
        await context.Database.MigrateAsync(token);
        return true;
    }

    public static void Import(string source, string target)
    {
        // Keep the copy private until validation succeeds, including committed WAL changes.
        var temporary = target + "." + Guid.NewGuid().ToString("N") + ".tmp";
        try
        {
            using (var input = Open(source, SqliteOpenMode.ReadOnly))
            using (var output = Open(temporary, SqliteOpenMode.ReadWriteCreate))
            {
                input.BackupDatabase(output);
                using var check = output.CreateCommand();
                check.CommandText = "PRAGMA integrity_check";
                if (!Equals(check.ExecuteScalar(), "ok"))
                    throw new InvalidDataException("Database integrity check failed.");
                check.CommandText = "SELECT COUNT(*) FROM sqlite_master WHERE type='table' AND name IN ('Workspaces', 'ApplicationSettings', '__EFMigrationsHistory')";
                if (Convert.ToInt32(check.ExecuteScalar()) != 3)
                    throw new InvalidDataException("The selected file is not a migrated Tark database.");
            }
            File.Move(temporary, target, overwrite: false);
        }
        finally
        {
            File.Delete(temporary);
        }
    }

    private static SqliteConnection Open(string path, SqliteOpenMode mode)
    {
        var connection = new SqliteConnection(new SqliteConnectionStringBuilder
        {
            DataSource = path, Mode = mode, Pooling = false
        }.ToString());
        try
        {
            connection.Open();
            return connection;
        }
        catch
        {
            connection.Dispose();
            throw;
        }
    }
}
