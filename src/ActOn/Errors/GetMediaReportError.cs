using System;
using System.Diagnostics.CodeAnalysis;
using System.Threading.Tasks;
using ActOn.Core.ErrorResponse;
using ActOn.Core.Models;
using ActOn.Models;

namespace ActOn.Errors;

public sealed class GetMediaReportError : ApiError
{
    private readonly Optional<Api1MediaReport400Error1> _api1MediaReport400Error1Value;

    private GetMediaReportError(Optional<Api1MediaReport400Error1> api1MediaReport400Error1Value,
        Optional<RawError> fallback) : base(fallback)
    {
        _api1MediaReport400Error1Value = api1MediaReport400Error1Value;
    }

    private static GetMediaReportError AsApi1MediaReport400Error1(Api1MediaReport400Error1 value) =>
        new(Optional<Api1MediaReport400Error1>.Some(value), default);

    private static GetMediaReportError AsFallback(RawError value) => new(default, Optional<RawError>.Some(value));

    public bool TryGetApi1MediaReport400Error1([NotNullWhen(true)] out Api1MediaReport400Error1? value) =>
        _api1MediaReport400Error1Value.TryGetValue(out value);

    public TResult Match<TResult>(Func<Api1MediaReport400Error1, TResult> onApi1MediaReport400Error1,
        Func<RawError, TResult> otherwise) =>
        this switch
        {
            _ when TryGetApi1MediaReport400Error1(out var api1MediaReport400Error1Value) => onApi1MediaReport400Error1(
                api1MediaReport400Error1Value),
            _ when TryGetRawError(out var fallback) => otherwise(fallback),
            _ => throw new InvalidOperationException($"{nameof(GetMediaReportError)} holds no value.")
        };

    public void Match(Action<Api1MediaReport400Error1> onApi1MediaReport400Error1, Action<RawError> otherwise)
    {
        if (TryGetApi1MediaReport400Error1(out var api1MediaReport400Error1Value)) onApi1MediaReport400Error1(
            api1MediaReport400Error1Value);
        else if (TryGetRawError(out var fallback)) otherwise(fallback);
        else throw new InvalidOperationException($"{nameof(GetMediaReportError)} holds no value.");
    }

    private static Task<GetMediaReportError> Create(FailedResponse response) =>
        response.StatusCode switch
        {
            400 => response.Json<Api1MediaReport400Error1>().As(AsApi1MediaReport400Error1),
            _ => response.RawBody().As(AsFallback)
        };

    internal static ApiErrorResponse<GetMediaReportError> Response { get; } = new(Create);
}
