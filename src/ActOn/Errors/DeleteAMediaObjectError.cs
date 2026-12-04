using System;
using System.Diagnostics.CodeAnalysis;
using System.Threading.Tasks;
using ActOn.Core.ErrorResponse;
using ActOn.Core.Models;
using ActOn.Models;

namespace ActOn.Errors;

public sealed class DeleteAMediaObjectError : ApiError
{
    private readonly Optional<Api1Media404ErrorDeleteAMediaObject> _api1Media404ErrorDeleteAMediaObjectValue;

    private DeleteAMediaObjectError(Optional<Api1Media404ErrorDeleteAMediaObject> api1Media404ErrorDeleteAMediaObjectValue,
        Optional<RawError> fallback) : base(fallback)
    {
        _api1Media404ErrorDeleteAMediaObjectValue = api1Media404ErrorDeleteAMediaObjectValue;
    }

    private static DeleteAMediaObjectError AsApi1Media404ErrorDeleteAMediaObject(Api1Media404ErrorDeleteAMediaObject value) =>
        new(Optional<Api1Media404ErrorDeleteAMediaObject>.Some(value), default);

    private static DeleteAMediaObjectError AsFallback(RawError value) => new(default, Optional<RawError>.Some(value));

    public bool TryGetApi1Media404ErrorDeleteAMediaObject([NotNullWhen(true)] out Api1Media404ErrorDeleteAMediaObject? value) =>
        _api1Media404ErrorDeleteAMediaObjectValue.TryGetValue(out value);

    public TResult Match<TResult>(Func<Api1Media404ErrorDeleteAMediaObject, TResult> onApi1Media404ErrorDeleteAMediaObject,
        Func<RawError, TResult> otherwise) =>
        this switch
        {
            _ when TryGetApi1Media404ErrorDeleteAMediaObject(
                out var api1Media404ErrorDeleteAMediaObjectValue) => onApi1Media404ErrorDeleteAMediaObject(
                api1Media404ErrorDeleteAMediaObjectValue),
            _ when TryGetRawError(out var fallback) => otherwise(fallback),
            _ => throw new InvalidOperationException($"{nameof(DeleteAMediaObjectError)} holds no value.")
        };

    public void Match(Action<Api1Media404ErrorDeleteAMediaObject> onApi1Media404ErrorDeleteAMediaObject,
        Action<RawError> otherwise)
    {
        if (TryGetApi1Media404ErrorDeleteAMediaObject(
            out var api1Media404ErrorDeleteAMediaObjectValue)) onApi1Media404ErrorDeleteAMediaObject(
            api1Media404ErrorDeleteAMediaObjectValue);
        else if (TryGetRawError(out var fallback)) otherwise(fallback);
        else throw new InvalidOperationException($"{nameof(DeleteAMediaObjectError)} holds no value.");
    }

    private static Task<DeleteAMediaObjectError> Create(FailedResponse response) =>
        response.StatusCode switch
        {
            404 => response.Json<Api1Media404ErrorDeleteAMediaObject>().As(AsApi1Media404ErrorDeleteAMediaObject),
            _ => response.RawBody().As(AsFallback)
        };

    internal static ApiErrorResponse<DeleteAMediaObjectError> Response { get; } = new(Create);
}
