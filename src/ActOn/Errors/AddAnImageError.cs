using System;
using System.Diagnostics.CodeAnalysis;
using System.Threading.Tasks;
using ActOn.Core.ErrorResponse;
using ActOn.Core.Models;
using ActOn.Models;

namespace ActOn.Errors;

public sealed class AddAnImageError : ApiError
{
    private readonly Optional<Api1Image400Error1> _api1Image400Error1Value;

    private AddAnImageError(Optional<Api1Image400Error1> api1Image400Error1Value,
        Optional<RawError> fallback) : base(fallback)
    {
        _api1Image400Error1Value = api1Image400Error1Value;
    }

    private static AddAnImageError AsApi1Image400Error1(Api1Image400Error1 value) =>
        new(Optional<Api1Image400Error1>.Some(value), default);

    private static AddAnImageError AsFallback(RawError value) => new(default, Optional<RawError>.Some(value));

    public bool TryGetApi1Image400Error1([NotNullWhen(true)] out Api1Image400Error1? value) =>
        _api1Image400Error1Value.TryGetValue(out value);

    public TResult Match<TResult>(Func<Api1Image400Error1, TResult> onApi1Image400Error1,
        Func<RawError, TResult> otherwise) =>
        this switch
        {
            _ when TryGetApi1Image400Error1(out var api1Image400Error1Value) => onApi1Image400Error1(
                api1Image400Error1Value),
            _ when TryGetRawError(out var fallback) => otherwise(fallback),
            _ => throw new InvalidOperationException($"{nameof(AddAnImageError)} holds no value.")
        };

    public void Match(Action<Api1Image400Error1> onApi1Image400Error1, Action<RawError> otherwise)
    {
        if (TryGetApi1Image400Error1(out var api1Image400Error1Value)) onApi1Image400Error1(api1Image400Error1Value);
        else if (TryGetRawError(out var fallback)) otherwise(fallback);
        else throw new InvalidOperationException($"{nameof(AddAnImageError)} holds no value.");
    }

    private static Task<AddAnImageError> Create(FailedResponse response) =>
        response.StatusCode switch
        {
            400 => response.Json<Api1Image400Error1>().As(AsApi1Image400Error1),
            _ => response.RawBody().As(AsFallback)
        };

    internal static ApiErrorResponse<AddAnImageError> Response { get; } = new(Create);
}
