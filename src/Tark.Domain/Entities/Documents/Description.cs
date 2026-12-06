namespace Tark.Domain.Entities.Documents;

public sealed class Description : Entity
{
    public string? DescriptionJson { get; private set; }

    public string? DescriptionHtml { get; private set; }

    private Description()
    {
    }

    public Description(
        string? descriptionJson = null,
        string? descriptionHtml = null)
    {
        DescriptionJson = descriptionJson;
        DescriptionHtml = descriptionHtml;
    }

    public void Update(
        string? descriptionJson,
        string? descriptionHtml)
    {
        DescriptionJson = descriptionJson;
        DescriptionHtml = descriptionHtml;
    }
}
