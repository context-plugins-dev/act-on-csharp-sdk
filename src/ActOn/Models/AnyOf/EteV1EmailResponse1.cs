using System;
using System.Diagnostics.CodeAnalysis;
using System.Text.Json;
using System.Text.Json.Serialization;
using ActOn.Core.Extensions;
using ActOn.Core.Models;

namespace ActOn.Models.AnyOf;

[JsonConverter(typeof(EteV1EmailResponse1Converter))]
public record EteV1EmailResponse1
{
    private readonly Optional<InvalidTemplate400> _invalidTemplate400Value;

    private readonly Optional<Suppressed400> _suppressed400Value;

    private readonly Optional<UnknownArm> _unknownValue;

    private EteV1EmailResponse1(Optional<InvalidTemplate400> invalidTemplate400Value,
        Optional<Suppressed400> suppressed400Value,
        Optional<UnknownArm> unknownValue)
    {
        _invalidTemplate400Value = invalidTemplate400Value;
        _suppressed400Value = suppressed400Value;
        _unknownValue = unknownValue;
    }

    public static EteV1EmailResponse1 InvalidTemplate400(InvalidTemplate400 value) =>
        new(Optional<InvalidTemplate400>.Some(value), default, default);

    public static EteV1EmailResponse1 Suppressed400(Suppressed400 value) =>
        new(default, Optional<Suppressed400>.Some(value), default);

    internal static EteV1EmailResponse1 Unknown(JsonElement value) =>
        new(default, default, Optional<UnknownArm>.Some(new UnknownArm(value)));

    public bool TryGetInvalidTemplate400([NotNullWhen(true)] out InvalidTemplate400? value) =>
        _invalidTemplate400Value.TryGetValue(out value);

    public bool TryGetSuppressed400([NotNullWhen(true)] out Suppressed400? value) =>
        _suppressed400Value.TryGetValue(out value);

    public bool TryGetUnknown(out JsonElement value) => _unknownValue.TryGetValue(out value);

    public static implicit operator EteV1EmailResponse1(InvalidTemplate400 value) => InvalidTemplate400(value);

    public static implicit operator EteV1EmailResponse1(Suppressed400 value) => Suppressed400(value);

    public TResult Match<TResult>(Func<InvalidTemplate400, TResult> onInvalidTemplate400,
        Func<Suppressed400, TResult> onSuppressed400,
        Func<JsonElement, TResult> otherwise) =>
        this switch
        {
            _ when TryGetInvalidTemplate400(out var invalidTemplate400Value) => onInvalidTemplate400(
                invalidTemplate400Value),
            _ when TryGetSuppressed400(out var suppressed400Value) => onSuppressed400(suppressed400Value),
            _ when TryGetUnknown(out var unknownValue) => otherwise(unknownValue),
            _ => throw new InvalidOperationException($"{nameof(EteV1EmailResponse1)} holds no value.")
        };

    public void Match(Action<InvalidTemplate400> onInvalidTemplate400,
        Action<Suppressed400> onSuppressed400,
        Action<JsonElement> otherwise)
    {
        if (TryGetInvalidTemplate400(out var invalidTemplate400Value)) onInvalidTemplate400(invalidTemplate400Value);
        else if (TryGetSuppressed400(out var suppressed400Value)) onSuppressed400(suppressed400Value);
        else if (TryGetUnknown(out var unknownValue)) otherwise(unknownValue);
        else throw new InvalidOperationException($"{nameof(EteV1EmailResponse1)} holds no value.");
    }
}

file sealed class EteV1EmailResponse1Converter : JsonConverter<EteV1EmailResponse1>
{
    public override EteV1EmailResponse1 Read(ref Utf8JsonReader reader,
        Type typeToConvert,
        JsonSerializerOptions options)
    {
        using var doc = JsonDocument.ParseValue(ref reader);
        var root = doc.RootElement;
        if (JsonSerializer.TryDeserialize<InvalidTemplate400>(root, options, out var invalidTemplate400Value))
        {
            return EteV1EmailResponse1.InvalidTemplate400(invalidTemplate400Value);
        }
        if (JsonSerializer.TryDeserialize<Suppressed400>(root, options, out var suppressed400Value))
        {
            return EteV1EmailResponse1.Suppressed400(suppressed400Value);
        }
        return EteV1EmailResponse1.Unknown(root);
    }

    public override void Write(Utf8JsonWriter writer, EteV1EmailResponse1 value, JsonSerializerOptions options)
    {
        if (value.TryGetInvalidTemplate400(out var invalidTemplate400Value))
        {
            JsonSerializer.Serialize(writer, invalidTemplate400Value, options);
        }
        else if (value.TryGetSuppressed400(out var suppressed400Value))
        {
            JsonSerializer.Serialize(writer, suppressed400Value, options);
        }
        else if (value.TryGetUnknown(out var unknownValue))
        {
            unknownValue.WriteTo(writer);
        }
        else
        {
            throw new JsonException($"{nameof(EteV1EmailResponse1)} contains no valid value to serialize.");
        }
    }
}
