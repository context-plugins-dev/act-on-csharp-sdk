using System;
using System.Diagnostics.CodeAnalysis;
using System.Threading.Tasks;
using ActOn.Core.ErrorResponse;
using ActOn.Core.Models;
using ActOn.Models;

namespace ActOn.Errors;

public sealed class GetJobReportError : ApiError
{
    private readonly Optional<HttpErrorResponse> _httpErrorResponseValue;

    private readonly Optional<RawError> _noContentValue;

    private GetJobReportError(Optional<HttpErrorResponse> httpErrorResponseValue,
        Optional<RawError> noContentValue,
        Optional<RawError> fallback) : base(fallback)
    {
        _httpErrorResponseValue = httpErrorResponseValue;
        _noContentValue = noContentValue;
    }

    private static GetJobReportError AsHttpErrorResponse(HttpErrorResponse value) =>
        new(Optional<HttpErrorResponse>.Some(value), default, default);

    private static GetJobReportError AsNoContent(RawError value) =>
        new(default, Optional<RawError>.Some(value), default);

    private static GetJobReportError AsFallback(RawError value) =>
        new(default, default, Optional<RawError>.Some(value));

    public bool TryGetHttpErrorResponse([NotNullWhen(true)] out HttpErrorResponse? value) =>
        _httpErrorResponseValue.TryGetValue(out value);

    public bool TryGetNoContent([NotNullWhen(true)] out RawError? value) => _noContentValue.TryGetValue(out value);

    public TResult Match<TResult>(Func<HttpErrorResponse, TResult> onHttpErrorResponse,
        Func<RawError, TResult> onNoContent,
        Func<RawError, TResult> otherwise) =>
        this switch
        {
            _ when TryGetHttpErrorResponse(out var httpErrorResponseValue) => onHttpErrorResponse(
                httpErrorResponseValue),
            _ when TryGetNoContent(out var noContentValue) => onNoContent(noContentValue),
            _ when TryGetRawError(out var fallback) => otherwise(fallback),
            _ => throw new InvalidOperationException($"{nameof(GetJobReportError)} holds no value.")
        };

    public void Match(Action<HttpErrorResponse> onHttpErrorResponse,
        Action<RawError> onNoContent,
        Action<RawError> otherwise)
    {
        if (TryGetHttpErrorResponse(out var httpErrorResponseValue)) onHttpErrorResponse(httpErrorResponseValue);
        else if (TryGetNoContent(out var noContentValue)) onNoContent(noContentValue);
        else if (TryGetRawError(out var fallback)) otherwise(fallback);
        else throw new InvalidOperationException($"{nameof(GetJobReportError)} holds no value.");
    }

    private static Task<GetJobReportError> Create(FailedResponse response) =>
        response.StatusCode switch
        {
            400 or 401 or 500 => response.Json<HttpErrorResponse>().As(AsHttpErrorResponse),
            403 or 415 => response.RawBody().As(AsNoContent),
            _ => response.RawBody().As(AsFallback)
        };

    internal static ApiErrorResponse<GetJobReportError> Response { get; } = new(Create);
}
