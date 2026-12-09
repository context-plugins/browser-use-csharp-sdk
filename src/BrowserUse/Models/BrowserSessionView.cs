using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;
using BrowserUse.Core.Extensions;
using BrowserUse.Core.Models;
using BrowserUse.Models.Enums;

namespace BrowserUse.Models;

/// <summary>
/// View model for representing a browser session.
/// </summary>
public record BrowserSessionView
{
    /// <summary>
    /// Unique identifier for the session
    /// </summary>
    [JsonPropertyName("id")]
    public required Guid Id { get; init; }

    [JsonPropertyName("status")]
    public required BrowserSessionStatus2 Status
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// URL where the browser can be viewed live in real-time
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("liveUrl")]
    public string? LiveUrl { get; init; }

    /// <summary>
    /// Chrome DevTools Protocol URL for browser automation
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("cdpUrl")]
    public string? CdpUrl { get; init; }

    /// <summary>
    /// Timestamp when the session will timeout
    /// </summary>
    [JsonPropertyName("timeoutAt")]
    public required DateTimeOffset TimeoutAt { get; init; }

    /// <summary>
    /// Timestamp when the session was created and started
    /// </summary>
    [JsonPropertyName("startedAt")]
    public required DateTimeOffset StartedAt { get; init; }

    /// <summary>
    /// Timestamp when the session was stopped (None if still active)
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("finishedAt")]
    public DateTimeOffset? FinishedAt { get; init; }

    /// <summary>
    /// Amount of proxy data used in MB
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("proxyUsedMb")]
    [RegularExpression("^(?!^[-+.]*$)[+-]?0*\\d*\\.?\\d*$")]
    public string? ProxyUsedMb { get; init; } = "0";

    /// <summary>
    /// Cost of proxy usage in USD
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("proxyCost")]
    [RegularExpression("^(?!^[-+.]*$)[+-]?0*\\d*\\.?\\d*$")]
    public string? ProxyCost { get; init; } = "0";

    /// <summary>
    /// Cost of browser session hosting in USD
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("browserCost")]
    [RegularExpression("^(?!^[-+.]*$)[+-]?0*\\d*\\.?\\d*$")]
    public string? BrowserCost { get; init; } = "0";

    /// <summary>
    /// ID of the agent session that created this browser (None for standalone BaaS sessions)
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("agentSessionId")]
    public Guid? AgentSessionId { get; init; }

    /// <summary>
    /// Presigned URL to download the session recording, if recording was enabled. Only populated on GET /api/v2/browsers/{session_id}: the upload starts when the browser stops, so it is never ready in the stop response.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("recordingUrl")]
    public string? RecordingUrl { get; init; }

    /// <summary>
    /// False when a recording can never appear for this session: recording was disabled, or the browser stopped long enough ago that the upload is not coming. Only ever false from proof, so a failed recording lookup leaves it true. Clients polling for <c>recordingUrl</c> must stop when this is false.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("recordingAvailable")]
    public bool? RecordingAvailable { get; init; } = true;

    /// <summary>
    /// Caller-supplied labels set when the browser was created.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("metadata")]
    public IReadOnlyDictionary<string, string>? Metadata
    {
        get;
        init => field = value?.ToOrdinalDictionary();
    }

    /// <summary>
    /// Extensions installed in the browser, in the order of <c>extensionIds</c>.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("extensions")]
    public IReadOnlyList<BrowserExtensionView>? Extensions { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(BrowserSessionView? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return Id.ValueEquals(other.Id)
            && Status.ValueEquals(other.Status)
            && LiveUrl.ValueEquals(other.LiveUrl)
            && CdpUrl.ValueEquals(other.CdpUrl)
            && TimeoutAt.ValueEquals(other.TimeoutAt)
            && StartedAt.ValueEquals(other.StartedAt)
            && FinishedAt.ValueEquals(other.FinishedAt)
            && ProxyUsedMb.ValueEquals(other.ProxyUsedMb)
            && ProxyCost.ValueEquals(other.ProxyCost)
            && BrowserCost.ValueEquals(other.BrowserCost)
            && AgentSessionId.ValueEquals(other.AgentSessionId)
            && RecordingUrl.ValueEquals(other.RecordingUrl)
            && RecordingAvailable.ValueEquals(other.RecordingAvailable)
            && Metadata.ValueEquals(other.Metadata)
            && Extensions.ValueEquals(other.Extensions)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(Id);
        hash.AddValue(Status);
        hash.AddValue(LiveUrl);
        hash.AddValue(CdpUrl);
        hash.AddValue(TimeoutAt);
        hash.AddValue(StartedAt);
        hash.AddValue(FinishedAt);
        hash.AddValue(ProxyUsedMb);
        hash.AddValue(ProxyCost);
        hash.AddValue(BrowserCost);
        hash.AddValue(AgentSessionId);
        hash.AddValue(RecordingUrl);
        hash.AddValue(RecordingAvailable);
        hash.AddValue(Metadata);
        hash.AddValue(Extensions);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
