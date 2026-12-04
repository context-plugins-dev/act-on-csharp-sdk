using System;
using System.Diagnostics.CodeAnalysis;
using System.Threading.Tasks;
using ActOn.Core.ErrorResponse;
using ActOn.Core.Models;
using ActOn.Models;

namespace ActOn.Errors;

public sealed class UpdateALogoError : ApiError
{
    private readonly Optional<Api1Logo400ErrorModel> _api1Logo400ErrorModelValue;

    private UpdateALogoError(Optional<Api1Logo400ErrorModel> api1Logo400ErrorModelValue,
        Optional<RawError> fallback) : base(fallback)
    {
        _api1Logo400ErrorModelValue = api1Logo400ErrorModelValue;
    }

    private static UpdateALogoError AsApi1Logo400ErrorModel(Api1Logo400ErrorModel value) =>
        new(Optional<Api1Logo400ErrorModel>.Some(value), default);

    private static UpdateALogoError AsFallback(RawError value) => new(default, Optional<RawError>.Some(value));

    public bool TryGetApi1Logo400ErrorModel([NotNullWhen(true)] out Api1Logo400ErrorModel? value) =>
        _api1Logo400ErrorModelValue.TryGetValue(out value);

    public TResult Match<TResult>(Func<Api1Logo400ErrorModel, TResult> onApi1Logo400ErrorModel,
        Func<RawError, TResult> otherwise) =>
        this switch
        {
            _ when TryGetApi1Logo400ErrorModel(out var api1Logo400ErrorModelValue) => onApi1Logo400ErrorModel(
                api1Logo400ErrorModelValue),
            _ when TryGetRawError(out var fallback) => otherwise(fallback),
            _ => throw new InvalidOperationException($"{nameof(UpdateALogoError)} holds no value.")
        };

    public void Match(Action<Api1Logo400ErrorModel> onApi1Logo400ErrorModel, Action<RawError> otherwise)
    {
        if (TryGetApi1Logo400ErrorModel(out var api1Logo400ErrorModelValue)) onApi1Logo400ErrorModel(
            api1Logo400ErrorModelValue);
        else if (TryGetRawError(out var fallback)) otherwise(fallback);
        else throw new InvalidOperationException($"{nameof(UpdateALogoError)} holds no value.");
    }

    private static Task<UpdateALogoError> Create(FailedResponse response) =>
        response.StatusCode switch
        {
            400 => response.Json<Api1Logo400ErrorModel>().As(AsApi1Logo400ErrorModel),
            _ => response.RawBody().As(AsFallback)
        };

    internal static ApiErrorResponse<UpdateALogoError> Response { get; } = new(Create);
}
