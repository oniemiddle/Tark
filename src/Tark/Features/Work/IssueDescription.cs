using System.Net;

using Tark.Application.DTOs;

using TKCode.Arc;

namespace Tark.ViewModels;

public sealed class IssueDescription(IssueDto? original)
{
    public string? InitialHtml => original?.DescriptionHtml
        ?? WebUtility.HtmlEncode(original?.DescriptionStripped)?.ReplaceLineEndings("<br>");
    public RichTextValue? Changes { get; set; }

    // Keep the original payload intact when only metadata changed. Once the
    // HTML is edited it becomes the source of truth, so the legacy JSON is
    // cleared instead of disagreeing with the new content.
    public string? Json => Changes is null ? original?.DescriptionJson : null;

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
