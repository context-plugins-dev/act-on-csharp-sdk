using System;
using System.Diagnostics.CodeAnalysis;
using System.Threading.Tasks;
using ActOn.Core.ErrorResponse;
using ActOn.Core.Models;
using ActOn.Models;

namespace ActOn.Errors;

public sealed class AddAMediaLinkError : ApiError
{
    private readonly Optional<Api1Medialink400Error1> _api1Medialink400Error1Value;

    private AddAMediaLinkError(Optional<Api1Medialink400Error1> api1Medialink400Error1Value,
        Optional<RawError> fallback) : base(fallback)
    {
        _api1Medialink400Error1Value = api1Medialink400Error1Value;
    }

    private static AddAMediaLinkError AsApi1Medialink400Error1(Api1Medialink400Error1 value) =>
        new(Optional<Api1Medialink400Error1>.Some(value), default);

    private static AddAMediaLinkError AsFallback(RawError value) => new(default, Optional<RawError>.Some(value));

    public bool TryGetApi1Medialink400Error1([NotNullWhen(true)] out Api1Medialink400Error1? value) =>
        _api1Medialink400Error1Value.TryGetValue(out value);

    public TResult Match<TResult>(Func<Api1Medialink400Error1, TResult> onApi1Medialink400Error1,
        Func<RawError, TResult> otherwise) =>
        this switch
        {
            _ when TryGetApi1Medialink400Error1(out var api1Medialink400Error1Value) => onApi1Medialink400Error1(
                api1Medialink400Error1Value),
            _ when TryGetRawError(out var fallback) => otherwise(fallback),
            _ => throw new InvalidOperationException($"{nameof(AddAMediaLinkError)} holds no value.")
        };

    public void Match(Action<Api1Medialink400Error1> onApi1Medialink400Error1, Action<RawError> otherwise)
    {
        if (TryGetApi1Medialink400Error1(out var api1Medialink400Error1Value)) onApi1Medialink400Error1(
            api1Medialink400Error1Value);
        else if (TryGetRawError(out var fallback)) otherwise(fallback);
        else throw new InvalidOperationException($"{nameof(AddAMediaLinkError)} holds no value.");
    }

    private static Task<AddAMediaLinkError> Create(FailedResponse response) =>
        response.StatusCode switch
        {
            400 => response.Json<Api1Medialink400Error1>().As(AsApi1Medialink400Error1),
            _ => response.RawBody().As(AsFallback)
        };

    internal static ApiErrorResponse<AddAMediaLinkError> Response { get; } = new(Create);
}
