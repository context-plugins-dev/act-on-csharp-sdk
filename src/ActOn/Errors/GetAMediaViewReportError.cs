using System;
using System.Diagnostics.CodeAnalysis;
using System.Threading.Tasks;
using ActOn.Core.ErrorResponse;
using ActOn.Core.Models;
using ActOn.Models;

namespace ActOn.Errors;

public sealed class GetAMediaViewReportError : ApiError
{
    private readonly Optional<Api1MediaReportViews400ErrorGetAMediaViewReport> _api1MediaReportViews400ErrorGetAMediaViewReportValue;

    private GetAMediaViewReportError(Optional<Api1MediaReportViews400ErrorGetAMediaViewReport> api1MediaReportViews400ErrorGetAMediaViewReportValue,
        Optional<RawError> fallback) : base(fallback)
    {
        _api1MediaReportViews400ErrorGetAMediaViewReportValue = api1MediaReportViews400ErrorGetAMediaViewReportValue;
    }

    private static GetAMediaViewReportError AsApi1MediaReportViews400ErrorGetAMediaViewReport(Api1MediaReportViews400ErrorGetAMediaViewReport value) =>
        new(Optional<Api1MediaReportViews400ErrorGetAMediaViewReport>.Some(value), default);

    private static GetAMediaViewReportError AsFallback(RawError value) => new(default, Optional<RawError>.Some(value));

    public bool TryGetApi1MediaReportViews400ErrorGetAMediaViewReport([NotNullWhen(true)] out Api1MediaReportViews400ErrorGetAMediaViewReport? value) =>
        _api1MediaReportViews400ErrorGetAMediaViewReportValue.TryGetValue(out value);

    public TResult Match<TResult>(Func<Api1MediaReportViews400ErrorGetAMediaViewReport, TResult> onApi1MediaReportViews400ErrorGetAMediaViewReport,
        Func<RawError, TResult> otherwise) =>
        this switch
        {
            _ when TryGetApi1MediaReportViews400ErrorGetAMediaViewReport(
                out var api1MediaReportViews400ErrorGetAMediaViewReportValue) => onApi1MediaReportViews400ErrorGetAMediaViewReport(
                api1MediaReportViews400ErrorGetAMediaViewReportValue),
            _ when TryGetRawError(out var fallback) => otherwise(fallback),
            _ => throw new InvalidOperationException($"{nameof(GetAMediaViewReportError)} holds no value.")
        };

    public void Match(Action<Api1MediaReportViews400ErrorGetAMediaViewReport> onApi1MediaReportViews400ErrorGetAMediaViewReport,
        Action<RawError> otherwise)
    {
        if (TryGetApi1MediaReportViews400ErrorGetAMediaViewReport(
            out var api1MediaReportViews400ErrorGetAMediaViewReportValue)) onApi1MediaReportViews400ErrorGetAMediaViewReport(
            api1MediaReportViews400ErrorGetAMediaViewReportValue);
        else if (TryGetRawError(out var fallback)) otherwise(fallback);
        else throw new InvalidOperationException($"{nameof(GetAMediaViewReportError)} holds no value.");
    }

    private static Task<GetAMediaViewReportError> Create(FailedResponse response) =>
        response.StatusCode switch
        {
            400 => response.Json<Api1MediaReportViews400ErrorGetAMediaViewReport>().As(
                AsApi1MediaReportViews400ErrorGetAMediaViewReport),
            _ => response.RawBody().As(AsFallback)
        };

    internal static ApiErrorResponse<GetAMediaViewReportError> Response { get; } = new(Create);
}
