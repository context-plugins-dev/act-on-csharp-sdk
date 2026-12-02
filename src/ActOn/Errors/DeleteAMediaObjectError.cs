using System;
using System.Diagnostics.CodeAnalysis;
using System.Threading.Tasks;
using ActOn.Core.ErrorResponse;
using ActOn.Core.Models;
using ActOn.Models;

namespace ActOn.Errors;

public sealed class DeleteAMediaObjectError : ApiError
{
    private readonly Optional<Api1Media404Error1> _api1Media404Error1Value;

    private DeleteAMediaObjectError(Optional<Api1Media404Error1> api1Media404Error1Value,
        Optional<RawError> fallback) : base(fallback)
    {
        _api1Media404Error1Value = api1Media404Error1Value;
    }

    private static DeleteAMediaObjectError AsApi1Media404Error1(Api1Media404Error1 value) =>
        new(Optional<Api1Media404Error1>.Some(value), default);

    private static DeleteAMediaObjectError AsFallback(RawError value) => new(default, Optional<RawError>.Some(value));

    public bool TryGetApi1Media404Error1([NotNullWhen(true)] out Api1Media404Error1? value) =>
        _api1Media404Error1Value.TryGetValue(out value);

    public TResult Match<TResult>(Func<Api1Media404Error1, TResult> onApi1Media404Error1,
        Func<RawError, TResult> otherwise) =>
        this switch
        {
            _ when TryGetApi1Media404Error1(out var api1Media404Error1Value) => onApi1Media404Error1(
                api1Media404Error1Value),
            _ when TryGetRawError(out var fallback) => otherwise(fallback),
            _ => throw new InvalidOperationException($"{nameof(DeleteAMediaObjectError)} holds no value.")
        };

    public void Match(Action<Api1Media404Error1> onApi1Media404Error1, Action<RawError> otherwise)
    {
        if (TryGetApi1Media404Error1(out var api1Media404Error1Value)) onApi1Media404Error1(api1Media404Error1Value);
        else if (TryGetRawError(out var fallback)) otherwise(fallback);
        else throw new InvalidOperationException($"{nameof(DeleteAMediaObjectError)} holds no value.");
    }

    private static Task<DeleteAMediaObjectError> Create(FailedResponse response) =>
        response.StatusCode switch
        {
            404 => response.Json<Api1Media404Error1>().As(AsApi1Media404Error1),
            _ => response.RawBody().As(AsFallback)
        };

    internal static ApiErrorResponse<DeleteAMediaObjectError> Response { get; } = new(Create);
}
