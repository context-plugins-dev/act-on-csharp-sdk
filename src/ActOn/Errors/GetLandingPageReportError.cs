using System;
using System.Diagnostics.CodeAnalysis;
using System.Threading.Tasks;
using ActOn.Core.ErrorResponse;
using ActOn.Core.Models;
using ActOn.Models;

namespace ActOn.Errors;

public sealed class GetLandingPageReportError : ApiError
{
    private readonly Optional<Api1PageReport400ErrorGetLandingPageReport> _api1PageReport400ErrorGetLandingPageReportValue;

    private GetLandingPageReportError(Optional<Api1PageReport400ErrorGetLandingPageReport> api1PageReport400ErrorGetLandingPageReportValue,
        Optional<RawError> fallback) : base(fallback)
    {
        _api1PageReport400ErrorGetLandingPageReportValue = api1PageReport400ErrorGetLandingPageReportValue;
    }

    private static GetLandingPageReportError AsApi1PageReport400ErrorGetLandingPageReport(Api1PageReport400ErrorGetLandingPageReport value) =>
        new(Optional<Api1PageReport400ErrorGetLandingPageReport>.Some(value), default);

    private static GetLandingPageReportError AsFallback(RawError value) => new(default, Optional<RawError>.Some(value));

    public bool TryGetApi1PageReport400ErrorGetLandingPageReport([NotNullWhen(true)] out Api1PageReport400ErrorGetLandingPageReport? value) =>
        _api1PageReport400ErrorGetLandingPageReportValue.TryGetValue(out value);

    public TResult Match<TResult>(Func<Api1PageReport400ErrorGetLandingPageReport, TResult> onApi1PageReport400ErrorGetLandingPageReport,
        Func<RawError, TResult> otherwise) =>
        this switch
        {
            _ when TryGetApi1PageReport400ErrorGetLandingPageReport(
                out var api1PageReport400ErrorGetLandingPageReportValue) => onApi1PageReport400ErrorGetLandingPageReport(
                api1PageReport400ErrorGetLandingPageReportValue),
            _ when TryGetRawError(out var fallback) => otherwise(fallback),
            _ => throw new InvalidOperationException($"{nameof(GetLandingPageReportError)} holds no value.")
        };

    public void Match(Action<Api1PageReport400ErrorGetLandingPageReport> onApi1PageReport400ErrorGetLandingPageReport,
        Action<RawError> otherwise)
    {
        if (TryGetApi1PageReport400ErrorGetLandingPageReport(
            out var api1PageReport400ErrorGetLandingPageReportValue)) onApi1PageReport400ErrorGetLandingPageReport(
            api1PageReport400ErrorGetLandingPageReportValue);
        else if (TryGetRawError(out var fallback)) otherwise(fallback);
        else throw new InvalidOperationException($"{nameof(GetLandingPageReportError)} holds no value.");
    }

    private static Task<GetLandingPageReportError> Create(FailedResponse response) =>
        response.StatusCode switch
        {
            400 => response.Json<Api1PageReport400ErrorGetLandingPageReport>().As(
                AsApi1PageReport400ErrorGetLandingPageReport),
            _ => response.RawBody().As(AsFallback)
        };

    internal static ApiErrorResponse<GetLandingPageReportError> Response { get; } = new(Create);
}
