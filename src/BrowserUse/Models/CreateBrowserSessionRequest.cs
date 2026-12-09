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
/// Request model for creating a browser session.
/// </summary>
public record CreateBrowserSessionRequest
{
    /// <summary>
    /// The ID of the profile to use for the session
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("profileId")]
    public Guid? ProfileId { get; init; }

    /// <summary>
    /// Country code for proxy location. Defaults to US. Set to null to disable proxy.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("proxyCountryCode")]
    public ProxyCountryCode? ProxyCountryCode { get; init; }

    /// <summary>
    /// Labels for this browser. Up to 10 key-value pairs. Filterable on the browsers list and in the dashboard history.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("metadata")]
    public IReadOnlyDictionary<string, string>? Metadata
    {
        get;
        init => field = value?.ToOrdinalDictionary();
    }

    /// <summary>
    /// The timeout for the session in minutes. All users can use up to 240 minutes (4 hours). Browser sessions are charged $0.02/hour.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("timeout")]
    public int? Timeout { get; init; } = 60;

    /// <summary>
    /// Custom screen width in pixels for the browser.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("browserScreenWidth")]
    [Minimum(320)]
    [Maximum(6144)]
    public int? BrowserScreenWidth { get; init; }

    /// <summary>
    /// Custom screen height in pixels for the browser.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("browserScreenHeight")]
    [Minimum(320)]
    [Maximum(3456)]
    public int? BrowserScreenHeight { get; init; }

    /// <summary>
    /// Whether to allow the browser to be resized during the session (not recommended since it reduces stealthiness).
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("allowResizing")]
    public bool? AllowResizing { get; init; } = false;

    /// <summary>
    /// Whether Chrome renders PDFs in a tab. Set to false to stop the in-tab render; the file is saved to the session's download directory either way.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("pdfRendererEnabled")]
    public bool? PdfRendererEnabled { get; init; } = true;

    /// <summary>
    /// Whether the browser detects and solves CAPTCHAs on its own. Set to false to handle CAPTCHAs yourself. Defaults to true.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("solveCaptchas")]
    public bool? SolveCaptchas { get; init; } = true;

    /// <summary>
    /// Custom proxy settings to use for the session. If not provided, our proxies will be used.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("customProxy")]
    public CustomProxy? CustomProxy { get; init; }

    /// <summary>
    /// If True, enables session recording. Defaults to False.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("enableRecording")]
    public bool? EnableRecording { get; init; } = false;

    /// <summary>
    /// Up to 3 ready extensions from POST /api/v4/extensions to install before the browser starts.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("extensionIds")]
    [MaxLength(3)]
    public IReadOnlyList<Guid>? ExtensionIds { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(CreateBrowserSessionRequest? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return ProfileId.ValueEquals(other.ProfileId)
            && ProxyCountryCode.ValueEquals(other.ProxyCountryCode)
            && Metadata.ValueEquals(other.Metadata)
            && Timeout.ValueEquals(other.Timeout)
            && BrowserScreenWidth.ValueEquals(other.BrowserScreenWidth)
            && BrowserScreenHeight.ValueEquals(other.BrowserScreenHeight)
            && AllowResizing.ValueEquals(other.AllowResizing)
            && PdfRendererEnabled.ValueEquals(other.PdfRendererEnabled)
            && SolveCaptchas.ValueEquals(other.SolveCaptchas)
            && CustomProxy.ValueEquals(other.CustomProxy)
            && EnableRecording.ValueEquals(other.EnableRecording)
            && ExtensionIds.ValueEquals(other.ExtensionIds)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(ProfileId);
        hash.AddValue(ProxyCountryCode);
        hash.AddValue(Metadata);
        hash.AddValue(Timeout);
        hash.AddValue(BrowserScreenWidth);
        hash.AddValue(BrowserScreenHeight);
        hash.AddValue(AllowResizing);
        hash.AddValue(PdfRendererEnabled);
        hash.AddValue(SolveCaptchas);
        hash.AddValue(CustomProxy);
        hash.AddValue(EnableRecording);
        hash.AddValue(ExtensionIds);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
