using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using BrowserUse.Core.Extensions;
using BrowserUse.Core.Models;
using BrowserUse.Models.Enums;

namespace BrowserUse.Models;

public record RunCreateResponse
{
    [JsonPropertyName("id")]
    public required Guid Id { get; init; }

    [JsonPropertyName("status")]
    public required Status Status
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonPropertyName("model")]
    public required string Model
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonPropertyName("sessionId")]
    public required Guid SessionId { get; init; }

    [JsonPropertyName("workspaceId")]
    public required Guid WorkspaceId { get; init; }

    [JsonPropertyName("eventsUrl")]
    public required string EventsUrl
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("missingFileIds")]
    public IReadOnlyList<Guid>? MissingFileIds { get; init; }

    /// <summary>
    /// Titles of opVaultId items that hold a credential but no 1Password website, so deriving their domains left them with nowhere to be typed. The run still starts without them; add a website to the item or pass opVaultAllowedDomains.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("skippedVaultItems")]
    public IReadOnlyList<string>? SkippedVaultItems { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(RunCreateResponse? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return Id.ValueEquals(other.Id)
            && Status.ValueEquals(other.Status)
            && Model.ValueEquals(other.Model)
            && SessionId.ValueEquals(other.SessionId)
            && WorkspaceId.ValueEquals(other.WorkspaceId)
            && EventsUrl.ValueEquals(other.EventsUrl)
            && MissingFileIds.ValueEquals(other.MissingFileIds)
            && SkippedVaultItems.ValueEquals(other.SkippedVaultItems)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(Id);
        hash.AddValue(Status);
        hash.AddValue(Model);
        hash.AddValue(SessionId);
        hash.AddValue(WorkspaceId);
        hash.AddValue(EventsUrl);
        hash.AddValue(MissingFileIds);
        hash.AddValue(SkippedVaultItems);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
