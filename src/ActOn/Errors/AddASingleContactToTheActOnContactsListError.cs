using System;
using System.Diagnostics.CodeAnalysis;
using System.Text.Json;
using System.Threading.Tasks;
using ActOn.Core.ErrorResponse;
using ActOn.Core.Models;

namespace ActOn.Errors;

public sealed class AddASingleContactToTheActOnContactsListError : ApiError
{
    private readonly Optional<object> _anonymousObjectValue;

    private readonly Optional<JsonElement> _jsonElementValue;

    private AddASingleContactToTheActOnContactsListError(Optional<object> anonymousObjectValue,
        Optional<JsonElement> jsonElementValue,
        Optional<RawError> fallback) : base(fallback)
    {
        _anonymousObjectValue = anonymousObjectValue;
        _jsonElementValue = jsonElementValue;
    }

    private static AddASingleContactToTheActOnContactsListError AsAnonymousObject(object value) =>
        new(Optional<object>.Some(value), default, default);

    private static AddASingleContactToTheActOnContactsListError AsJsonElement(JsonElement value) =>
        new(default, Optional<JsonElement>.Some(value), default);

    private static AddASingleContactToTheActOnContactsListError AsFallback(RawError value) =>
        new(default, default, Optional<RawError>.Some(value));

    public bool TryGetAnonymousObject([NotNullWhen(true)] out object? value) =>
        _anonymousObjectValue.TryGetValue(out value);

    public bool TryGetJsonElement(out JsonElement value) => _jsonElementValue.TryGetValue(out value);

    public TResult Match<TResult>(Func<object, TResult> onAnonymousObject,
        Func<JsonElement, TResult> onJsonElement,
        Func<RawError, TResult> otherwise) =>
        this switch
        {
            _ when TryGetAnonymousObject(out var anonymousObjectValue) => onAnonymousObject(anonymousObjectValue),
            _ when TryGetJsonElement(out var jsonElementValue) => onJsonElement(jsonElementValue),
            _ when TryGetRawError(out var fallback) => otherwise(fallback),
            _ => throw new InvalidOperationException(
                $"{nameof(AddASingleContactToTheActOnContactsListError)} holds no value.")
        };

    public void Match(Action<object> onAnonymousObject, Action<JsonElement> onJsonElement, Action<RawError> otherwise)
    {
        if (TryGetAnonymousObject(out var anonymousObjectValue)) onAnonymousObject(anonymousObjectValue);
        else if (TryGetJsonElement(out var jsonElementValue)) onJsonElement(jsonElementValue);
        else if (TryGetRawError(out var fallback)) otherwise(fallback);
        else throw new InvalidOperationException(
            $"{nameof(AddASingleContactToTheActOnContactsListError)} holds no value.");
    }

    private static Task<AddASingleContactToTheActOnContactsListError> Create(FailedResponse response) =>
        response.StatusCode switch
        {
            400 => response.Json<object>().As(AsAnonymousObject),
            406 or 409 or 415 => response.Json<JsonElement>().As(AsJsonElement),
            _ => response.RawBody().As(AsFallback)
        };

    internal static ApiErrorResponse<AddASingleContactToTheActOnContactsListError> Response { get; } = new(Create);
}
