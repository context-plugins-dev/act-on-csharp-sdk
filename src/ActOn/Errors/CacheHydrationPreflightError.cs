using System;
using System.Diagnostics.CodeAnalysis;
using System.Threading.Tasks;
using ActOn.Core.ErrorResponse;
using ActOn.Core.Models;
using ActOn.Models;

namespace ActOn.Errors;

public sealed class CacheHydrationPreflightError : ApiError
{
    private readonly Optional<object> _anonymousObjectValue;

    private readonly Optional<HttpErrorResponse> _httpErrorResponseValue;

    private CacheHydrationPreflightError(Optional<object> anonymousObjectValue,
        Optional<HttpErrorResponse> httpErrorResponseValue,
        Optional<RawError> fallback) : base(fallback)
    {
        _anonymousObjectValue = anonymousObjectValue;
        _httpErrorResponseValue = httpErrorResponseValue;
    }

    private static CacheHydrationPreflightError AsAnonymousObject(object value) =>
        new(Optional<object>.Some(value), default, default);

    private static CacheHydrationPreflightError AsHttpErrorResponse(HttpErrorResponse value) =>
        new(default, Optional<HttpErrorResponse>.Some(value), default);

    private static CacheHydrationPreflightError AsFallback(RawError value) =>
        new(default, default, Optional<RawError>.Some(value));

    public bool TryGetAnonymousObject([NotNullWhen(true)] out object? value) =>
        _anonymousObjectValue.TryGetValue(out value);

    public bool TryGetHttpErrorResponse([NotNullWhen(true)] out HttpErrorResponse? value) =>
        _httpErrorResponseValue.TryGetValue(out value);

    public TResult Match<TResult>(Func<object, TResult> onAnonymousObject,
        Func<HttpErrorResponse, TResult> onHttpErrorResponse,
        Func<RawError, TResult> otherwise) =>
        this switch
        {
            _ when TryGetAnonymousObject(out var anonymousObjectValue) => onAnonymousObject(anonymousObjectValue),
            _ when TryGetHttpErrorResponse(out var httpErrorResponseValue) => onHttpErrorResponse(
                httpErrorResponseValue),
            _ when TryGetRawError(out var fallback) => otherwise(fallback),
            _ => throw new InvalidOperationException($"{nameof(CacheHydrationPreflightError)} holds no value.")
        };

    public void Match(Action<object> onAnonymousObject,
        Action<HttpErrorResponse> onHttpErrorResponse,
        Action<RawError> otherwise)
    {
        if (TryGetAnonymousObject(out var anonymousObjectValue)) onAnonymousObject(anonymousObjectValue);
        else if (TryGetHttpErrorResponse(out var httpErrorResponseValue)) onHttpErrorResponse(httpErrorResponseValue);
        else if (TryGetRawError(out var fallback)) otherwise(fallback);
        else throw new InvalidOperationException($"{nameof(CacheHydrationPreflightError)} holds no value.");
    }

    private static Task<CacheHydrationPreflightError> Create(FailedResponse response) =>
        response.StatusCode switch
        {
            400 or 401 or 500 => response.Json<HttpErrorResponse>().As(AsHttpErrorResponse),
            403 => response.Json<object>().As(AsAnonymousObject),
            _ => response.RawBody().As(AsFallback)
        };

    internal static ApiErrorResponse<CacheHydrationPreflightError> Response { get; } = new(Create);
}
