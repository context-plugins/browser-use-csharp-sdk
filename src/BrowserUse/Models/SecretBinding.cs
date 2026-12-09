using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;
using BrowserUse.Core.Extensions;
using BrowserUse.Core.Models;
using BrowserUse.Models.AnyOf;

namespace BrowserUse.Models;

/// <summary>
/// One credential this run may have typed into a browser field.
/// <para>
/// The value never reaches the agent. It is encrypted at rest, kept out of the
/// worker payload, and typed straight into the focused field by the server when
/// the agent asks for the alias by name — and only while the page it is typing
/// into is on one of <c>allowedDomains</c>.
/// </para>
/// <para>
/// Run-scoped: bindings die with the run, so a follow-up run that needs the same
/// credential must send it again.
/// </para>
/// </summary>
public record SecretBinding
{
    /// <summary>
    /// Name the agent refers to this secret by, e.g. "github_password".
    /// </summary>
    [JsonPropertyName("alias")]
    public required string Alias
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonPropertyName("source")]
    public required Source Source
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// Hosts the secret may be typed into, e.g. ["github.com"]. A host covers its subdomains. Bare hostnames only — no scheme, port, path, or wildcard.
    /// </summary>
    [JsonPropertyName("allowedDomains")]
    [MinLength(1)]
    [MaxLength(20)]
    public required IReadOnlyList<string> AllowedDomains
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(SecretBinding? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return Alias.ValueEquals(other.Alias)
            && Source.ValueEquals(other.Source)
            && AllowedDomains.ValueEquals(other.AllowedDomains)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(Alias);
        hash.AddValue(Source);
        hash.AddValue(AllowedDomains);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
