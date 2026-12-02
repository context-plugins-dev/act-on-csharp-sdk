using System;
using System.Diagnostics.CodeAnalysis;
using System.Threading.Tasks;
using ActOn.Core.ErrorResponse;
using ActOn.Core.Models;
using ActOn.Models;

namespace ActOn.Errors;

public sealed class DeleteAnImageError : ApiError
{
    private readonly Optional<Api1Image404Error1> _api1Image404Error1Value;

    private DeleteAnImageError(Optional<Api1Image404Error1> api1Image404Error1Value,
        Optional<RawError> fallback) : base(fallback)
    {
        _api1Image404Error1Value = api1Image404Error1Value;
    }

    private static DeleteAnImageError AsApi1Image404Error1(Api1Image404Error1 value) =>
        new(Optional<Api1Image404Error1>.Some(value), default);

    private static DeleteAnImageError AsFallback(RawError value) => new(default, Optional<RawError>.Some(value));

    public bool TryGetApi1Image404Error1([NotNullWhen(true)] out Api1Image404Error1? value) =>
        _api1Image404Error1Value.TryGetValue(out value);

    public TResult Match<TResult>(Func<Api1Image404Error1, TResult> onApi1Image404Error1,
        Func<RawError, TResult> otherwise) =>
        this switch
        {
            _ when TryGetApi1Image404Error1(out var api1Image404Error1Value) => onApi1Image404Error1(
                api1Image404Error1Value),
            _ when TryGetRawError(out var fallback) => otherwise(fallback),
            _ => throw new InvalidOperationException($"{nameof(DeleteAnImageError)} holds no value.")
        };

    public void Match(Action<Api1Image404Error1> onApi1Image404Error1, Action<RawError> otherwise)
    {
        if (TryGetApi1Image404Error1(out var api1Image404Error1Value)) onApi1Image404Error1(api1Image404Error1Value);
        else if (TryGetRawError(out var fallback)) otherwise(fallback);
        else throw new InvalidOperationException($"{nameof(DeleteAnImageError)} holds no value.");
    }

    private static Task<DeleteAnImageError> Create(FailedResponse response) =>
        response.StatusCode switch
        {
            404 => response.Json<Api1Image404Error1>().As(AsApi1Image404Error1),
            _ => response.RawBody().As(AsFallback)
        };

    internal static ApiErrorResponse<DeleteAnImageError> Response { get; } = new(Create);
}
