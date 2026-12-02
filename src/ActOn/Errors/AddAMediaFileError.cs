using System;
using System.Diagnostics.CodeAnalysis;
using System.Threading.Tasks;
using ActOn.Core.ErrorResponse;
using ActOn.Core.Models;
using ActOn.Models;

namespace ActOn.Errors;

public sealed class AddAMediaFileError : ApiError
{
    private readonly Optional<Api1Media403Error1> _api1Media403Error1Value;

    private AddAMediaFileError(Optional<Api1Media403Error1> api1Media403Error1Value,
        Optional<RawError> fallback) : base(fallback)
    {
        _api1Media403Error1Value = api1Media403Error1Value;
    }

    private static AddAMediaFileError AsApi1Media403Error1(Api1Media403Error1 value) =>
        new(Optional<Api1Media403Error1>.Some(value), default);

    private static AddAMediaFileError AsFallback(RawError value) => new(default, Optional<RawError>.Some(value));

    public bool TryGetApi1Media403Error1([NotNullWhen(true)] out Api1Media403Error1? value) =>
        _api1Media403Error1Value.TryGetValue(out value);

    public TResult Match<TResult>(Func<Api1Media403Error1, TResult> onApi1Media403Error1,
        Func<RawError, TResult> otherwise) =>
        this switch
        {
            _ when TryGetApi1Media403Error1(out var api1Media403Error1Value) => onApi1Media403Error1(
                api1Media403Error1Value),
            _ when TryGetRawError(out var fallback) => otherwise(fallback),
            _ => throw new InvalidOperationException($"{nameof(AddAMediaFileError)} holds no value.")
        };

    public void Match(Action<Api1Media403Error1> onApi1Media403Error1, Action<RawError> otherwise)
    {
        if (TryGetApi1Media403Error1(out var api1Media403Error1Value)) onApi1Media403Error1(api1Media403Error1Value);
        else if (TryGetRawError(out var fallback)) otherwise(fallback);
        else throw new InvalidOperationException($"{nameof(AddAMediaFileError)} holds no value.");
    }

    private static Task<AddAMediaFileError> Create(FailedResponse response) =>
        response.StatusCode switch
        {
            403 => response.Json<Api1Media403Error1>().As(AsApi1Media403Error1),
            _ => response.RawBody().As(AsFallback)
        };

    internal static ApiErrorResponse<AddAMediaFileError> Response { get; } = new(Create);
}
