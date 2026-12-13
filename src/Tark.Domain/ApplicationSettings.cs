namespace Tark.Domain;

public sealed class ApplicationSettings
{
    public int Id { get; private set; } = 1;

    public bool IsSetupCompleted { get; set; }

    public Guid? LastWorkspaceId { get; set; }

    public string DataDirectory { get; set; } = string.Empty;

    public string Theme { get; set; } = "System";

    private ApplicationSettings() { }

    public static ApplicationSettings CreateDefault()
    {
        return new ApplicationSettings();
    }
}
