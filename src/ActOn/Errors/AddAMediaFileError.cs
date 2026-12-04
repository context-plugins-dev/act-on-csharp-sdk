using System;
using System.Diagnostics.CodeAnalysis;
using System.Threading.Tasks;
using ActOn.Core.ErrorResponse;
using ActOn.Core.Models;
using ActOn.Models;

namespace ActOn.Errors;

public sealed class AddAMediaFileError : ApiError
{
    private readonly Optional<Api1Media403ErrorAddAMediaFile> _api1Media403ErrorAddAMediaFileValue;

    private AddAMediaFileError(Optional<Api1Media403ErrorAddAMediaFile> api1Media403ErrorAddAMediaFileValue,
        Optional<RawError> fallback) : base(fallback)
    {
        _api1Media403ErrorAddAMediaFileValue = api1Media403ErrorAddAMediaFileValue;
    }

    private static AddAMediaFileError AsApi1Media403ErrorAddAMediaFile(Api1Media403ErrorAddAMediaFile value) =>
        new(Optional<Api1Media403ErrorAddAMediaFile>.Some(value), default);

    private static AddAMediaFileError AsFallback(RawError value) => new(default, Optional<RawError>.Some(value));

    public bool TryGetApi1Media403ErrorAddAMediaFile([NotNullWhen(true)] out Api1Media403ErrorAddAMediaFile? value) =>
        _api1Media403ErrorAddAMediaFileValue.TryGetValue(out value);

    public TResult Match<TResult>(Func<Api1Media403ErrorAddAMediaFile, TResult> onApi1Media403ErrorAddAMediaFile,
        Func<RawError, TResult> otherwise) =>
        this switch
        {
            _ when TryGetApi1Media403ErrorAddAMediaFile(
                out var api1Media403ErrorAddAMediaFileValue) => onApi1Media403ErrorAddAMediaFile(
                api1Media403ErrorAddAMediaFileValue),
            _ when TryGetRawError(out var fallback) => otherwise(fallback),
            _ => throw new InvalidOperationException($"{nameof(AddAMediaFileError)} holds no value.")
        };

    public void Match(Action<Api1Media403ErrorAddAMediaFile> onApi1Media403ErrorAddAMediaFile,
        Action<RawError> otherwise)
    {
        if (TryGetApi1Media403ErrorAddAMediaFile(
            out var api1Media403ErrorAddAMediaFileValue)) onApi1Media403ErrorAddAMediaFile(
            api1Media403ErrorAddAMediaFileValue);
        else if (TryGetRawError(out var fallback)) otherwise(fallback);
        else throw new InvalidOperationException($"{nameof(AddAMediaFileError)} holds no value.");
    }

    private static Task<AddAMediaFileError> Create(FailedResponse response) =>
        response.StatusCode switch
        {
            403 => response.Json<Api1Media403ErrorAddAMediaFile>().As(AsApi1Media403ErrorAddAMediaFile),
            _ => response.RawBody().As(AsFallback)
        };

    internal static ApiErrorResponse<AddAMediaFileError> Response { get; } = new(Create);
}
