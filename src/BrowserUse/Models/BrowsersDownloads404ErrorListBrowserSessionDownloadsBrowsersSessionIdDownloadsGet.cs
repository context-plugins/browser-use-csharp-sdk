using System.Text.Json.Serialization;
using BrowserUse.Core.Models;

namespace BrowserUse.Models;

public record BrowsersDownloads404ErrorListBrowserSessionDownloadsBrowsersSessionIdDownloadsGet
{
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("detail")]
    public string? Detail { get; init; } = "Session not found";

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
