using System;
using System.Diagnostics.CodeAnalysis;
using System.Threading.Tasks;
using ActOn.Core.ErrorResponse;
using ActOn.Core.Models;
using ActOn.Models;
using ActOn.Models.AnyOf;

namespace ActOn.Errors;

public sealed class EteRequestError : ApiError
{
    private readonly Optional<EteV1Email500ErrorEteRequest> _eteV1Email500ErrorEteRequestValue;

    private readonly Optional<EteV1EmailResponseEteRequest> _eteV1EmailResponseEteRequestValue;

    private EteRequestError(Optional<EteV1Email500ErrorEteRequest> eteV1Email500ErrorEteRequestValue,
        Optional<EteV1EmailResponseEteRequest> eteV1EmailResponseEteRequestValue,
        Optional<RawError> fallback) : base(fallback)
    {
        _eteV1Email500ErrorEteRequestValue = eteV1Email500ErrorEteRequestValue;
        _eteV1EmailResponseEteRequestValue = eteV1EmailResponseEteRequestValue;
    }

    private static EteRequestError AsEteV1Email500ErrorEteRequest(EteV1Email500ErrorEteRequest value) =>
        new(Optional<EteV1Email500ErrorEteRequest>.Some(value), default, default);

    private static EteRequestError AsEteV1EmailResponseEteRequest(EteV1EmailResponseEteRequest value) =>
        new(default, Optional<EteV1EmailResponseEteRequest>.Some(value), default);

    private static EteRequestError AsFallback(RawError value) => new(default, default, Optional<RawError>.Some(value));

    public bool TryGetEteV1Email500ErrorEteRequest([NotNullWhen(true)] out EteV1Email500ErrorEteRequest? value) =>
        _eteV1Email500ErrorEteRequestValue.TryGetValue(out value);

    public bool TryGetEteV1EmailResponseEteRequest([NotNullWhen(true)] out EteV1EmailResponseEteRequest? value) =>
        _eteV1EmailResponseEteRequestValue.TryGetValue(out value);

    public TResult Match<TResult>(Func<EteV1Email500ErrorEteRequest, TResult> onEteV1Email500ErrorEteRequest,
        Func<EteV1EmailResponseEteRequest, TResult> onEteV1EmailResponseEteRequest,
        Func<RawError, TResult> otherwise) =>
        this switch
        {
            _ when TryGetEteV1Email500ErrorEteRequest(
                out var eteV1Email500ErrorEteRequestValue) => onEteV1Email500ErrorEteRequest(
                eteV1Email500ErrorEteRequestValue),
            _ when TryGetEteV1EmailResponseEteRequest(
                out var eteV1EmailResponseEteRequestValue) => onEteV1EmailResponseEteRequest(
                eteV1EmailResponseEteRequestValue),
            _ when TryGetRawError(out var fallback) => otherwise(fallback),
            _ => throw new InvalidOperationException($"{nameof(EteRequestError)} holds no value.")
        };

    public void Match(Action<EteV1Email500ErrorEteRequest> onEteV1Email500ErrorEteRequest,
        Action<EteV1EmailResponseEteRequest> onEteV1EmailResponseEteRequest,
        Action<RawError> otherwise)
    {
        if (TryGetEteV1Email500ErrorEteRequest(
            out var eteV1Email500ErrorEteRequestValue)) onEteV1Email500ErrorEteRequest(
            eteV1Email500ErrorEteRequestValue);
        else if (TryGetEteV1EmailResponseEteRequest(
            out var eteV1EmailResponseEteRequestValue)) onEteV1EmailResponseEteRequest(
            eteV1EmailResponseEteRequestValue);
        else if (TryGetRawError(out var fallback)) otherwise(fallback);
        else throw new InvalidOperationException($"{nameof(EteRequestError)} holds no value.");
    }

    private static Task<EteRequestError> Create(FailedResponse response) =>
        response.StatusCode switch
        {
            400 => response.Json<EteV1EmailResponseEteRequest>().As(AsEteV1EmailResponseEteRequest),
            500 => response.Json<EteV1Email500ErrorEteRequest>().As(AsEteV1Email500ErrorEteRequest),
            _ => response.RawBody().As(AsFallback)
        };

    internal static ApiErrorResponse<EteRequestError> Response { get; } = new(Create);
}
