using System;
using System.Diagnostics.CodeAnalysis;
using System.Threading.Tasks;
using ActOn.Core.ErrorResponse;
using ActOn.Core.Models;
using ActOn.Models;

namespace ActOn.Errors;

public sealed class GetAMediaTimelineReportError : ApiError
{
    private readonly Optional<Api1MediaReportTimeline400ErrorGetAMediaTimelineReport> _api1MediaReportTimeline400ErrorGetAMediaTimelineReportValue;

    private GetAMediaTimelineReportError(Optional<Api1MediaReportTimeline400ErrorGetAMediaTimelineReport> api1MediaReportTimeline400ErrorGetAMediaTimelineReportValue,
        Optional<RawError> fallback) : base(fallback)
    {
        _api1MediaReportTimeline400ErrorGetAMediaTimelineReportValue =
            api1MediaReportTimeline400ErrorGetAMediaTimelineReportValue;
    }

    private static GetAMediaTimelineReportError AsApi1MediaReportTimeline400ErrorGetAMediaTimelineReport(Api1MediaReportTimeline400ErrorGetAMediaTimelineReport value) =>
        new(Optional<Api1MediaReportTimeline400ErrorGetAMediaTimelineReport>.Some(value), default);

    private static GetAMediaTimelineReportError AsFallback(RawError value) =>
        new(default, Optional<RawError>.Some(value));

    public bool TryGetApi1MediaReportTimeline400ErrorGetAMediaTimelineReport([NotNullWhen(true)] out Api1MediaReportTimeline400ErrorGetAMediaTimelineReport? value) =>
        _api1MediaReportTimeline400ErrorGetAMediaTimelineReportValue.TryGetValue(out value);

    public TResult Match<TResult>(Func<Api1MediaReportTimeline400ErrorGetAMediaTimelineReport, TResult> onApi1MediaReportTimeline400ErrorGetAMediaTimelineReport,
        Func<RawError, TResult> otherwise) =>
        this switch
        {
            _ when TryGetApi1MediaReportTimeline400ErrorGetAMediaTimelineReport(
                out var api1MediaReportTimeline400ErrorGetAMediaTimelineReportValue) => onApi1MediaReportTimeline400ErrorGetAMediaTimelineReport(
                api1MediaReportTimeline400ErrorGetAMediaTimelineReportValue),
            _ when TryGetRawError(out var fallback) => otherwise(fallback),
            _ => throw new InvalidOperationException($"{nameof(GetAMediaTimelineReportError)} holds no value.")
        };

    public void Match(Action<Api1MediaReportTimeline400ErrorGetAMediaTimelineReport> onApi1MediaReportTimeline400ErrorGetAMediaTimelineReport,
        Action<RawError> otherwise)
    {
        if (TryGetApi1MediaReportTimeline400ErrorGetAMediaTimelineReport(
            out var api1MediaReportTimeline400ErrorGetAMediaTimelineReportValue)) onApi1MediaReportTimeline400ErrorGetAMediaTimelineReport(
            api1MediaReportTimeline400ErrorGetAMediaTimelineReportValue);
        else if (TryGetRawError(out var fallback)) otherwise(fallback);
        else throw new InvalidOperationException($"{nameof(GetAMediaTimelineReportError)} holds no value.");
    }

    private static Task<GetAMediaTimelineReportError> Create(FailedResponse response) =>
        response.StatusCode switch
        {
            400 => response.Json<Api1MediaReportTimeline400ErrorGetAMediaTimelineReport>().As(
                AsApi1MediaReportTimeline400ErrorGetAMediaTimelineReport),
            _ => response.RawBody().As(AsFallback)
        };

    internal static ApiErrorResponse<GetAMediaTimelineReportError> Response { get; } = new(Create);
}
