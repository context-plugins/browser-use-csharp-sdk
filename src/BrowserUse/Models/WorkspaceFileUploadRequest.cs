using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;
using BrowserUse.Core.Extensions;
using BrowserUse.Core.Models;

namespace BrowserUse.Models;

public record WorkspaceFileUploadRequest
{
    [JsonPropertyName("files")]
    [MinLength(1)]
    [MaxLength(10)]
    public required IReadOnlyList<WorkspaceFileUploadItem> Files
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// When false, return 409 before reserving storage if any uploaded filename would replace an existing workspace file.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("allowOverrides")]
    public bool? AllowOverrides { get; init; } = true;

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(WorkspaceFileUploadRequest? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return Files.ValueEquals(other.Files)
            && AllowOverrides.ValueEquals(other.AllowOverrides)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(Files);
        hash.AddValue(AllowOverrides);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
