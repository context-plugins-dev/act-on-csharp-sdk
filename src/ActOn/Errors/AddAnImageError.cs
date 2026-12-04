using System;
using System.Diagnostics.CodeAnalysis;
using System.Threading.Tasks;
using ActOn.Core.ErrorResponse;
using ActOn.Core.Models;
using ActOn.Models;

namespace ActOn.Errors;

public sealed class AddAnImageError : ApiError
{
    private readonly Optional<Api1Image400ErrorAddAnImage> _api1Image400ErrorAddAnImageValue;

    private AddAnImageError(Optional<Api1Image400ErrorAddAnImage> api1Image400ErrorAddAnImageValue,
        Optional<RawError> fallback) : base(fallback)
    {
        _api1Image400ErrorAddAnImageValue = api1Image400ErrorAddAnImageValue;
    }

    private static AddAnImageError AsApi1Image400ErrorAddAnImage(Api1Image400ErrorAddAnImage value) =>
        new(Optional<Api1Image400ErrorAddAnImage>.Some(value), default);

    private static AddAnImageError AsFallback(RawError value) => new(default, Optional<RawError>.Some(value));

    public bool TryGetApi1Image400ErrorAddAnImage([NotNullWhen(true)] out Api1Image400ErrorAddAnImage? value) =>
        _api1Image400ErrorAddAnImageValue.TryGetValue(out value);

    public TResult Match<TResult>(Func<Api1Image400ErrorAddAnImage, TResult> onApi1Image400ErrorAddAnImage,
        Func<RawError, TResult> otherwise) =>
        this switch
        {
            _ when TryGetApi1Image400ErrorAddAnImage(
                out var api1Image400ErrorAddAnImageValue) => onApi1Image400ErrorAddAnImage(
                api1Image400ErrorAddAnImageValue),
            _ when TryGetRawError(out var fallback) => otherwise(fallback),
            _ => throw new InvalidOperationException($"{nameof(AddAnImageError)} holds no value.")
        };

    public void Match(Action<Api1Image400ErrorAddAnImage> onApi1Image400ErrorAddAnImage, Action<RawError> otherwise)
    {
        if (TryGetApi1Image400ErrorAddAnImage(out var api1Image400ErrorAddAnImageValue)) onApi1Image400ErrorAddAnImage(
            api1Image400ErrorAddAnImageValue);
        else if (TryGetRawError(out var fallback)) otherwise(fallback);
        else throw new InvalidOperationException($"{nameof(AddAnImageError)} holds no value.");
    }

    private static Task<AddAnImageError> Create(FailedResponse response) =>
        response.StatusCode switch
        {
            400 => response.Json<Api1Image400ErrorAddAnImage>().As(AsApi1Image400ErrorAddAnImage),
            _ => response.RawBody().As(AsFallback)
        };

    internal static ApiErrorResponse<AddAnImageError> Response { get; } = new(Create);
}
