using System;
using System.Diagnostics.CodeAnalysis;
using System.Threading.Tasks;
using ActOn.Core.ErrorResponse;
using ActOn.Core.Models;
using ActOn.Models;

namespace ActOn.Errors;

public sealed class GetMediaReportError : ApiError
{
    private readonly Optional<Api1MediaReport400ErrorGetMediaReport> _api1MediaReport400ErrorGetMediaReportValue;

    private GetMediaReportError(Optional<Api1MediaReport400ErrorGetMediaReport> api1MediaReport400ErrorGetMediaReportValue,
        Optional<RawError> fallback) : base(fallback)
    {
        _api1MediaReport400ErrorGetMediaReportValue = api1MediaReport400ErrorGetMediaReportValue;
    }

    private static GetMediaReportError AsApi1MediaReport400ErrorGetMediaReport(Api1MediaReport400ErrorGetMediaReport value) =>
        new(Optional<Api1MediaReport400ErrorGetMediaReport>.Some(value), default);

    private static GetMediaReportError AsFallback(RawError value) => new(default, Optional<RawError>.Some(value));

    public bool TryGetApi1MediaReport400ErrorGetMediaReport([NotNullWhen(true)] out Api1MediaReport400ErrorGetMediaReport? value) =>
        _api1MediaReport400ErrorGetMediaReportValue.TryGetValue(out value);

    public TResult Match<TResult>(Func<Api1MediaReport400ErrorGetMediaReport, TResult> onApi1MediaReport400ErrorGetMediaReport,
        Func<RawError, TResult> otherwise) =>
        this switch
        {
            _ when TryGetApi1MediaReport400ErrorGetMediaReport(
                out var api1MediaReport400ErrorGetMediaReportValue) => onApi1MediaReport400ErrorGetMediaReport(
                api1MediaReport400ErrorGetMediaReportValue),
            _ when TryGetRawError(out var fallback) => otherwise(fallback),
            _ => throw new InvalidOperationException($"{nameof(GetMediaReportError)} holds no value.")
        };

    public void Match(Action<Api1MediaReport400ErrorGetMediaReport> onApi1MediaReport400ErrorGetMediaReport,
        Action<RawError> otherwise)
    {
        if (TryGetApi1MediaReport400ErrorGetMediaReport(
            out var api1MediaReport400ErrorGetMediaReportValue)) onApi1MediaReport400ErrorGetMediaReport(
            api1MediaReport400ErrorGetMediaReportValue);
        else if (TryGetRawError(out var fallback)) otherwise(fallback);
        else throw new InvalidOperationException($"{nameof(GetMediaReportError)} holds no value.");
    }

    private static Task<GetMediaReportError> Create(FailedResponse response) =>
        response.StatusCode switch
        {
            400 => response.Json<Api1MediaReport400ErrorGetMediaReport>().As(AsApi1MediaReport400ErrorGetMediaReport),
            _ => response.RawBody().As(AsFallback)
        };

    internal static ApiErrorResponse<GetMediaReportError> Response { get; } = new(Create);
}
