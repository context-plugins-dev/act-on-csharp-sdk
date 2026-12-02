using System;
using System.Diagnostics.CodeAnalysis;
using System.Threading.Tasks;
using ActOn.Core.ErrorResponse;
using ActOn.Core.Models;
using ActOn.Models;

namespace ActOn.Errors;

public sealed class GetMessageReportByTimePeriodError : ApiError
{
    private readonly Optional<Api1MessageReport400Error1> _api1MessageReport400Error1Value;

    private GetMessageReportByTimePeriodError(Optional<Api1MessageReport400Error1> api1MessageReport400Error1Value,
        Optional<RawError> fallback) : base(fallback)
    {
        _api1MessageReport400Error1Value = api1MessageReport400Error1Value;
    }

    private static GetMessageReportByTimePeriodError AsApi1MessageReport400Error1(Api1MessageReport400Error1 value) =>
        new(Optional<Api1MessageReport400Error1>.Some(value), default);

    private static GetMessageReportByTimePeriodError AsFallback(RawError value) =>
        new(default, Optional<RawError>.Some(value));

    public bool TryGetApi1MessageReport400Error1([NotNullWhen(true)] out Api1MessageReport400Error1? value) =>
        _api1MessageReport400Error1Value.TryGetValue(out value);

    public TResult Match<TResult>(Func<Api1MessageReport400Error1, TResult> onApi1MessageReport400Error1,
        Func<RawError, TResult> otherwise) =>
        this switch
        {
            _ when TryGetApi1MessageReport400Error1(
                out var api1MessageReport400Error1Value) => onApi1MessageReport400Error1(
                api1MessageReport400Error1Value),
            _ when TryGetRawError(out var fallback) => otherwise(fallback),
            _ => throw new InvalidOperationException($"{nameof(GetMessageReportByTimePeriodError)} holds no value.")
        };

    public void Match(Action<Api1MessageReport400Error1> onApi1MessageReport400Error1, Action<RawError> otherwise)
    {
        if (TryGetApi1MessageReport400Error1(out var api1MessageReport400Error1Value)) onApi1MessageReport400Error1(
            api1MessageReport400Error1Value);
        else if (TryGetRawError(out var fallback)) otherwise(fallback);
        else throw new InvalidOperationException($"{nameof(GetMessageReportByTimePeriodError)} holds no value.");
    }

    private static Task<GetMessageReportByTimePeriodError> Create(FailedResponse response) =>
        response.StatusCode switch
        {
            400 => response.Json<Api1MessageReport400Error1>().As(AsApi1MessageReport400Error1),
            _ => response.RawBody().As(AsFallback)
        };

    internal static ApiErrorResponse<GetMessageReportByTimePeriodError> Response { get; } = new(Create);
}
