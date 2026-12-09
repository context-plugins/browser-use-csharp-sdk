using System;
using System.Text.Json.Serialization;
using BrowserUse.Core.Models;
using BrowserUse.Models.AnyOf;

namespace BrowserUse.Models;

/// <summary>
/// FastAPI wraps endpoint errors in a top-level ``detail`` field.
/// </summary>
public record ApiKeySpendLimitError
{
    [JsonPropertyName("detail")]
    public required DetailApiKeySpendLimitError Detail
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
