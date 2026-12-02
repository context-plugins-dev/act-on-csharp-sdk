using System;
using System.Diagnostics.CodeAnalysis;
using System.Text.Json;
using System.Threading.Tasks;
using ActOn.Core.ErrorResponse;
using ActOn.Core.Models;
using ActOn.Models;

namespace ActOn.Errors;

public sealed class ImportContactsError : ApiError
{
    private readonly Optional<JsonElement> _jsonElementValue;

    private readonly Optional<UclV2ImportContacts400Error1> _uclV2ImportContacts400Error1Value;

    private ImportContactsError(Optional<JsonElement> jsonElementValue,
        Optional<UclV2ImportContacts400Error1> uclV2ImportContacts400Error1Value,
        Optional<RawError> fallback) : base(fallback)
    {
        _jsonElementValue = jsonElementValue;
        _uclV2ImportContacts400Error1Value = uclV2ImportContacts400Error1Value;
    }

    private static ImportContactsError AsJsonElement(JsonElement value) =>
        new(Optional<JsonElement>.Some(value), default, default);

    private static ImportContactsError AsUclV2ImportContacts400Error1(UclV2ImportContacts400Error1 value) =>
        new(default, Optional<UclV2ImportContacts400Error1>.Some(value), default);

    private static ImportContactsError AsFallback(RawError value) =>
        new(default, default, Optional<RawError>.Some(value));

    public bool TryGetJsonElement(out JsonElement value) => _jsonElementValue.TryGetValue(out value);

    public bool TryGetUclV2ImportContacts400Error1([NotNullWhen(true)] out UclV2ImportContacts400Error1? value) =>
        _uclV2ImportContacts400Error1Value.TryGetValue(out value);

    public TResult Match<TResult>(Func<JsonElement, TResult> onJsonElement,
        Func<UclV2ImportContacts400Error1, TResult> onUclV2ImportContacts400Error1,
        Func<RawError, TResult> otherwise) =>
        this switch
        {
            _ when TryGetJsonElement(out var jsonElementValue) => onJsonElement(jsonElementValue),
            _ when TryGetUclV2ImportContacts400Error1(
                out var uclV2ImportContacts400Error1Value) => onUclV2ImportContacts400Error1(
                uclV2ImportContacts400Error1Value),
            _ when TryGetRawError(out var fallback) => otherwise(fallback),
            _ => throw new InvalidOperationException($"{nameof(ImportContactsError)} holds no value.")
        };

    public void Match(Action<JsonElement> onJsonElement,
        Action<UclV2ImportContacts400Error1> onUclV2ImportContacts400Error1,
        Action<RawError> otherwise)
    {
        if (TryGetJsonElement(out var jsonElementValue)) onJsonElement(jsonElementValue);
        else if (TryGetUclV2ImportContacts400Error1(
            out var uclV2ImportContacts400Error1Value)) onUclV2ImportContacts400Error1(
            uclV2ImportContacts400Error1Value);
        else if (TryGetRawError(out var fallback)) otherwise(fallback);
        else throw new InvalidOperationException($"{nameof(ImportContactsError)} holds no value.");
    }

    private static Task<ImportContactsError> Create(FailedResponse response) =>
        response.StatusCode switch
        {
            400 => response.Json<UclV2ImportContacts400Error1>().As(AsUclV2ImportContacts400Error1),
            401 or 403 or 413 or 415 or 500 => response.Json<JsonElement>().As(AsJsonElement),
            _ => response.RawBody().As(AsFallback)
        };

    internal static ApiErrorResponse<ImportContactsError> Response { get; } = new(Create);
}
