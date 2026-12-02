using System;
using System.Diagnostics.CodeAnalysis;
using System.Threading.Tasks;
using ActOn.Core.ErrorResponse;
using ActOn.Core.Models;
using ActOn.Models;

namespace ActOn.Errors;

public sealed class GetListUploadStatusError : ApiError
{
    private readonly Optional<Api1ListStatus400Error1> _api1ListStatus400Error1Value;

    private GetListUploadStatusError(Optional<Api1ListStatus400Error1> api1ListStatus400Error1Value,
        Optional<RawError> fallback) : base(fallback)
    {
        _api1ListStatus400Error1Value = api1ListStatus400Error1Value;
    }

    private static GetListUploadStatusError AsApi1ListStatus400Error1(Api1ListStatus400Error1 value) =>
        new(Optional<Api1ListStatus400Error1>.Some(value), default);

    private static GetListUploadStatusError AsFallback(RawError value) => new(default, Optional<RawError>.Some(value));

    public bool TryGetApi1ListStatus400Error1([NotNullWhen(true)] out Api1ListStatus400Error1? value) =>
        _api1ListStatus400Error1Value.TryGetValue(out value);

    public TResult Match<TResult>(Func<Api1ListStatus400Error1, TResult> onApi1ListStatus400Error1,
        Func<RawError, TResult> otherwise) =>
        this switch
        {
            _ when TryGetApi1ListStatus400Error1(out var api1ListStatus400Error1Value) => onApi1ListStatus400Error1(
                api1ListStatus400Error1Value),
            _ when TryGetRawError(out var fallback) => otherwise(fallback),
            _ => throw new InvalidOperationException($"{nameof(GetListUploadStatusError)} holds no value.")
        };

    public void Match(Action<Api1ListStatus400Error1> onApi1ListStatus400Error1, Action<RawError> otherwise)
    {
        if (TryGetApi1ListStatus400Error1(out var api1ListStatus400Error1Value)) onApi1ListStatus400Error1(
            api1ListStatus400Error1Value);
        else if (TryGetRawError(out var fallback)) otherwise(fallback);
        else throw new InvalidOperationException($"{nameof(GetListUploadStatusError)} holds no value.");
    }

    private static Task<GetListUploadStatusError> Create(FailedResponse response) =>
        response.StatusCode switch
        {
            400 => response.Json<Api1ListStatus400Error1>().As(AsApi1ListStatus400Error1),
            _ => response.RawBody().As(AsFallback)
        };

    internal static ApiErrorResponse<GetListUploadStatusError> Response { get; } = new(Create);
}
