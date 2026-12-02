using System;
using System.Diagnostics.CodeAnalysis;
using System.Text.Json;
using System.Text.Json.Serialization;
using ActOn.Core.Extensions;
using ActOn.Core.Models;

namespace ActOn.Models.AnyOf;

[JsonConverter(typeof(Api1ListResponse2Converter))]
public record Api1ListResponse2
{
    private readonly Optional<InvalidListInParameter> _invalidListInParameterValue;

    private readonly Optional<InvalidListInMergespec> _invalidListInMergespecValue;

    private readonly Optional<MissingColumn> _missingColumnValue;

    private readonly Optional<InputFileMissing> _inputFileMissingValue;

    private readonly Optional<UnknownArm> _unknownValue;

    private Api1ListResponse2(Optional<InvalidListInParameter> invalidListInParameterValue,
        Optional<InvalidListInMergespec> invalidListInMergespecValue,
        Optional<MissingColumn> missingColumnValue,
        Optional<InputFileMissing> inputFileMissingValue,
        Optional<UnknownArm> unknownValue)
    {
        _invalidListInParameterValue = invalidListInParameterValue;
        _invalidListInMergespecValue = invalidListInMergespecValue;
        _missingColumnValue = missingColumnValue;
        _inputFileMissingValue = inputFileMissingValue;
        _unknownValue = unknownValue;
    }

    public static Api1ListResponse2 InvalidListInParameter(InvalidListInParameter value) =>
        new(Optional<InvalidListInParameter>.Some(value), default, default, default, default);

    public static Api1ListResponse2 InvalidListInMergespec(InvalidListInMergespec value) =>
        new(default, Optional<InvalidListInMergespec>.Some(value), default, default, default);

    public static Api1ListResponse2 MissingColumn(MissingColumn value) =>
        new(default, default, Optional<MissingColumn>.Some(value), default, default);

    public static Api1ListResponse2 InputFileMissing(InputFileMissing value) =>
        new(default, default, default, Optional<InputFileMissing>.Some(value), default);

    internal static Api1ListResponse2 Unknown(JsonElement value) =>
        new(default, default, default, default, Optional<UnknownArm>.Some(new UnknownArm(value)));

    public bool TryGetInvalidListInParameter([NotNullWhen(true)] out InvalidListInParameter? value) =>
        _invalidListInParameterValue.TryGetValue(out value);

    public bool TryGetInvalidListInMergespec([NotNullWhen(true)] out InvalidListInMergespec? value) =>
        _invalidListInMergespecValue.TryGetValue(out value);

    public bool TryGetMissingColumn([NotNullWhen(true)] out MissingColumn? value) =>
        _missingColumnValue.TryGetValue(out value);

    public bool TryGetInputFileMissing([NotNullWhen(true)] out InputFileMissing? value) =>
        _inputFileMissingValue.TryGetValue(out value);

    public bool TryGetUnknown(out JsonElement value) => _unknownValue.TryGetValue(out value);

    public static implicit operator Api1ListResponse2(InvalidListInParameter value) => InvalidListInParameter(value);

    public static implicit operator Api1ListResponse2(InvalidListInMergespec value) => InvalidListInMergespec(value);

    public static implicit operator Api1ListResponse2(MissingColumn value) => MissingColumn(value);

    public static implicit operator Api1ListResponse2(InputFileMissing value) => InputFileMissing(value);

    public TResult Match<TResult>(Func<InvalidListInParameter, TResult> onInvalidListInParameter,
        Func<InvalidListInMergespec, TResult> onInvalidListInMergespec,
        Func<MissingColumn, TResult> onMissingColumn,
        Func<InputFileMissing, TResult> onInputFileMissing,
        Func<JsonElement, TResult> otherwise) =>
        this switch
        {
            _ when TryGetInvalidListInParameter(out var invalidListInParameterValue) => onInvalidListInParameter(
                invalidListInParameterValue),
            _ when TryGetInvalidListInMergespec(out var invalidListInMergespecValue) => onInvalidListInMergespec(
                invalidListInMergespecValue),
            _ when TryGetMissingColumn(out var missingColumnValue) => onMissingColumn(missingColumnValue),
            _ when TryGetInputFileMissing(out var inputFileMissingValue) => onInputFileMissing(inputFileMissingValue),
            _ when TryGetUnknown(out var unknownValue) => otherwise(unknownValue),
            _ => throw new InvalidOperationException($"{nameof(Api1ListResponse2)} holds no value.")
        };

    public void Match(Action<InvalidListInParameter> onInvalidListInParameter,
        Action<InvalidListInMergespec> onInvalidListInMergespec,
        Action<MissingColumn> onMissingColumn,
        Action<InputFileMissing> onInputFileMissing,
        Action<JsonElement> otherwise)
    {
        if (TryGetInvalidListInParameter(out var invalidListInParameterValue)) onInvalidListInParameter(
            invalidListInParameterValue);
        else if (TryGetInvalidListInMergespec(out var invalidListInMergespecValue)) onInvalidListInMergespec(
            invalidListInMergespecValue);
        else if (TryGetMissingColumn(out var missingColumnValue)) onMissingColumn(missingColumnValue);
        else if (TryGetInputFileMissing(out var inputFileMissingValue)) onInputFileMissing(inputFileMissingValue);
        else if (TryGetUnknown(out var unknownValue)) otherwise(unknownValue);
        else throw new InvalidOperationException($"{nameof(Api1ListResponse2)} holds no value.");
    }
}

file sealed class Api1ListResponse2Converter : JsonConverter<Api1ListResponse2>
{
    public override Api1ListResponse2 Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
    {
        using var doc = JsonDocument.ParseValue(ref reader);
        var root = doc.RootElement;
        if (JsonSerializer.TryDeserialize<InvalidListInParameter>(root, options, out var invalidListInParameterValue))
        {
            return Api1ListResponse2.InvalidListInParameter(invalidListInParameterValue);
        }
        if (JsonSerializer.TryDeserialize<InvalidListInMergespec>(root, options, out var invalidListInMergespecValue))
        {
            return Api1ListResponse2.InvalidListInMergespec(invalidListInMergespecValue);
        }
        if (JsonSerializer.TryDeserialize<MissingColumn>(root, options, out var missingColumnValue))
        {
            return Api1ListResponse2.MissingColumn(missingColumnValue);
        }
        if (JsonSerializer.TryDeserialize<InputFileMissing>(root, options, out var inputFileMissingValue))
        {
            return Api1ListResponse2.InputFileMissing(inputFileMissingValue);
        }
        return Api1ListResponse2.Unknown(root);
    }

    public override void Write(Utf8JsonWriter writer, Api1ListResponse2 value, JsonSerializerOptions options)
    {
        if (value.TryGetInvalidListInParameter(out var invalidListInParameterValue))
        {
            JsonSerializer.Serialize(writer, invalidListInParameterValue, options);
        }
        else if (value.TryGetInvalidListInMergespec(out var invalidListInMergespecValue))
        {
            JsonSerializer.Serialize(writer, invalidListInMergespecValue, options);
        }
        else if (value.TryGetMissingColumn(out var missingColumnValue))
        {
            JsonSerializer.Serialize(writer, missingColumnValue, options);
        }
        else if (value.TryGetInputFileMissing(out var inputFileMissingValue))
        {
            JsonSerializer.Serialize(writer, inputFileMissingValue, options);
        }
        else if (value.TryGetUnknown(out var unknownValue))
        {
            unknownValue.WriteTo(writer);
        }
        else
        {
            throw new JsonException($"{nameof(Api1ListResponse2)} contains no valid value to serialize.");
        }
    }
}
