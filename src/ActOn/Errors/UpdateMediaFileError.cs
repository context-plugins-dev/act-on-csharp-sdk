using System;
using System.Diagnostics.CodeAnalysis;
using System.Threading.Tasks;
using ActOn.Core.ErrorResponse;
using ActOn.Core.Models;
using ActOn.Models;

namespace ActOn.Errors;

public sealed class UpdateMediaFileError : ApiError
{
    private readonly Optional<Api1Media400ErrorUpdateMediaFile> _api1Media400ErrorUpdateMediaFileValue;

    private UpdateMediaFileError(Optional<Api1Media400ErrorUpdateMediaFile> api1Media400ErrorUpdateMediaFileValue,
        Optional<RawError> fallback) : base(fallback)
    {
        _api1Media400ErrorUpdateMediaFileValue = api1Media400ErrorUpdateMediaFileValue;
    }

    private static UpdateMediaFileError AsApi1Media400ErrorUpdateMediaFile(Api1Media400ErrorUpdateMediaFile value) =>
        new(Optional<Api1Media400ErrorUpdateMediaFile>.Some(value), default);

    private static UpdateMediaFileError AsFallback(RawError value) => new(default, Optional<RawError>.Some(value));

    public bool TryGetApi1Media400ErrorUpdateMediaFile([NotNullWhen(true)] out Api1Media400ErrorUpdateMediaFile? value) =>
        _api1Media400ErrorUpdateMediaFileValue.TryGetValue(out value);

    public TResult Match<TResult>(Func<Api1Media400ErrorUpdateMediaFile, TResult> onApi1Media400ErrorUpdateMediaFile,
        Func<RawError, TResult> otherwise) =>
        this switch
        {
            _ when TryGetApi1Media400ErrorUpdateMediaFile(
                out var api1Media400ErrorUpdateMediaFileValue) => onApi1Media400ErrorUpdateMediaFile(
                api1Media400ErrorUpdateMediaFileValue),
            _ when TryGetRawError(out var fallback) => otherwise(fallback),
            _ => throw new InvalidOperationException($"{nameof(UpdateMediaFileError)} holds no value.")
        };

    public void Match(Action<Api1Media400ErrorUpdateMediaFile> onApi1Media400ErrorUpdateMediaFile,
        Action<RawError> otherwise)
    {
        if (TryGetApi1Media400ErrorUpdateMediaFile(
            out var api1Media400ErrorUpdateMediaFileValue)) onApi1Media400ErrorUpdateMediaFile(
            api1Media400ErrorUpdateMediaFileValue);
        else if (TryGetRawError(out var fallback)) otherwise(fallback);
        else throw new InvalidOperationException($"{nameof(UpdateMediaFileError)} holds no value.");
    }

    private static Task<UpdateMediaFileError> Create(FailedResponse response) =>
        response.StatusCode switch
        {
            400 => response.Json<Api1Media400ErrorUpdateMediaFile>().As(AsApi1Media400ErrorUpdateMediaFile),
            _ => response.RawBody().As(AsFallback)
        };

    internal static ApiErrorResponse<UpdateMediaFileError> Response { get; } = new(Create);
}
