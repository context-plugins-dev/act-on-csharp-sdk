using System;
using System.Diagnostics.CodeAnalysis;
using System.Threading.Tasks;
using ActOn.Core.ErrorResponse;
using ActOn.Core.Models;
using ActOn.Models;

namespace ActOn.Errors;

public sealed class GetFormReportError : ApiError
{
    private readonly Optional<Api1FormReport400ErrorGetFormReport> _api1FormReport400ErrorGetFormReportValue;

    private GetFormReportError(Optional<Api1FormReport400ErrorGetFormReport> api1FormReport400ErrorGetFormReportValue,
        Optional<RawError> fallback) : base(fallback)
    {
        _api1FormReport400ErrorGetFormReportValue = api1FormReport400ErrorGetFormReportValue;
    }

    private static GetFormReportError AsApi1FormReport400ErrorGetFormReport(Api1FormReport400ErrorGetFormReport value) =>
        new(Optional<Api1FormReport400ErrorGetFormReport>.Some(value), default);

    private static GetFormReportError AsFallback(RawError value) => new(default, Optional<RawError>.Some(value));

    public bool TryGetApi1FormReport400ErrorGetFormReport([NotNullWhen(true)] out Api1FormReport400ErrorGetFormReport? value) =>
        _api1FormReport400ErrorGetFormReportValue.TryGetValue(out value);

    public TResult Match<TResult>(Func<Api1FormReport400ErrorGetFormReport, TResult> onApi1FormReport400ErrorGetFormReport,
        Func<RawError, TResult> otherwise) =>
        this switch
        {
            _ when TryGetApi1FormReport400ErrorGetFormReport(
                out var api1FormReport400ErrorGetFormReportValue) => onApi1FormReport400ErrorGetFormReport(
                api1FormReport400ErrorGetFormReportValue),
            _ when TryGetRawError(out var fallback) => otherwise(fallback),
            _ => throw new InvalidOperationException($"{nameof(GetFormReportError)} holds no value.")
        };

    public void Match(Action<Api1FormReport400ErrorGetFormReport> onApi1FormReport400ErrorGetFormReport,
        Action<RawError> otherwise)
    {
        if (TryGetApi1FormReport400ErrorGetFormReport(
            out var api1FormReport400ErrorGetFormReportValue)) onApi1FormReport400ErrorGetFormReport(
            api1FormReport400ErrorGetFormReportValue);
        else if (TryGetRawError(out var fallback)) otherwise(fallback);
        else throw new InvalidOperationException($"{nameof(GetFormReportError)} holds no value.");
    }

    private static Task<GetFormReportError> Create(FailedResponse response) =>
        response.StatusCode switch
        {
            400 => response.Json<Api1FormReport400ErrorGetFormReport>().As(AsApi1FormReport400ErrorGetFormReport),
            _ => response.RawBody().As(AsFallback)
        };

    internal static ApiErrorResponse<GetFormReportError> Response { get; } = new(Create);
}
