using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using BrowserUse.Core.Extensions;
using BrowserUse.Core.Models;

namespace BrowserUse.Models;

public record QueueListResponse
{
    [JsonPropertyName("queue")]
    public required IReadOnlyList<QueuedMessage> Queue
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("steeringCutoffs")]
    public IReadOnlyList<SteeringCutoff>? SteeringCutoffs { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(QueueListResponse? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return Queue.ValueEquals(other.Queue)
            && SteeringCutoffs.ValueEquals(other.SteeringCutoffs)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(Queue);
        hash.AddValue(SteeringCutoffs);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
