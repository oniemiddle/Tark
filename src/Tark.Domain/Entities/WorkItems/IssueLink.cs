namespace Tark.Domain.Entities.WorkItems;

public sealed class IssueLink : Entity
{
    public Guid IssueId { get; private set; }

    public string Url { get; private set; }

    public string Title { get; private set; }

    private IssueLink()
    {
        Url = string.Empty;
        Title = string.Empty;
    }

    public IssueLink(Guid issueId, string title, string url)
    {
        ArgumentOutOfRangeException.ThrowIfEqual(issueId, Guid.Empty);
        ArgumentException.ThrowIfNullOrWhiteSpace(title);
        ArgumentException.ThrowIfNullOrWhiteSpace(url);

        IssueId = issueId;
        Title = title.Trim();
        Url = url.Trim();
    }

    public void Update(string title, string url)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(title);
        ArgumentException.ThrowIfNullOrWhiteSpace(url);

        Title = title.Trim();
        Url = url.Trim();
    }
}
