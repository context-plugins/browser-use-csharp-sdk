using System.Text.Json.Serialization;
using BrowserUse.Core.Models;

namespace BrowserUse.Models;

public record Browsers403ErrorCreateBrowserSessionBrowsersPost
{
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("detail")]
    public string? Detail { get; init; } = "Maximum session timeout is 4 hours (240 minutes).";

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
