using System;
using System.Diagnostics.CodeAnalysis;
using System.Threading.Tasks;
using ActOn.Core.ErrorResponse;
using ActOn.Core.Models;
using ActOn.Models;

namespace ActOn.Errors;

public sealed class GetListUploadStatusError : ApiError
{
    private readonly Optional<Api1ListStatus400ErrorGetListUploadStatus> _api1ListStatus400ErrorGetListUploadStatusValue;

    private GetListUploadStatusError(Optional<Api1ListStatus400ErrorGetListUploadStatus> api1ListStatus400ErrorGetListUploadStatusValue,
        Optional<RawError> fallback) : base(fallback)
    {
        _api1ListStatus400ErrorGetListUploadStatusValue = api1ListStatus400ErrorGetListUploadStatusValue;
    }

    private static GetListUploadStatusError AsApi1ListStatus400ErrorGetListUploadStatus(Api1ListStatus400ErrorGetListUploadStatus value) =>
        new(Optional<Api1ListStatus400ErrorGetListUploadStatus>.Some(value), default);

    private static GetListUploadStatusError AsFallback(RawError value) => new(default, Optional<RawError>.Some(value));

    public bool TryGetApi1ListStatus400ErrorGetListUploadStatus([NotNullWhen(true)] out Api1ListStatus400ErrorGetListUploadStatus? value) =>
        _api1ListStatus400ErrorGetListUploadStatusValue.TryGetValue(out value);

    public TResult Match<TResult>(Func<Api1ListStatus400ErrorGetListUploadStatus, TResult> onApi1ListStatus400ErrorGetListUploadStatus,
        Func<RawError, TResult> otherwise) =>
        this switch
        {
            _ when TryGetApi1ListStatus400ErrorGetListUploadStatus(
                out var api1ListStatus400ErrorGetListUploadStatusValue) => onApi1ListStatus400ErrorGetListUploadStatus(
                api1ListStatus400ErrorGetListUploadStatusValue),
            _ when TryGetRawError(out var fallback) => otherwise(fallback),
            _ => throw new InvalidOperationException($"{nameof(GetListUploadStatusError)} holds no value.")
        };

    public void Match(Action<Api1ListStatus400ErrorGetListUploadStatus> onApi1ListStatus400ErrorGetListUploadStatus,
        Action<RawError> otherwise)
    {
        if (TryGetApi1ListStatus400ErrorGetListUploadStatus(
            out var api1ListStatus400ErrorGetListUploadStatusValue)) onApi1ListStatus400ErrorGetListUploadStatus(
            api1ListStatus400ErrorGetListUploadStatusValue);
        else if (TryGetRawError(out var fallback)) otherwise(fallback);
        else throw new InvalidOperationException($"{nameof(GetListUploadStatusError)} holds no value.");
    }

    private static Task<GetListUploadStatusError> Create(FailedResponse response) =>
        response.StatusCode switch
        {
            400 => response.Json<Api1ListStatus400ErrorGetListUploadStatus>().As(
                AsApi1ListStatus400ErrorGetListUploadStatus),
            _ => response.RawBody().As(AsFallback)
        };

    internal static ApiErrorResponse<GetListUploadStatusError> Response { get; } = new(Create);
}
