using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using BrowserUse.Core.Extensions;
using BrowserUse.Core.Models;

namespace BrowserUse.Models;

/// <summary>
/// One entry per session (the session's most recent run), most-recent first.
/// <para>
/// A V4 session is a conversation: every follow-up run reuses the same
/// public_session_id. GET /api/v4/runs returns one row per RUN, so callers that
/// want a list of distinct *sessions* (e.g. the recent-sessions panel) should
/// use this instead of de-duplicating runs client-side.
/// </para>
/// </summary>
public record SessionListResponse
{
    [JsonPropertyName("sessions")]
    public required IReadOnlyList<SessionInfo> Sessions
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("nextCursor")]
    public string? NextCursor { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("hasMore")]
    public bool? HasMore { get; init; } = false;

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(SessionListResponse? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return Sessions.ValueEquals(other.Sessions)
            && NextCursor.ValueEquals(other.NextCursor)
            && HasMore.ValueEquals(other.HasMore)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(Sessions);
        hash.AddValue(NextCursor);
        hash.AddValue(HasMore);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
