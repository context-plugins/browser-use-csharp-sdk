using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using BrowserUse.Core.Extensions;
using BrowserUse.Core.Models;

namespace BrowserUse.Models;

/// <summary>
/// Response model for paginated profile list requests.
/// </summary>
public record ProfileListResponse
{
    /// <summary>
    /// List of profile views for the current page
    /// </summary>
    [JsonPropertyName("items")]
    public required IReadOnlyList<ProfileView> Items
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// Total number of items in the list
    /// </summary>
    [JsonPropertyName("totalItems")]
    public required int TotalItems { get; init; }

    /// <summary>
    /// Page number
    /// </summary>
    [JsonPropertyName("pageNumber")]
    public required int PageNumber { get; init; }

    /// <summary>
    /// Number of items per page
    /// </summary>
    [JsonPropertyName("pageSize")]
    public required int PageSize { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(ProfileListResponse? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return Items.ValueEquals(other.Items)
            && TotalItems.ValueEquals(other.TotalItems)
            && PageNumber.ValueEquals(other.PageNumber)
            && PageSize.ValueEquals(other.PageSize)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(Items);
        hash.AddValue(TotalItems);
        hash.AddValue(PageNumber);
        hash.AddValue(PageSize);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
