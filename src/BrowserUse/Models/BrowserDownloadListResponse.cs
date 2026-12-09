using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using BrowserUse.Core.Extensions;
using BrowserUse.Core.Models;

namespace BrowserUse.Models;

/// <summary>
/// Paginated list of browser downloads with optional presigned URLs.
/// </summary>
public record BrowserDownloadListResponse
{
    /// <summary>
    /// List of files downloaded by the browser
    /// </summary>
    [JsonPropertyName("files")]
    public required IReadOnlyList<BrowserDownloadFile> Files
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// Cursor for the next page. Pass as the <c>cursor</c> query parameter to fetch the next page.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("nextCursor")]
    public string? NextCursor { get; init; }

    /// <summary>
    /// Whether there are more files beyond this page.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("hasMore")]
    public bool? HasMore { get; init; } = false;

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(BrowserDownloadListResponse? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return Files.ValueEquals(other.Files)
            && NextCursor.ValueEquals(other.NextCursor)
            && HasMore.ValueEquals(other.HasMore)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(Files);
        hash.AddValue(NextCursor);
        hash.AddValue(HasMore);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
