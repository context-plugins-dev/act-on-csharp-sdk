using System;
using System.Diagnostics.CodeAnalysis;
using System.Threading.Tasks;
using ActOn.Core.ErrorResponse;
using ActOn.Core.Models;
using ActOn.Models;

namespace ActOn.Errors;

public sealed class UpdateAContactByRecordIdError : ApiError
{
    private readonly Optional<Api1ListRecord400Error1> _api1ListRecord400Error1Value;

    private UpdateAContactByRecordIdError(Optional<Api1ListRecord400Error1> api1ListRecord400Error1Value,
        Optional<RawError> fallback) : base(fallback)
    {
        _api1ListRecord400Error1Value = api1ListRecord400Error1Value;
    }

    private static UpdateAContactByRecordIdError AsApi1ListRecord400Error1(Api1ListRecord400Error1 value) =>
        new(Optional<Api1ListRecord400Error1>.Some(value), default);

    private static UpdateAContactByRecordIdError AsFallback(RawError value) =>
        new(default, Optional<RawError>.Some(value));

    public bool TryGetApi1ListRecord400Error1([NotNullWhen(true)] out Api1ListRecord400Error1? value) =>
        _api1ListRecord400Error1Value.TryGetValue(out value);

    public TResult Match<TResult>(Func<Api1ListRecord400Error1, TResult> onApi1ListRecord400Error1,
        Func<RawError, TResult> otherwise) =>
        this switch
        {
            _ when TryGetApi1ListRecord400Error1(out var api1ListRecord400Error1Value) => onApi1ListRecord400Error1(
                api1ListRecord400Error1Value),
            _ when TryGetRawError(out var fallback) => otherwise(fallback),
            _ => throw new InvalidOperationException($"{nameof(UpdateAContactByRecordIdError)} holds no value.")
        };

    public void Match(Action<Api1ListRecord400Error1> onApi1ListRecord400Error1, Action<RawError> otherwise)
    {
        if (TryGetApi1ListRecord400Error1(out var api1ListRecord400Error1Value)) onApi1ListRecord400Error1(
            api1ListRecord400Error1Value);
        else if (TryGetRawError(out var fallback)) otherwise(fallback);
        else throw new InvalidOperationException($"{nameof(UpdateAContactByRecordIdError)} holds no value.");
    }

    private static Task<UpdateAContactByRecordIdError> Create(FailedResponse response) =>
        response.StatusCode switch
        {
            400 => response.Json<Api1ListRecord400Error1>().As(AsApi1ListRecord400Error1),
            _ => response.RawBody().As(AsFallback)
        };

    internal static ApiErrorResponse<UpdateAContactByRecordIdError> Response { get; } = new(Create);
}
