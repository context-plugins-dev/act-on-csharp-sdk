using System;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.Text.Json;
using System.Threading.Tasks;
using ActOn.Core.ErrorResponse;
using ActOn.Core.Models;

namespace ActOn.Errors;

public sealed class GetContactHistoryByEmailAddressError : ApiError
{
    private readonly Optional<JsonElement> _jsonElementValue;

    private readonly Optional<IReadOnlyDictionary<string, JsonElement>> _mapOfJsonElementValue;

    private GetContactHistoryByEmailAddressError(Optional<JsonElement> jsonElementValue,
        Optional<IReadOnlyDictionary<string, JsonElement>> mapOfJsonElementValue,
        Optional<RawError> fallback) : base(fallback)
    {
        _jsonElementValue = jsonElementValue;
        _mapOfJsonElementValue = mapOfJsonElementValue;
    }

    private static GetContactHistoryByEmailAddressError AsJsonElement(JsonElement value) =>
        new(Optional<JsonElement>.Some(value), default, default);

    private static GetContactHistoryByEmailAddressError AsMapOfJsonElement(IReadOnlyDictionary<string, JsonElement> value) =>
        new(default, Optional<IReadOnlyDictionary<string, JsonElement>>.Some(value), default);

    private static GetContactHistoryByEmailAddressError AsFallback(RawError value) =>
        new(default, default, Optional<RawError>.Some(value));

    public bool TryGetJsonElement(out JsonElement value) => _jsonElementValue.TryGetValue(out value);

    public bool TryGetMapOfJsonElement([NotNullWhen(true)] out IReadOnlyDictionary<string, JsonElement>? value) =>
        _mapOfJsonElementValue.TryGetValue(out value);

    public TResult Match<TResult>(Func<JsonElement, TResult> onJsonElement,
        Func<IReadOnlyDictionary<string, JsonElement>, TResult> onMapOfJsonElement,
        Func<RawError, TResult> otherwise) =>
        this switch
        {
            _ when TryGetJsonElement(out var jsonElementValue) => onJsonElement(jsonElementValue),
            _ when TryGetMapOfJsonElement(out var mapOfJsonElementValue) => onMapOfJsonElement(mapOfJsonElementValue),
            _ when TryGetRawError(out var fallback) => otherwise(fallback),
            _ => throw new InvalidOperationException($"{nameof(GetContactHistoryByEmailAddressError)} holds no value.")
        };

    public void Match(Action<JsonElement> onJsonElement,
        Action<IReadOnlyDictionary<string, JsonElement>> onMapOfJsonElement,
        Action<RawError> otherwise)
    {
        if (TryGetJsonElement(out var jsonElementValue)) onJsonElement(jsonElementValue);
        else if (TryGetMapOfJsonElement(out var mapOfJsonElementValue)) onMapOfJsonElement(mapOfJsonElementValue);
        else if (TryGetRawError(out var fallback)) otherwise(fallback);
        else throw new InvalidOperationException($"{nameof(GetContactHistoryByEmailAddressError)} holds no value.");
    }

    private static Task<GetContactHistoryByEmailAddressError> Create(FailedResponse response) =>
        response.StatusCode switch
        {
            400 => response.Json<IReadOnlyDictionary<string, JsonElement>>().As(AsMapOfJsonElement),
            404 or 415 => response.Json<JsonElement>().As(AsJsonElement),
            _ => response.RawBody().As(AsFallback)
        };

    internal static ApiErrorResponse<GetContactHistoryByEmailAddressError> Response { get; } = new(Create);
}
