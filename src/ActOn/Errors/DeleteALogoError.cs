using System;
using System.Diagnostics.CodeAnalysis;
using System.Threading.Tasks;
using ActOn.Core.ErrorResponse;
using ActOn.Core.Models;
using ActOn.Models;

namespace ActOn.Errors;

public sealed class DeleteALogoError : ApiError
{
    private readonly Optional<Api1Logo404Error1> _api1Logo404Error1Value;

    private DeleteALogoError(Optional<Api1Logo404Error1> api1Logo404Error1Value,
        Optional<RawError> fallback) : base(fallback)
    {
        _api1Logo404Error1Value = api1Logo404Error1Value;
    }

    private static DeleteALogoError AsApi1Logo404Error1(Api1Logo404Error1 value) =>
        new(Optional<Api1Logo404Error1>.Some(value), default);

    private static DeleteALogoError AsFallback(RawError value) => new(default, Optional<RawError>.Some(value));

    public bool TryGetApi1Logo404Error1([NotNullWhen(true)] out Api1Logo404Error1? value) =>
        _api1Logo404Error1Value.TryGetValue(out value);

    public TResult Match<TResult>(Func<Api1Logo404Error1, TResult> onApi1Logo404Error1,
        Func<RawError, TResult> otherwise) =>
        this switch
        {
            _ when TryGetApi1Logo404Error1(out var api1Logo404Error1Value) => onApi1Logo404Error1(
                api1Logo404Error1Value),
            _ when TryGetRawError(out var fallback) => otherwise(fallback),
            _ => throw new InvalidOperationException($"{nameof(DeleteALogoError)} holds no value.")
        };

    public void Match(Action<Api1Logo404Error1> onApi1Logo404Error1, Action<RawError> otherwise)
    {
        if (TryGetApi1Logo404Error1(out var api1Logo404Error1Value)) onApi1Logo404Error1(api1Logo404Error1Value);
        else if (TryGetRawError(out var fallback)) otherwise(fallback);
        else throw new InvalidOperationException($"{nameof(DeleteALogoError)} holds no value.");
    }

    private static Task<DeleteALogoError> Create(FailedResponse response) =>
        response.StatusCode switch
        {
            404 => response.Json<Api1Logo404Error1>().As(AsApi1Logo404Error1),
            _ => response.RawBody().As(AsFallback)
        };

    internal static ApiErrorResponse<DeleteALogoError> Response { get; } = new(Create);
}
