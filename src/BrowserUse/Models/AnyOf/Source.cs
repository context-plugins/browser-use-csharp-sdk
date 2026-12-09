using System;
using System.Diagnostics.CodeAnalysis;
using System.Text.Json;
using System.Text.Json.Serialization;
using BrowserUse.Core.Extensions;
using BrowserUse.Core.Models;

namespace BrowserUse.Models.AnyOf;

[JsonConverter(typeof(SourceConverter))]
public record Source
{
    private readonly Optional<OnePasswordSecretSource> _onePasswordSecretSourceValue;

    private readonly Optional<InlineSecretSource> _inlineSecretSourceValue;

    private readonly Optional<UnknownArm> _unknownValue;

    private Source(Optional<OnePasswordSecretSource> onePasswordSecretSourceValue,
        Optional<InlineSecretSource> inlineSecretSourceValue,
        Optional<UnknownArm> unknownValue)
    {
        _onePasswordSecretSourceValue = onePasswordSecretSourceValue;
        _inlineSecretSourceValue = inlineSecretSourceValue;
        _unknownValue = unknownValue;
    }

    public static Source OnePasswordSecretSource(OnePasswordSecretSource value) =>
        new(Optional<OnePasswordSecretSource>.Some(value), default, default);

    public static Source InlineSecretSource(InlineSecretSource value) =>
        new(default, Optional<InlineSecretSource>.Some(value), default);

    internal static Source Unknown(JsonElement value) =>
        new(default, default, Optional<UnknownArm>.Some(new UnknownArm(value)));

    public bool TryGetOnePasswordSecretSource([NotNullWhen(true)] out OnePasswordSecretSource? value) =>
        _onePasswordSecretSourceValue.TryGetValue(out value);

    public bool TryGetInlineSecretSource([NotNullWhen(true)] out InlineSecretSource? value) =>
        _inlineSecretSourceValue.TryGetValue(out value);

    public bool TryGetUnknown(out JsonElement value) => _unknownValue.TryGetValue(out value);

    public static implicit operator Source(OnePasswordSecretSource value) => OnePasswordSecretSource(value);

    public static implicit operator Source(InlineSecretSource value) => InlineSecretSource(value);

    public TResult Match<TResult>(Func<OnePasswordSecretSource, TResult> onOnePasswordSecretSource,
        Func<InlineSecretSource, TResult> onInlineSecretSource,
        Func<JsonElement, TResult> otherwise) =>
        this switch
        {
            _ when TryGetOnePasswordSecretSource(out var onePasswordSecretSourceValue) => onOnePasswordSecretSource(
                onePasswordSecretSourceValue),
            _ when TryGetInlineSecretSource(out var inlineSecretSourceValue) => onInlineSecretSource(
                inlineSecretSourceValue),
            _ when TryGetUnknown(out var unknownValue) => otherwise(unknownValue),
            _ => throw new InvalidOperationException($"{nameof(Source)} holds no value.")
        };

    public void Match(Action<OnePasswordSecretSource> onOnePasswordSecretSource,
        Action<InlineSecretSource> onInlineSecretSource,
        Action<JsonElement> otherwise)
    {
        if (TryGetOnePasswordSecretSource(out var onePasswordSecretSourceValue)) onOnePasswordSecretSource(
            onePasswordSecretSourceValue);
        else if (TryGetInlineSecretSource(out var inlineSecretSourceValue)) onInlineSecretSource(
            inlineSecretSourceValue);
        else if (TryGetUnknown(out var unknownValue)) otherwise(unknownValue);
        else throw new InvalidOperationException($"{nameof(Source)} holds no value.");
    }

    public virtual bool Equals(Source? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return this switch
        {
            _ when TryGetOnePasswordSecretSource(out var value) => other.TryGetOnePasswordSecretSource(
                    out var otherValue)
                && value.ValueEquals(otherValue),
            _ when TryGetInlineSecretSource(out var value) => other.TryGetInlineSecretSource(out var otherValue)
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

        if (TryGetOnePasswordSecretSource(out var onePasswordSecretSourceValue))
        {
            hash.Add(0);
            hash.AddValue(onePasswordSecretSourceValue);
        }
        else if (TryGetInlineSecretSource(out var inlineSecretSourceValue))
        {
            hash.Add(1);
            hash.AddValue(inlineSecretSourceValue);
        }
        else if (TryGetUnknown(out var unknownValue))
        {
            hash.Add(2);
            hash.AddValue(unknownValue);
        }

        return hash.ToHashCode();
    }
}

file sealed class SourceConverter : JsonConverter<Source>
{
    public override Source Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
    {
        using var doc = JsonDocument.ParseValue(ref reader);
        var root = doc.RootElement;
        if (JsonSerializer.TryDeserialize<OnePasswordSecretSource>(root, options, out var onePasswordSecretSourceValue))
        {
            return Source.OnePasswordSecretSource(onePasswordSecretSourceValue);
        }
        if (JsonSerializer.TryDeserialize<InlineSecretSource>(root, options, out var inlineSecretSourceValue))
        {
            return Source.InlineSecretSource(inlineSecretSourceValue);
        }
        return Source.Unknown(root);
    }

    public override void Write(Utf8JsonWriter writer, Source value, JsonSerializerOptions options)
    {
        if (value.TryGetOnePasswordSecretSource(out var onePasswordSecretSourceValue))
        {
            JsonSerializer.Serialize(writer, onePasswordSecretSourceValue, options);
        }
        else if (value.TryGetInlineSecretSource(out var inlineSecretSourceValue))
        {
            JsonSerializer.Serialize(writer, inlineSecretSourceValue, options);
        }
        else if (value.TryGetUnknown(out var unknownValue))
        {
            unknownValue.WriteTo(writer);
        }
        else
        {
            throw new JsonException($"{nameof(Source)} contains no valid value to serialize.");
        }
    }
}
