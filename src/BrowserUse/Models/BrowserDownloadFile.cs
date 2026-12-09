using System;
using System.Text.Json.Serialization;
using BrowserUse.Core.Models;

namespace BrowserUse.Models;

/// <summary>
/// A single file the browser downloaded during the session., A file the agent has produced for the workspace. Shape mirrors V3
/// files (FileInfo) so a single UI component can render both.
/// </summary>
public record BrowserDownloadFile
{
    /// <summary>
    /// File name (basename relative to the session downloads prefix)
    /// </summary>
    [JsonPropertyName("path")]
    public required string Path
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// File size in bytes
    /// </summary>
    [JsonPropertyName("size")]
    public required int Size { get; init; }

    /// <summary>
    /// When the file was last modified in S3
    /// </summary>
    [JsonPropertyName("lastModified")]
    public required DateTimeOffset LastModified { get; init; }

    /// <summary>
    /// Presigned download URL (15 min expiry). Only included when <c>includeUrls=true</c>.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("url")]
    public string? Url { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
