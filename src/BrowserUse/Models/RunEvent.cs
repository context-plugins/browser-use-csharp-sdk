using System;
using System.Collections.Generic;
using System.Text.Json;
using System.Text.Json.Serialization;
using BrowserUse.Core.Extensions;
using BrowserUse.Core.Models;

namespace BrowserUse.Models;

public record RunEvent
{
    [JsonPropertyName("runId")]
    public required Guid RunId { get; init; }

    [JsonPropertyName("id")]
    public required int Id { get; init; }

    [JsonPropertyName("ts")]
    public required DateTimeOffset Ts { get; init; }

    [JsonPropertyName("type")]
    public required string Type
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonPropertyName("data")]
    public required IReadOnlyDictionary<string, JsonElement> Data
    {
        get;
        init => field = (value ?? throw new ArgumentNullException(nameof(value))).ToOrdinalDictionary();
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(RunEvent? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return RunId.ValueEquals(other.RunId)
            && Id.ValueEquals(other.Id)
            && Ts.ValueEquals(other.Ts)
            && Type.ValueEquals(other.Type)
            && Data.ValueEquals(other.Data)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(RunId);
        hash.AddValue(Id);
        hash.AddValue(Ts);
        hash.AddValue(Type);
        hash.AddValue(Data);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
