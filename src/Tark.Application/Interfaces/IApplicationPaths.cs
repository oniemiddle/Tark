namespace Tark.Application.Interfaces;

public interface IApplicationPaths
{
    string DataDirectory { get; }
    string DatabaseFile { get; }
    string LogsDirectory { get; }
    string BackupsDirectory { get; }
}
