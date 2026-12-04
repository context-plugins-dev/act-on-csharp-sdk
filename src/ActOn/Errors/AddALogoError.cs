using System;
using System.Diagnostics.CodeAnalysis;
using System.Threading.Tasks;
using ActOn.Core.ErrorResponse;
using ActOn.Core.Models;
using ActOn.Models;

namespace ActOn.Errors;

public sealed class AddALogoError : ApiError
{
    private readonly Optional<Api1Logo400ErrorModel> _api1Logo400ErrorModelValue;

    private readonly Optional<Api1Logo422ErrorAddALogo> _api1Logo422ErrorAddALogoValue;

    private AddALogoError(Optional<Api1Logo400ErrorModel> api1Logo400ErrorModelValue,
        Optional<Api1Logo422ErrorAddALogo> api1Logo422ErrorAddALogoValue,
        Optional<RawError> fallback) : base(fallback)
    {
        _api1Logo400ErrorModelValue = api1Logo400ErrorModelValue;
        _api1Logo422ErrorAddALogoValue = api1Logo422ErrorAddALogoValue;
    }

    private static AddALogoError AsApi1Logo400ErrorModel(Api1Logo400ErrorModel value) =>
        new(Optional<Api1Logo400ErrorModel>.Some(value), default, default);

    private static AddALogoError AsApi1Logo422ErrorAddALogo(Api1Logo422ErrorAddALogo value) =>
        new(default, Optional<Api1Logo422ErrorAddALogo>.Some(value), default);

    private static AddALogoError AsFallback(RawError value) => new(default, default, Optional<RawError>.Some(value));

    public bool TryGetApi1Logo400ErrorModel([NotNullWhen(true)] out Api1Logo400ErrorModel? value) =>
        _api1Logo400ErrorModelValue.TryGetValue(out value);

    public bool TryGetApi1Logo422ErrorAddALogo([NotNullWhen(true)] out Api1Logo422ErrorAddALogo? value) =>
        _api1Logo422ErrorAddALogoValue.TryGetValue(out value);

    public TResult Match<TResult>(Func<Api1Logo400ErrorModel, TResult> onApi1Logo400ErrorModel,
        Func<Api1Logo422ErrorAddALogo, TResult> onApi1Logo422ErrorAddALogo,
        Func<RawError, TResult> otherwise) =>
        this switch
        {
            _ when TryGetApi1Logo400ErrorModel(out var api1Logo400ErrorModelValue) => onApi1Logo400ErrorModel(
                api1Logo400ErrorModelValue),
            _ when TryGetApi1Logo422ErrorAddALogo(out var api1Logo422ErrorAddALogoValue) => onApi1Logo422ErrorAddALogo(
                api1Logo422ErrorAddALogoValue),
            _ when TryGetRawError(out var fallback) => otherwise(fallback),
            _ => throw new InvalidOperationException($"{nameof(AddALogoError)} holds no value.")
        };

    public void Match(Action<Api1Logo400ErrorModel> onApi1Logo400ErrorModel,
        Action<Api1Logo422ErrorAddALogo> onApi1Logo422ErrorAddALogo,
        Action<RawError> otherwise)
    {
        if (TryGetApi1Logo400ErrorModel(out var api1Logo400ErrorModelValue)) onApi1Logo400ErrorModel(
            api1Logo400ErrorModelValue);
        else if (TryGetApi1Logo422ErrorAddALogo(out var api1Logo422ErrorAddALogoValue)) onApi1Logo422ErrorAddALogo(
            api1Logo422ErrorAddALogoValue);
        else if (TryGetRawError(out var fallback)) otherwise(fallback);
        else throw new InvalidOperationException($"{nameof(AddALogoError)} holds no value.");
    }

    private static Task<AddALogoError> Create(FailedResponse response) =>
        response.StatusCode switch
        {
            400 => response.Json<Api1Logo400ErrorModel>().As(AsApi1Logo400ErrorModel),
            422 => response.Json<Api1Logo422ErrorAddALogo>().As(AsApi1Logo422ErrorAddALogo),
            _ => response.RawBody().As(AsFallback)
        };

    internal static ApiErrorResponse<AddALogoError> Response { get; } = new(Create);
}
