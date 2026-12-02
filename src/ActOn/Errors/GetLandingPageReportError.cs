using System;
using System.Diagnostics.CodeAnalysis;
using System.Threading.Tasks;
using ActOn.Core.ErrorResponse;
using ActOn.Core.Models;
using ActOn.Models;

namespace ActOn.Errors;

public sealed class GetLandingPageReportError : ApiError
{
    private readonly Optional<Api1PageReport400Error1> _api1PageReport400Error1Value;

    private GetLandingPageReportError(Optional<Api1PageReport400Error1> api1PageReport400Error1Value,
        Optional<RawError> fallback) : base(fallback)
    {
        _api1PageReport400Error1Value = api1PageReport400Error1Value;
    }

    private static GetLandingPageReportError AsApi1PageReport400Error1(Api1PageReport400Error1 value) =>
        new(Optional<Api1PageReport400Error1>.Some(value), default);

    private static GetLandingPageReportError AsFallback(RawError value) => new(default, Optional<RawError>.Some(value));

    public bool TryGetApi1PageReport400Error1([NotNullWhen(true)] out Api1PageReport400Error1? value) =>
        _api1PageReport400Error1Value.TryGetValue(out value);

    public TResult Match<TResult>(Func<Api1PageReport400Error1, TResult> onApi1PageReport400Error1,
        Func<RawError, TResult> otherwise) =>
        this switch
        {
            _ when TryGetApi1PageReport400Error1(out var api1PageReport400Error1Value) => onApi1PageReport400Error1(
                api1PageReport400Error1Value),
            _ when TryGetRawError(out var fallback) => otherwise(fallback),
            _ => throw new InvalidOperationException($"{nameof(GetLandingPageReportError)} holds no value.")
        };

    public void Match(Action<Api1PageReport400Error1> onApi1PageReport400Error1, Action<RawError> otherwise)
    {
        if (TryGetApi1PageReport400Error1(out var api1PageReport400Error1Value)) onApi1PageReport400Error1(
            api1PageReport400Error1Value);
        else if (TryGetRawError(out var fallback)) otherwise(fallback);
        else throw new InvalidOperationException($"{nameof(GetLandingPageReportError)} holds no value.");
    }

    private static Task<GetLandingPageReportError> Create(FailedResponse response) =>
        response.StatusCode switch
        {
            400 => response.Json<Api1PageReport400Error1>().As(AsApi1PageReport400Error1),
            _ => response.RawBody().As(AsFallback)
        };

    internal static ApiErrorResponse<GetLandingPageReportError> Response { get; } = new(Create);
}
