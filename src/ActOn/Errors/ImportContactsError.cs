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

    private readonly Optional<UclV2ImportContacts400ErrorImportContacts> _uclV2ImportContacts400ErrorImportContactsValue;

    private ImportContactsError(Optional<JsonElement> jsonElementValue,
        Optional<UclV2ImportContacts400ErrorImportContacts> uclV2ImportContacts400ErrorImportContactsValue,
        Optional<RawError> fallback) : base(fallback)
    {
        _jsonElementValue = jsonElementValue;
        _uclV2ImportContacts400ErrorImportContactsValue = uclV2ImportContacts400ErrorImportContactsValue;
    }

    private static ImportContactsError AsJsonElement(JsonElement value) =>
        new(Optional<JsonElement>.Some(value), default, default);

    private static ImportContactsError AsUclV2ImportContacts400ErrorImportContacts(UclV2ImportContacts400ErrorImportContacts value) =>
        new(default, Optional<UclV2ImportContacts400ErrorImportContacts>.Some(value), default);

    private static ImportContactsError AsFallback(RawError value) =>
        new(default, default, Optional<RawError>.Some(value));

    public bool TryGetJsonElement(out JsonElement value) => _jsonElementValue.TryGetValue(out value);

    public bool TryGetUclV2ImportContacts400ErrorImportContacts([NotNullWhen(true)] out UclV2ImportContacts400ErrorImportContacts? value) =>
        _uclV2ImportContacts400ErrorImportContactsValue.TryGetValue(out value);

    public TResult Match<TResult>(Func<JsonElement, TResult> onJsonElement,
        Func<UclV2ImportContacts400ErrorImportContacts, TResult> onUclV2ImportContacts400ErrorImportContacts,
        Func<RawError, TResult> otherwise) =>
        this switch
        {
            _ when TryGetJsonElement(out var jsonElementValue) => onJsonElement(jsonElementValue),
            _ when TryGetUclV2ImportContacts400ErrorImportContacts(
                out var uclV2ImportContacts400ErrorImportContactsValue) => onUclV2ImportContacts400ErrorImportContacts(
                uclV2ImportContacts400ErrorImportContactsValue),
            _ when TryGetRawError(out var fallback) => otherwise(fallback),
            _ => throw new InvalidOperationException($"{nameof(ImportContactsError)} holds no value.")
        };

    public void Match(Action<JsonElement> onJsonElement,
        Action<UclV2ImportContacts400ErrorImportContacts> onUclV2ImportContacts400ErrorImportContacts,
        Action<RawError> otherwise)
    {
        if (TryGetJsonElement(out var jsonElementValue)) onJsonElement(jsonElementValue);
        else if (TryGetUclV2ImportContacts400ErrorImportContacts(
            out var uclV2ImportContacts400ErrorImportContactsValue)) onUclV2ImportContacts400ErrorImportContacts(
            uclV2ImportContacts400ErrorImportContactsValue);
        else if (TryGetRawError(out var fallback)) otherwise(fallback);
        else throw new InvalidOperationException($"{nameof(ImportContactsError)} holds no value.");
    }

    private static Task<ImportContactsError> Create(FailedResponse response) =>
        response.StatusCode switch
        {
            400 => response.Json<UclV2ImportContacts400ErrorImportContacts>().As(
                AsUclV2ImportContacts400ErrorImportContacts),
            401 or 403 or 413 or 415 or 500 => response.Json<JsonElement>().As(AsJsonElement),
            _ => response.RawBody().As(AsFallback)
        };

    internal static ApiErrorResponse<ImportContactsError> Response { get; } = new(Create);
}
