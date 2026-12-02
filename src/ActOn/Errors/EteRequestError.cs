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
    private readonly Optional<EteV1Email500Error1> _eteV1Email500Error1Value;

    private readonly Optional<EteV1EmailResponse1> _eteV1EmailResponse1Value;

    private EteRequestError(Optional<EteV1Email500Error1> eteV1Email500Error1Value,
        Optional<EteV1EmailResponse1> eteV1EmailResponse1Value,
        Optional<RawError> fallback) : base(fallback)
    {
        _eteV1Email500Error1Value = eteV1Email500Error1Value;
        _eteV1EmailResponse1Value = eteV1EmailResponse1Value;
    }

    private static EteRequestError AsEteV1Email500Error1(EteV1Email500Error1 value) =>
        new(Optional<EteV1Email500Error1>.Some(value), default, default);

    private static EteRequestError AsEteV1EmailResponse1(EteV1EmailResponse1 value) =>
        new(default, Optional<EteV1EmailResponse1>.Some(value), default);

    private static EteRequestError AsFallback(RawError value) => new(default, default, Optional<RawError>.Some(value));

    public bool TryGetEteV1Email500Error1([NotNullWhen(true)] out EteV1Email500Error1? value) =>
        _eteV1Email500Error1Value.TryGetValue(out value);

    public bool TryGetEteV1EmailResponse1([NotNullWhen(true)] out EteV1EmailResponse1? value) =>
        _eteV1EmailResponse1Value.TryGetValue(out value);

    public TResult Match<TResult>(Func<EteV1Email500Error1, TResult> onEteV1Email500Error1,
        Func<EteV1EmailResponse1, TResult> onEteV1EmailResponse1,
        Func<RawError, TResult> otherwise) =>
        this switch
        {
            _ when TryGetEteV1Email500Error1(out var eteV1Email500Error1Value) => onEteV1Email500Error1(
                eteV1Email500Error1Value),
            _ when TryGetEteV1EmailResponse1(out var eteV1EmailResponse1Value) => onEteV1EmailResponse1(
                eteV1EmailResponse1Value),
            _ when TryGetRawError(out var fallback) => otherwise(fallback),
            _ => throw new InvalidOperationException($"{nameof(EteRequestError)} holds no value.")
        };

    public void Match(Action<EteV1Email500Error1> onEteV1Email500Error1,
        Action<EteV1EmailResponse1> onEteV1EmailResponse1,
        Action<RawError> otherwise)
    {
        if (TryGetEteV1Email500Error1(out var eteV1Email500Error1Value)) onEteV1Email500Error1(
            eteV1Email500Error1Value);
        else if (TryGetEteV1EmailResponse1(out var eteV1EmailResponse1Value)) onEteV1EmailResponse1(
            eteV1EmailResponse1Value);
        else if (TryGetRawError(out var fallback)) otherwise(fallback);
        else throw new InvalidOperationException($"{nameof(EteRequestError)} holds no value.");
    }

    private static Task<EteRequestError> Create(FailedResponse response) =>
        response.StatusCode switch
        {
            400 => response.Json<EteV1EmailResponse1>().As(AsEteV1EmailResponse1),
            500 => response.Json<EteV1Email500Error1>().As(AsEteV1Email500Error1),
            _ => response.RawBody().As(AsFallback)
        };

    internal static ApiErrorResponse<EteRequestError> Response { get; } = new(Create);
}
