using System;
using System.Text.Json.Serialization;
using BrowserUse.Core.Models;
using BrowserUse.Models.AnyOf;

namespace BrowserUse.Models;

/// <summary>
/// Set the maximum spend for the active run in a session.
/// </summary>
public record SessionCostCapRequest
{
    [JsonPropertyName("maxCostUsd")]
    public required MaxCostUsd MaxCostUsd
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
