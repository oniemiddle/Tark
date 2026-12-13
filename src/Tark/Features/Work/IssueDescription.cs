using System.Net;

using Tark.Application.DTOs;

using TKCode.Arc;

namespace Tark.ViewModels;

public sealed class IssueDescription(IssueDto? original)
{
    // Keep the original payload intact when only metadata changed.
    public bool IsReadOnly => original?.DescriptionJson is not null;
    public string? InitialHtml => original?.DescriptionHtml
        ?? WebUtility.HtmlEncode(original?.DescriptionStripped)?.ReplaceLineEndings("<br>");
    public RichTextValue? Changes { get; set; }

    public string? Html => Changes switch
    {
        null => original?.DescriptionHtml,
        { IsEmpty: true } => null,
        _ => Changes.Html
    };

    public string? Text => Changes switch
    {
        null => original?.DescriptionStripped,
        { IsEmpty: true } => null,
        _ => Changes.Text
    };
}
