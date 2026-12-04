using System;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.Text.Json;
using System.Threading.Tasks;
using ActOn.Core.ErrorResponse;
using ActOn.Core.Models;
using ActOn.Models;

namespace ActOn.Errors;

public sealed class IngestJsonStreamError : ApiError
{
    private readonly Optional<HttpErrorResponse> _httpErrorResponseValue;

    private readonly Optional<IReadOnlyDictionary<string, JsonElement>> _mapOfJsonElementValue;

    private IngestJsonStreamError(Optional<HttpErrorResponse> httpErrorResponseValue,
        Optional<IReadOnlyDictionary<string, JsonElement>> mapOfJsonElementValue,
        Optional<RawError> fallback) : base(fallback)
    {
        _httpErrorResponseValue = httpErrorResponseValue;
        _mapOfJsonElementValue = mapOfJsonElementValue;
    }

    private static IngestJsonStreamError AsHttpErrorResponse(HttpErrorResponse value) =>
        new(Optional<HttpErrorResponse>.Some(value), default, default);

    private static IngestJsonStreamError AsMapOfJsonElement(IReadOnlyDictionary<string, JsonElement> value) =>
        new(default, Optional<IReadOnlyDictionary<string, JsonElement>>.Some(value), default);

    private static IngestJsonStreamError AsFallback(RawError value) =>
        new(default, default, Optional<RawError>.Some(value));

    public bool TryGetHttpErrorResponse([NotNullWhen(true)] out HttpErrorResponse? value) =>
        _httpErrorResponseValue.TryGetValue(out value);

    public bool TryGetMapOfJsonElement([NotNullWhen(true)] out IReadOnlyDictionary<string, JsonElement>? value) =>
        _mapOfJsonElementValue.TryGetValue(out value);

    public TResult Match<TResult>(Func<HttpErrorResponse, TResult> onHttpErrorResponse,
        Func<IReadOnlyDictionary<string, JsonElement>, TResult> onMapOfJsonElement,
        Func<RawError, TResult> otherwise) =>
        this switch
        {
            _ when TryGetHttpErrorResponse(out var httpErrorResponseValue) => onHttpErrorResponse(
                httpErrorResponseValue),
            _ when TryGetMapOfJsonElement(out var mapOfJsonElementValue) => onMapOfJsonElement(mapOfJsonElementValue),
            _ when TryGetRawError(out var fallback) => otherwise(fallback),
            _ => throw new InvalidOperationException($"{nameof(IngestJsonStreamError)} holds no value.")
        };

    public void Match(Action<HttpErrorResponse> onHttpErrorResponse,
        Action<IReadOnlyDictionary<string, JsonElement>> onMapOfJsonElement,
        Action<RawError> otherwise)
    {
        if (TryGetHttpErrorResponse(out var httpErrorResponseValue)) onHttpErrorResponse(httpErrorResponseValue);
        else if (TryGetMapOfJsonElement(out var mapOfJsonElementValue)) onMapOfJsonElement(mapOfJsonElementValue);
        else if (TryGetRawError(out var fallback)) otherwise(fallback);
        else throw new InvalidOperationException($"{nameof(IngestJsonStreamError)} holds no value.");
    }

    private static Task<IngestJsonStreamError> Create(FailedResponse response) =>
        response.StatusCode switch
        {
            400 or 401 or 500 => response.Json<HttpErrorResponse>().As(AsHttpErrorResponse),
            403 or 409 or 415 => response.Json<IReadOnlyDictionary<string, JsonElement>>().As(AsMapOfJsonElement),
            _ => response.RawBody().As(AsFallback)
        };

    internal static ApiErrorResponse<IngestJsonStreamError> Response { get; } = new(Create);
}
