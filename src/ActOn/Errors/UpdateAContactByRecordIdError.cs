using System;
using System.Diagnostics.CodeAnalysis;
using System.Threading.Tasks;
using ActOn.Core.ErrorResponse;
using ActOn.Core.Models;
using ActOn.Models;

namespace ActOn.Errors;

public sealed class UpdateAContactByRecordIdError : ApiError
{
    private readonly Optional<Api1ListRecord400ErrorModel> _api1ListRecord400ErrorModelValue;

    private UpdateAContactByRecordIdError(Optional<Api1ListRecord400ErrorModel> api1ListRecord400ErrorModelValue,
        Optional<RawError> fallback) : base(fallback)
    {
        _api1ListRecord400ErrorModelValue = api1ListRecord400ErrorModelValue;
    }

    private static UpdateAContactByRecordIdError AsApi1ListRecord400ErrorModel(Api1ListRecord400ErrorModel value) =>
        new(Optional<Api1ListRecord400ErrorModel>.Some(value), default);

    private static UpdateAContactByRecordIdError AsFallback(RawError value) =>
        new(default, Optional<RawError>.Some(value));

    public bool TryGetApi1ListRecord400ErrorModel([NotNullWhen(true)] out Api1ListRecord400ErrorModel? value) =>
        _api1ListRecord400ErrorModelValue.TryGetValue(out value);

    public TResult Match<TResult>(Func<Api1ListRecord400ErrorModel, TResult> onApi1ListRecord400ErrorModel,
        Func<RawError, TResult> otherwise) =>
        this switch
        {
            _ when TryGetApi1ListRecord400ErrorModel(
                out var api1ListRecord400ErrorModelValue) => onApi1ListRecord400ErrorModel(
                api1ListRecord400ErrorModelValue),
            _ when TryGetRawError(out var fallback) => otherwise(fallback),
            _ => throw new InvalidOperationException($"{nameof(UpdateAContactByRecordIdError)} holds no value.")
        };

    public void Match(Action<Api1ListRecord400ErrorModel> onApi1ListRecord400ErrorModel, Action<RawError> otherwise)
    {
        if (TryGetApi1ListRecord400ErrorModel(out var api1ListRecord400ErrorModelValue)) onApi1ListRecord400ErrorModel(
            api1ListRecord400ErrorModelValue);
        else if (TryGetRawError(out var fallback)) otherwise(fallback);
        else throw new InvalidOperationException($"{nameof(UpdateAContactByRecordIdError)} holds no value.");
    }

    private static Task<UpdateAContactByRecordIdError> Create(FailedResponse response) =>
        response.StatusCode switch
        {
            400 => response.Json<Api1ListRecord400ErrorModel>().As(AsApi1ListRecord400ErrorModel),
            _ => response.RawBody().As(AsFallback)
        };

    internal static ApiErrorResponse<UpdateAContactByRecordIdError> Response { get; } = new(Create);
}
