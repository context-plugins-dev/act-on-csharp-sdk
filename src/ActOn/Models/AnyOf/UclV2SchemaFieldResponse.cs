using System;
using System.Diagnostics.CodeAnalysis;
using System.Text.Json;
using System.Text.Json.Serialization;
using ActOn.Core.Extensions;
using ActOn.Core.Models;

namespace ActOn.Models.AnyOf;

[JsonConverter(typeof(UclV2SchemaFieldResponseConverter))]
public record UclV2SchemaFieldResponse
{
    private readonly Optional<NewStandardField> _newStandardFieldValue;

    private readonly Optional<NewCustomField> _newCustomFieldValue;

    private readonly Optional<UnknownArm> _unknownValue;

    private UclV2SchemaFieldResponse(Optional<NewStandardField> newStandardFieldValue,
        Optional<NewCustomField> newCustomFieldValue,
        Optional<UnknownArm> unknownValue)
    {
        _newStandardFieldValue = newStandardFieldValue;
        _newCustomFieldValue = newCustomFieldValue;
        _unknownValue = unknownValue;
    }

    public static UclV2SchemaFieldResponse NewStandardField(NewStandardField value) =>
        new(Optional<NewStandardField>.Some(value), default, default);

    public static UclV2SchemaFieldResponse NewCustomField(NewCustomField value) =>
        new(default, Optional<NewCustomField>.Some(value), default);

    internal static UclV2SchemaFieldResponse Unknown(JsonElement value) =>
        new(default, default, Optional<UnknownArm>.Some(new UnknownArm(value)));

    public bool TryGetNewStandardField([NotNullWhen(true)] out NewStandardField? value) =>
        _newStandardFieldValue.TryGetValue(out value);

    public bool TryGetNewCustomField([NotNullWhen(true)] out NewCustomField? value) =>
        _newCustomFieldValue.TryGetValue(out value);

    public bool TryGetUnknown(out JsonElement value) => _unknownValue.TryGetValue(out value);

    public static implicit operator UclV2SchemaFieldResponse(NewStandardField value) => NewStandardField(value);

    public static implicit operator UclV2SchemaFieldResponse(NewCustomField value) => NewCustomField(value);

    public TResult Match<TResult>(Func<NewStandardField, TResult> onNewStandardField,
        Func<NewCustomField, TResult> onNewCustomField,
        Func<JsonElement, TResult> otherwise) =>
        this switch
        {
            _ when TryGetNewStandardField(out var newStandardFieldValue) => onNewStandardField(newStandardFieldValue),
            _ when TryGetNewCustomField(out var newCustomFieldValue) => onNewCustomField(newCustomFieldValue),
            _ when TryGetUnknown(out var unknownValue) => otherwise(unknownValue),
            _ => throw new InvalidOperationException($"{nameof(UclV2SchemaFieldResponse)} holds no value.")
        };

    public void Match(Action<NewStandardField> onNewStandardField,
        Action<NewCustomField> onNewCustomField,
        Action<JsonElement> otherwise)
    {
        if (TryGetNewStandardField(out var newStandardFieldValue)) onNewStandardField(newStandardFieldValue);
        else if (TryGetNewCustomField(out var newCustomFieldValue)) onNewCustomField(newCustomFieldValue);
        else if (TryGetUnknown(out var unknownValue)) otherwise(unknownValue);
        else throw new InvalidOperationException($"{nameof(UclV2SchemaFieldResponse)} holds no value.");
    }

    public virtual bool Equals(UclV2SchemaFieldResponse? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return this switch
        {
            _ when TryGetNewStandardField(out var value) => other.TryGetNewStandardField(out var otherValue)
                && value.ValueEquals(otherValue),
            _ when TryGetNewCustomField(out var value) => other.TryGetNewCustomField(out var otherValue)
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

        if (TryGetNewStandardField(out var newStandardFieldValue))
        {
            hash.Add(0);
            hash.AddValue(newStandardFieldValue);
        }
        else if (TryGetNewCustomField(out var newCustomFieldValue))
        {
            hash.Add(1);
            hash.AddValue(newCustomFieldValue);
        }
        else if (TryGetUnknown(out var unknownValue))
        {
            hash.Add(2);
            hash.AddValue(unknownValue);
        }

        return hash.ToHashCode();
    }
}

file sealed class UclV2SchemaFieldResponseConverter : JsonConverter<UclV2SchemaFieldResponse>
{
    public override UclV2SchemaFieldResponse Read(ref Utf8JsonReader reader,
        Type typeToConvert,
        JsonSerializerOptions options)
    {
        using var doc = JsonDocument.ParseValue(ref reader);
        var root = doc.RootElement;
        if (JsonSerializer.TryDeserialize<NewStandardField>(root, options, out var newStandardFieldValue))
        {
            return UclV2SchemaFieldResponse.NewStandardField(newStandardFieldValue);
        }
        if (JsonSerializer.TryDeserialize<NewCustomField>(root, options, out var newCustomFieldValue))
        {
            return UclV2SchemaFieldResponse.NewCustomField(newCustomFieldValue);
        }
        return UclV2SchemaFieldResponse.Unknown(root);
    }

    public override void Write(Utf8JsonWriter writer, UclV2SchemaFieldResponse value, JsonSerializerOptions options)
    {
        if (value.TryGetNewStandardField(out var newStandardFieldValue))
        {
            JsonSerializer.Serialize(writer, newStandardFieldValue, options);
        }
        else if (value.TryGetNewCustomField(out var newCustomFieldValue))
        {
            JsonSerializer.Serialize(writer, newCustomFieldValue, options);
        }
        else if (value.TryGetUnknown(out var unknownValue))
        {
            unknownValue.WriteTo(writer);
        }
        else
        {
            throw new JsonException($"{nameof(UclV2SchemaFieldResponse)} contains no valid value to serialize.");
        }
    }
}
