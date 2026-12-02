using System;
using System.Diagnostics.CodeAnalysis;
using System.Threading.Tasks;
using ActOn.Core.ErrorResponse;
using ActOn.Core.Models;
using ActOn.Models;

namespace ActOn.Errors;

public sealed class GetAMediaViewReportError : ApiError
{
    private readonly Optional<Api1MediaReportViews400Error1> _api1MediaReportViews400Error1Value;

    private GetAMediaViewReportError(Optional<Api1MediaReportViews400Error1> api1MediaReportViews400Error1Value,
        Optional<RawError> fallback) : base(fallback)
    {
        _api1MediaReportViews400Error1Value = api1MediaReportViews400Error1Value;
    }

    private static GetAMediaViewReportError AsApi1MediaReportViews400Error1(Api1MediaReportViews400Error1 value) =>
        new(Optional<Api1MediaReportViews400Error1>.Some(value), default);

    private static GetAMediaViewReportError AsFallback(RawError value) => new(default, Optional<RawError>.Some(value));

    public bool TryGetApi1MediaReportViews400Error1([NotNullWhen(true)] out Api1MediaReportViews400Error1? value) =>
        _api1MediaReportViews400Error1Value.TryGetValue(out value);

    public TResult Match<TResult>(Func<Api1MediaReportViews400Error1, TResult> onApi1MediaReportViews400Error1,
        Func<RawError, TResult> otherwise) =>
        this switch
        {
            _ when TryGetApi1MediaReportViews400Error1(
                out var api1MediaReportViews400Error1Value) => onApi1MediaReportViews400Error1(
                api1MediaReportViews400Error1Value),
            _ when TryGetRawError(out var fallback) => otherwise(fallback),
            _ => throw new InvalidOperationException($"{nameof(GetAMediaViewReportError)} holds no value.")
        };

    public void Match(Action<Api1MediaReportViews400Error1> onApi1MediaReportViews400Error1, Action<RawError> otherwise)
    {
        if (TryGetApi1MediaReportViews400Error1(
            out var api1MediaReportViews400Error1Value)) onApi1MediaReportViews400Error1(
            api1MediaReportViews400Error1Value);
        else if (TryGetRawError(out var fallback)) otherwise(fallback);
        else throw new InvalidOperationException($"{nameof(GetAMediaViewReportError)} holds no value.");
    }

    private static Task<GetAMediaViewReportError> Create(FailedResponse response) =>
        response.StatusCode switch
        {
            400 => response.Json<Api1MediaReportViews400Error1>().As(AsApi1MediaReportViews400Error1),
            _ => response.RawBody().As(AsFallback)
        };

    internal static ApiErrorResponse<GetAMediaViewReportError> Response { get; } = new(Create);
}
