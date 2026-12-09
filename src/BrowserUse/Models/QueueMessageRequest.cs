using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;
using BrowserUse.Core.Extensions;
using BrowserUse.Core.Models;

namespace BrowserUse.Models;

/// <summary>
/// Send a message to a session. If the session is busy the message waits on
/// the queue and runs as the next turn; if idle it runs immediately.
/// <para>
/// Set <c>interrupt</c> to make it take effect now: the session's active run is
/// cancelled and this message drains straight after. Interrupt is a no-op when
/// the session is already idle, and BEST-EFFORT when busy — if the cancel can't
/// be delivered, the message stays queued and runs after the current turn.
/// </para>
/// </summary>
public record QueueMessageRequest
{
    [JsonPropertyName("text")]
    [MinLength(1)]
    public required string Text
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("interrupt")]
    public bool? Interrupt { get; init; } = false;

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("attachedFileIds")]
    [MaxLength(20)]
    public IReadOnlyList<Guid>? AttachedFileIds { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(QueueMessageRequest? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return Text.ValueEquals(other.Text)
            && Interrupt.ValueEquals(other.Interrupt)
            && AttachedFileIds.ValueEquals(other.AttachedFileIds)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(Text);
        hash.AddValue(Interrupt);
        hash.AddValue(AttachedFileIds);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
