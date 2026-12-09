using System;
using System.Diagnostics.CodeAnalysis;
using System.Text.Json;
using System.Text.Json.Serialization;
using BrowserUse.Core.Extensions;
using BrowserUse.Core.Models;

namespace BrowserUse.Models.AnyOf;

[JsonConverter(typeof(DetailApiKeySpendLimitErrorConverter))]
public record DetailApiKeySpendLimitError
{
    private readonly Optional<string> _stringValue;

    private readonly Optional<ApiKeySpendLimitDetail> _apiKeySpendLimitDetailValue;

    private readonly Optional<UnknownArm> _unknownValue;

    private DetailApiKeySpendLimitError(Optional<string> stringValue,
        Optional<ApiKeySpendLimitDetail> apiKeySpendLimitDetailValue,
        Optional<UnknownArm> unknownValue)
    {
        _stringValue = stringValue;
        _apiKeySpendLimitDetailValue = apiKeySpendLimitDetailValue;
        _unknownValue = unknownValue;
    }

    public static DetailApiKeySpendLimitError String(string value) =>
        new(Optional<string>.Some(value), default, default);

    public static DetailApiKeySpendLimitError ApiKeySpendLimitDetail(ApiKeySpendLimitDetail value) =>
        new(default, Optional<ApiKeySpendLimitDetail>.Some(value), default);

    internal static DetailApiKeySpendLimitError Unknown(JsonElement value) =>
        new(default, default, Optional<UnknownArm>.Some(new UnknownArm(value)));

    public bool TryGetString([NotNullWhen(true)] out string? value) => _stringValue.TryGetValue(out value);

    public bool TryGetApiKeySpendLimitDetail([NotNullWhen(true)] out ApiKeySpendLimitDetail? value) =>
        _apiKeySpendLimitDetailValue.TryGetValue(out value);

    public bool TryGetUnknown(out JsonElement value) => _unknownValue.TryGetValue(out value);

    public static implicit operator DetailApiKeySpendLimitError(string value) => String(value);

    public static implicit operator DetailApiKeySpendLimitError(ApiKeySpendLimitDetail value) =>
        ApiKeySpendLimitDetail(value);

    public TResult Match<TResult>(Func<string, TResult> onString,
        Func<ApiKeySpendLimitDetail, TResult> onApiKeySpendLimitDetail,
        Func<JsonElement, TResult> otherwise) =>
        this switch
        {
            _ when TryGetString(out var stringValue) => onString(stringValue),
            _ when TryGetApiKeySpendLimitDetail(out var apiKeySpendLimitDetailValue) => onApiKeySpendLimitDetail(
                apiKeySpendLimitDetailValue),
            _ when TryGetUnknown(out var unknownValue) => otherwise(unknownValue),
            _ => throw new InvalidOperationException($"{nameof(DetailApiKeySpendLimitError)} holds no value.")
        };

    public void Match(Action<string> onString,
        Action<ApiKeySpendLimitDetail> onApiKeySpendLimitDetail,
        Action<JsonElement> otherwise)
    {
        if (TryGetString(out var stringValue)) onString(stringValue);
        else if (TryGetApiKeySpendLimitDetail(out var apiKeySpendLimitDetailValue)) onApiKeySpendLimitDetail(
            apiKeySpendLimitDetailValue);
        else if (TryGetUnknown(out var unknownValue)) otherwise(unknownValue);
        else throw new InvalidOperationException($"{nameof(DetailApiKeySpendLimitError)} holds no value.");
    }

    public virtual bool Equals(DetailApiKeySpendLimitError? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return this switch
        {
            _ when TryGetString(out var value) => other.TryGetString(out var otherValue)
                && value.ValueEquals(otherValue),
            _ when TryGetApiKeySpendLimitDetail(out var value) => other.TryGetApiKeySpendLimitDetail(out var otherValue)
                && value.ValueEquals(otherValue),
            _ when TryGetUnknown(out var value) => other.TryGetUnknown(out var otherValue)
                && value.ValueEquals(otherValue),
            _ => false
        };
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);

        if (TryGetString(out var stringValue))
        {
            hash.Add(0);
            hash.AddValue(stringValue);
        }
        else if (TryGetApiKeySpendLimitDetail(out var apiKeySpendLimitDetailValue))
        {
            hash.Add(1);
            hash.AddValue(apiKeySpendLimitDetailValue);
        }
        else if (TryGetUnknown(out var unknownValue))
        {
            hash.Add(2);
            hash.AddValue(unknownValue);
        }

        return hash.ToHashCode();
    }
}

file sealed class DetailApiKeySpendLimitErrorConverter : JsonConverter<DetailApiKeySpendLimitError>
{
    public override DetailApiKeySpendLimitError Read(ref Utf8JsonReader reader,
        Type typeToConvert,
        JsonSerializerOptions options)
    {
        using var doc = JsonDocument.ParseValue(ref reader);
        var root = doc.RootElement;
        if (root.ValueKind == JsonValueKind.String)
        {
            var value = root.GetString()!;
            return DetailApiKeySpendLimitError.String(value);
        }
        if (JsonSerializer.TryDeserialize<ApiKeySpendLimitDetail>(root, options, out var apiKeySpendLimitDetailValue))
        {
            return DetailApiKeySpendLimitError.ApiKeySpendLimitDetail(apiKeySpendLimitDetailValue);
        }
        return DetailApiKeySpendLimitError.Unknown(root);
    }

    public override void Write(Utf8JsonWriter writer, DetailApiKeySpendLimitError value, JsonSerializerOptions options)
    {
        if (value.TryGetString(out var stringValue))
        {
            JsonSerializer.Serialize(writer, stringValue, options);
        }
        else if (value.TryGetApiKeySpendLimitDetail(out var apiKeySpendLimitDetailValue))
        {
            JsonSerializer.Serialize(writer, apiKeySpendLimitDetailValue, options);
        }
        else if (value.TryGetUnknown(out var unknownValue))
        {
            unknownValue.WriteTo(writer);
        }
        else
        {
            throw new JsonException($"{nameof(DetailApiKeySpendLimitError)} contains no valid value to serialize.");
        }
    }
}
