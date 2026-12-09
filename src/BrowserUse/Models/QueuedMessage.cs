using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using BrowserUse.Core.Extensions;
using BrowserUse.Core.Models;
using BrowserUse.Models.Enums;

namespace BrowserUse.Models;

/// <summary>
/// One message on a session's queue (a v4_session_input row).
/// </summary>
public record QueuedMessage
{
    [JsonPropertyName("id")]
    public required int Id { get; init; }

    [JsonPropertyName("sessionId")]
    public required Guid SessionId { get; init; }

    [JsonPropertyName("runId")]
    public required Guid RunId { get; init; }

    [JsonPropertyName("mode")]
    public required Mode Mode
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonPropertyName("status")]
    public required Status1 Status
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonPropertyName("text")]
    public required string Text
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("attachedFileIds")]
    public IReadOnlyList<Guid>? AttachedFileIds { get; init; }

    [JsonPropertyName("createdAt")]
    public required DateTimeOffset CreatedAt { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(QueuedMessage? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return Id.ValueEquals(other.Id)
            && SessionId.ValueEquals(other.SessionId)
            && RunId.ValueEquals(other.RunId)
            && Mode.ValueEquals(other.Mode)
            && Status.ValueEquals(other.Status)
            && Text.ValueEquals(other.Text)
            && AttachedFileIds.ValueEquals(other.AttachedFileIds)
            && CreatedAt.ValueEquals(other.CreatedAt)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(Id);
        hash.AddValue(SessionId);
        hash.AddValue(RunId);
        hash.AddValue(Mode);
        hash.AddValue(Status);
        hash.AddValue(Text);
        hash.AddValue(AttachedFileIds);
        hash.AddValue(CreatedAt);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
