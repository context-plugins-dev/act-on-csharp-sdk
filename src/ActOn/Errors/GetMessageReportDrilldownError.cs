using System;
using System.Diagnostics.CodeAnalysis;
using System.Threading.Tasks;
using ActOn.Core.ErrorResponse;
using ActOn.Core.Models;
using ActOn.Models;

namespace ActOn.Errors;

public sealed class GetMessageReportDrilldownError : ApiError
{
    private readonly Optional<Api1MessageReport400Error1> _api1MessageReport400Error1Value;

    private readonly Optional<Api1MessageReport404Error1> _api1MessageReport404Error1Value;

    private GetMessageReportDrilldownError(Optional<Api1MessageReport400Error1> api1MessageReport400Error1Value,
        Optional<Api1MessageReport404Error1> api1MessageReport404Error1Value,
        Optional<RawError> fallback) : base(fallback)
    {
        _api1MessageReport400Error1Value = api1MessageReport400Error1Value;
        _api1MessageReport404Error1Value = api1MessageReport404Error1Value;
    }

    private static GetMessageReportDrilldownError AsApi1MessageReport400Error1(Api1MessageReport400Error1 value) =>
        new(Optional<Api1MessageReport400Error1>.Some(value), default, default);

    private static GetMessageReportDrilldownError AsApi1MessageReport404Error1(Api1MessageReport404Error1 value) =>
        new(default, Optional<Api1MessageReport404Error1>.Some(value), default);

    private static GetMessageReportDrilldownError AsFallback(RawError value) =>
        new(default, default, Optional<RawError>.Some(value));

    public bool TryGetApi1MessageReport400Error1([NotNullWhen(true)] out Api1MessageReport400Error1? value) =>
        _api1MessageReport400Error1Value.TryGetValue(out value);

    public bool TryGetApi1MessageReport404Error1([NotNullWhen(true)] out Api1MessageReport404Error1? value) =>
        _api1MessageReport404Error1Value.TryGetValue(out value);

    public TResult Match<TResult>(Func<Api1MessageReport400Error1, TResult> onApi1MessageReport400Error1,
        Func<Api1MessageReport404Error1, TResult> onApi1MessageReport404Error1,
        Func<RawError, TResult> otherwise) =>
        this switch
        {
            _ when TryGetApi1MessageReport400Error1(
                out var api1MessageReport400Error1Value) => onApi1MessageReport400Error1(
                api1MessageReport400Error1Value),
            _ when TryGetApi1MessageReport404Error1(
                out var api1MessageReport404Error1Value) => onApi1MessageReport404Error1(
                api1MessageReport404Error1Value),
            _ when TryGetRawError(out var fallback) => otherwise(fallback),
            _ => throw new InvalidOperationException($"{nameof(GetMessageReportDrilldownError)} holds no value.")
        };

    public void Match(Action<Api1MessageReport400Error1> onApi1MessageReport400Error1,
        Action<Api1MessageReport404Error1> onApi1MessageReport404Error1,
        Action<RawError> otherwise)
    {
        if (TryGetApi1MessageReport400Error1(out var api1MessageReport400Error1Value)) onApi1MessageReport400Error1(
            api1MessageReport400Error1Value);
        else if (TryGetApi1MessageReport404Error1(
            out var api1MessageReport404Error1Value)) onApi1MessageReport404Error1(api1MessageReport404Error1Value);
        else if (TryGetRawError(out var fallback)) otherwise(fallback);
        else throw new InvalidOperationException($"{nameof(GetMessageReportDrilldownError)} holds no value.");
    }

    private static Task<GetMessageReportDrilldownError> Create(FailedResponse response) =>
        response.StatusCode switch
        {
            400 => response.Json<Api1MessageReport400Error1>().As(AsApi1MessageReport400Error1),
            404 => response.Json<Api1MessageReport404Error1>().As(AsApi1MessageReport404Error1),
            _ => response.RawBody().As(AsFallback)
        };

    internal static ApiErrorResponse<GetMessageReportDrilldownError> Response { get; } = new(Create);
}
