using System;
using System.Diagnostics.CodeAnalysis;
using System.Threading.Tasks;
using ActOn.Core.ErrorResponse;
using ActOn.Core.Models;
using ActOn.Models;

namespace ActOn.Errors;

public sealed class UpdateALogoError : ApiError
{
    private readonly Optional<Api1Logo400Error1> _api1Logo400Error1Value;

    private UpdateALogoError(Optional<Api1Logo400Error1> api1Logo400Error1Value,
        Optional<RawError> fallback) : base(fallback)
    {
        _api1Logo400Error1Value = api1Logo400Error1Value;
    }

    private static UpdateALogoError AsApi1Logo400Error1(Api1Logo400Error1 value) =>
        new(Optional<Api1Logo400Error1>.Some(value), default);

    private static UpdateALogoError AsFallback(RawError value) => new(default, Optional<RawError>.Some(value));

    public bool TryGetApi1Logo400Error1([NotNullWhen(true)] out Api1Logo400Error1? value) =>
        _api1Logo400Error1Value.TryGetValue(out value);

    public TResult Match<TResult>(Func<Api1Logo400Error1, TResult> onApi1Logo400Error1,
        Func<RawError, TResult> otherwise) =>
        this switch
        {
            _ when TryGetApi1Logo400Error1(out var api1Logo400Error1Value) => onApi1Logo400Error1(
                api1Logo400Error1Value),
            _ when TryGetRawError(out var fallback) => otherwise(fallback),
            _ => throw new InvalidOperationException($"{nameof(UpdateALogoError)} holds no value.")
        };

    public void Match(Action<Api1Logo400Error1> onApi1Logo400Error1, Action<RawError> otherwise)
    {
        if (TryGetApi1Logo400Error1(out var api1Logo400Error1Value)) onApi1Logo400Error1(api1Logo400Error1Value);
        else if (TryGetRawError(out var fallback)) otherwise(fallback);
        else throw new InvalidOperationException($"{nameof(UpdateALogoError)} holds no value.");
    }

    private static Task<UpdateALogoError> Create(FailedResponse response) =>
        response.StatusCode switch
        {
            400 => response.Json<Api1Logo400Error1>().As(AsApi1Logo400Error1),
            _ => response.RawBody().As(AsFallback)
        };

    internal static ApiErrorResponse<UpdateALogoError> Response { get; } = new(Create);
}
