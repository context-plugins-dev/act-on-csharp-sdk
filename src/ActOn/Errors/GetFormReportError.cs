using System;
using System.Diagnostics.CodeAnalysis;
using System.Threading.Tasks;
using ActOn.Core.ErrorResponse;
using ActOn.Core.Models;
using ActOn.Models;

namespace ActOn.Errors;

public sealed class GetFormReportError : ApiError
{
    private readonly Optional<Api1FormReport400Error1> _api1FormReport400Error1Value;

    private GetFormReportError(Optional<Api1FormReport400Error1> api1FormReport400Error1Value,
        Optional<RawError> fallback) : base(fallback)
    {
        _api1FormReport400Error1Value = api1FormReport400Error1Value;
    }

    private static GetFormReportError AsApi1FormReport400Error1(Api1FormReport400Error1 value) =>
        new(Optional<Api1FormReport400Error1>.Some(value), default);

    private static GetFormReportError AsFallback(RawError value) => new(default, Optional<RawError>.Some(value));

    public bool TryGetApi1FormReport400Error1([NotNullWhen(true)] out Api1FormReport400Error1? value) =>
        _api1FormReport400Error1Value.TryGetValue(out value);

    public TResult Match<TResult>(Func<Api1FormReport400Error1, TResult> onApi1FormReport400Error1,
        Func<RawError, TResult> otherwise) =>
        this switch
        {
            _ when TryGetApi1FormReport400Error1(out var api1FormReport400Error1Value) => onApi1FormReport400Error1(
                api1FormReport400Error1Value),
            _ when TryGetRawError(out var fallback) => otherwise(fallback),
            _ => throw new InvalidOperationException($"{nameof(GetFormReportError)} holds no value.")
        };

    public void Match(Action<Api1FormReport400Error1> onApi1FormReport400Error1, Action<RawError> otherwise)
    {
        if (TryGetApi1FormReport400Error1(out var api1FormReport400Error1Value)) onApi1FormReport400Error1(
            api1FormReport400Error1Value);
        else if (TryGetRawError(out var fallback)) otherwise(fallback);
        else throw new InvalidOperationException($"{nameof(GetFormReportError)} holds no value.");
    }

    private static Task<GetFormReportError> Create(FailedResponse response) =>
        response.StatusCode switch
        {
            400 => response.Json<Api1FormReport400Error1>().As(AsApi1FormReport400Error1),
            _ => response.RawBody().As(AsFallback)
        };

    internal static ApiErrorResponse<GetFormReportError> Response { get; } = new(Create);
}
