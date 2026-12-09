using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;
using BrowserUse.Core.Models;
using BrowserUse.Core.Validation.Attributes;

namespace BrowserUse.Models;

/// <summary>
/// Custom proxy settings to use for the session. If not provided, our proxies will be used., Custom proxy for the browser. Overrides proxyCountryCode. Never stored or inherited by follow-up runs; pass it on each run that should use it.
/// </summary>
public record CustomProxy1
{
    /// <summary>
    /// Host of the proxy.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("host")]
    [StringLength(255, MinimumLength = 1)]
    public string? Host { get; init; }

    /// <summary>
    /// Port of the proxy.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("port")]
    [Minimum(1)]
    [Maximum(65535)]
    public int? Port { get; init; }

    /// <summary>
    /// Username for proxy authentication.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("username")]
    [StringLength(255, MinimumLength = 1)]
    public string? Username { get; init; }

    /// <summary>
    /// Password for proxy authentication.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("password")]
    [StringLength(255, MinimumLength = 1)]
    public string? Password { get; init; }

    /// <summary>
    /// Ignore TLS certificate errors. Enable this if your proxy uses a self-signed or untrusted certificate (e.g. Burp Suite, corporate proxies).
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ignoreCertErrors")]
    public bool? IgnoreCertErrors { get; init; } = false;

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
