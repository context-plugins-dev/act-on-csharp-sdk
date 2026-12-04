using System;
using System.Diagnostics.CodeAnalysis;
using System.Threading.Tasks;
using ActOn.Core.ErrorResponse;
using ActOn.Core.Models;
using ActOn.Models;

namespace ActOn.Errors;

public sealed class DeleteAnImageError : ApiError
{
    private readonly Optional<Api1Image404ErrorDeleteAnImage> _api1Image404ErrorDeleteAnImageValue;

    private DeleteAnImageError(Optional<Api1Image404ErrorDeleteAnImage> api1Image404ErrorDeleteAnImageValue,
        Optional<RawError> fallback) : base(fallback)
    {
        _api1Image404ErrorDeleteAnImageValue = api1Image404ErrorDeleteAnImageValue;
    }

    private static DeleteAnImageError AsApi1Image404ErrorDeleteAnImage(Api1Image404ErrorDeleteAnImage value) =>
        new(Optional<Api1Image404ErrorDeleteAnImage>.Some(value), default);

    private static DeleteAnImageError AsFallback(RawError value) => new(default, Optional<RawError>.Some(value));

    public bool TryGetApi1Image404ErrorDeleteAnImage([NotNullWhen(true)] out Api1Image404ErrorDeleteAnImage? value) =>
        _api1Image404ErrorDeleteAnImageValue.TryGetValue(out value);

    public TResult Match<TResult>(Func<Api1Image404ErrorDeleteAnImage, TResult> onApi1Image404ErrorDeleteAnImage,
        Func<RawError, TResult> otherwise) =>
        this switch
        {
            _ when TryGetApi1Image404ErrorDeleteAnImage(
                out var api1Image404ErrorDeleteAnImageValue) => onApi1Image404ErrorDeleteAnImage(
                api1Image404ErrorDeleteAnImageValue),
            _ when TryGetRawError(out var fallback) => otherwise(fallback),
            _ => throw new InvalidOperationException($"{nameof(DeleteAnImageError)} holds no value.")
        };

    public void Match(Action<Api1Image404ErrorDeleteAnImage> onApi1Image404ErrorDeleteAnImage,
        Action<RawError> otherwise)
    {
        if (TryGetApi1Image404ErrorDeleteAnImage(
            out var api1Image404ErrorDeleteAnImageValue)) onApi1Image404ErrorDeleteAnImage(
            api1Image404ErrorDeleteAnImageValue);
        else if (TryGetRawError(out var fallback)) otherwise(fallback);
        else throw new InvalidOperationException($"{nameof(DeleteAnImageError)} holds no value.");
    }

    private static Task<DeleteAnImageError> Create(FailedResponse response) =>
        response.StatusCode switch
        {
            404 => response.Json<Api1Image404ErrorDeleteAnImage>().As(AsApi1Image404ErrorDeleteAnImage),
            _ => response.RawBody().As(AsFallback)
        };

    internal static ApiErrorResponse<DeleteAnImageError> Response { get; } = new(Create);
}
