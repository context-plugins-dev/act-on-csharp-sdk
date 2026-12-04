using System;
using System.Diagnostics.CodeAnalysis;
using System.Threading.Tasks;
using ActOn.Core.ErrorResponse;
using ActOn.Core.Models;
using ActOn.Models;

namespace ActOn.Errors;

public sealed class DeleteALogoError : ApiError
{
    private readonly Optional<Api1Logo404ErrorModel> _api1Logo404ErrorModelValue;

    private DeleteALogoError(Optional<Api1Logo404ErrorModel> api1Logo404ErrorModelValue,
        Optional<RawError> fallback) : base(fallback)
    {
        _api1Logo404ErrorModelValue = api1Logo404ErrorModelValue;
    }

    private static DeleteALogoError AsApi1Logo404ErrorModel(Api1Logo404ErrorModel value) =>
        new(Optional<Api1Logo404ErrorModel>.Some(value), default);

    private static DeleteALogoError AsFallback(RawError value) => new(default, Optional<RawError>.Some(value));

    public bool TryGetApi1Logo404ErrorModel([NotNullWhen(true)] out Api1Logo404ErrorModel? value) =>
        _api1Logo404ErrorModelValue.TryGetValue(out value);

    public TResult Match<TResult>(Func<Api1Logo404ErrorModel, TResult> onApi1Logo404ErrorModel,
        Func<RawError, TResult> otherwise) =>
        this switch
        {
            _ when TryGetApi1Logo404ErrorModel(out var api1Logo404ErrorModelValue) => onApi1Logo404ErrorModel(
                api1Logo404ErrorModelValue),
            _ when TryGetRawError(out var fallback) => otherwise(fallback),
            _ => throw new InvalidOperationException($"{nameof(DeleteALogoError)} holds no value.")
        };

    public void Match(Action<Api1Logo404ErrorModel> onApi1Logo404ErrorModel, Action<RawError> otherwise)
    {
        if (TryGetApi1Logo404ErrorModel(out var api1Logo404ErrorModelValue)) onApi1Logo404ErrorModel(
            api1Logo404ErrorModelValue);
        else if (TryGetRawError(out var fallback)) otherwise(fallback);
        else throw new InvalidOperationException($"{nameof(DeleteALogoError)} holds no value.");
    }

    private static Task<DeleteALogoError> Create(FailedResponse response) =>
        response.StatusCode switch
        {
            404 => response.Json<Api1Logo404ErrorModel>().As(AsApi1Logo404ErrorModel),
            _ => response.RawBody().As(AsFallback)
        };

    internal static ApiErrorResponse<DeleteALogoError> Response { get; } = new(Create);
}
