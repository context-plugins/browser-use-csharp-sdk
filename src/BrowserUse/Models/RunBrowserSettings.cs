using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;
using BrowserUse.Core.Extensions;
using BrowserUse.Core.Models;
using BrowserUse.Core.Validation.Attributes;
using BrowserUse.Models.Enums;

namespace BrowserUse.Models;

/// <summary>
/// Browser config, owned by the browser row (never the run). Follow-ups:
/// omitted fields inherit the session's prior browser; explicit values apply
/// only to newly provisioned browsers (a live browser is reused as-is).
/// Profile is the exception: a different profile → 400; an explicit value
/// mismatching the live browser's profile (incl. null vs a profiled browser)
/// declines reuse and provisions fresh. A live browser already matching the
/// requested profile is reused. Extensions are session-wide: follow-ups
/// inherit them, and a different set → 400 (see extensionIds).
/// </summary>
public record RunBrowserSettings
{
    /// <summary>
    /// ID of a browser profile to load into the session. Profiles persist cookies, local storage, and other browser state across sessions.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("profileId")]
    public Guid? ProfileId { get; init; }

    /// <summary>
    /// ISO country code to proxy the browser through. Defaults to US. Pass null to run without a proxy.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("proxyCountryCode")]
    public ProxyCountryCode? ProxyCountryCode { get; init; }

    /// <summary>
    /// Custom proxy for the browser. Overrides proxyCountryCode. Never stored or inherited by follow-up runs; pass it on each run that should use it.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("customProxy")]
    public CustomProxy? CustomProxy { get; init; }

    /// <summary>
    /// Custom screen width in pixels for the browser.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("screenWidth")]
    [Minimum(320)]
    [Maximum(6144)]
    public int? ScreenWidth { get; init; }

    /// <summary>
    /// Custom screen height in pixels for the browser.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("screenHeight")]
    [Minimum(320)]
    [Maximum(3456)]
    public int? ScreenHeight { get; init; }

    /// <summary>
    /// Let you or the agent resize the browser window over CDP. Resizing makes the browser easier to detect. API runs default to off. Follow-up runs inherit the value of the previous browser. The value applies only when the run starts a new browser.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("allowResizing")]
    public bool? AllowResizing { get; init; }

    /// <summary>
    /// Record the browser session to an mp4, retrievable via GET /browsers/{id} once the browser stops. API runs default to off; pass true to enable. Like other browser settings, this only applies when a new browser is provisioned: a follow-up that reuses the session's live browser keeps that browser's recording state. Ignored (always off) for Zero Data Retention projects.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("record")]
    public bool? Record { get; init; }

    /// <summary>
    /// Up to 3 ready extensions from POST /api/v4/extensions to install in every browser of the session. Follow-up runs inherit the session's extensions; passing a different set returns 400. After you delete an extension, omit extensionIds or pass the reduced set; later browsers skip deleted extensions. The agent is not told about installed extensions, so name any extension pages in the task.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("extensionIds")]
    [MaxLength(3)]
    public IReadOnlyList<Guid>? ExtensionIds { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(RunBrowserSettings? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return ProfileId.ValueEquals(other.ProfileId)
            && ProxyCountryCode.ValueEquals(other.ProxyCountryCode)
            && CustomProxy.ValueEquals(other.CustomProxy)
            && ScreenWidth.ValueEquals(other.ScreenWidth)
            && ScreenHeight.ValueEquals(other.ScreenHeight)
            && AllowResizing.ValueEquals(other.AllowResizing)
            && Record.ValueEquals(other.Record)
            && ExtensionIds.ValueEquals(other.ExtensionIds)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(ProfileId);
        hash.AddValue(ProxyCountryCode);
        hash.AddValue(CustomProxy);
        hash.AddValue(ScreenWidth);
        hash.AddValue(ScreenHeight);
        hash.AddValue(AllowResizing);
        hash.AddValue(Record);
        hash.AddValue(ExtensionIds);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
