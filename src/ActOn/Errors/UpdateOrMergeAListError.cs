using System;
using System.Diagnostics.CodeAnalysis;
using System.Threading.Tasks;
using ActOn.Core.ErrorResponse;
using ActOn.Core.Models;
using ActOn.Models.AnyOf;

namespace ActOn.Errors;

public sealed class UpdateOrMergeAListError : ApiError
{
    private readonly Optional<Api1ListResponseUpdateOrMergeAListOneOf> _api1ListResponseUpdateOrMergeAListOneOfValue;

    private UpdateOrMergeAListError(Optional<Api1ListResponseUpdateOrMergeAListOneOf> api1ListResponseUpdateOrMergeAListOneOfValue,
        Optional<RawError> fallback) : base(fallback)
    {
        _api1ListResponseUpdateOrMergeAListOneOfValue = api1ListResponseUpdateOrMergeAListOneOfValue;
    }

    private static UpdateOrMergeAListError AsApi1ListResponseUpdateOrMergeAListOneOf(Api1ListResponseUpdateOrMergeAListOneOf value) =>
        new(Optional<Api1ListResponseUpdateOrMergeAListOneOf>.Some(value), default);

    private static UpdateOrMergeAListError AsFallback(RawError value) => new(default, Optional<RawError>.Some(value));

    public bool TryGetApi1ListResponseUpdateOrMergeAListOneOf([NotNullWhen(true)] out Api1ListResponseUpdateOrMergeAListOneOf? value) =>
        _api1ListResponseUpdateOrMergeAListOneOfValue.TryGetValue(out value);

    public TResult Match<TResult>(Func<Api1ListResponseUpdateOrMergeAListOneOf, TResult> onApi1ListResponseUpdateOrMergeAListOneOf,
        Func<RawError, TResult> otherwise) =>
        this switch
        {
            _ when TryGetApi1ListResponseUpdateOrMergeAListOneOf(
                out var api1ListResponseUpdateOrMergeAListOneOfValue) => onApi1ListResponseUpdateOrMergeAListOneOf(
                api1ListResponseUpdateOrMergeAListOneOfValue),
            _ when TryGetRawError(out var fallback) => otherwise(fallback),
            _ => throw new InvalidOperationException($"{nameof(UpdateOrMergeAListError)} holds no value.")
        };

    public void Match(Action<Api1ListResponseUpdateOrMergeAListOneOf> onApi1ListResponseUpdateOrMergeAListOneOf,
        Action<RawError> otherwise)
    {
        if (TryGetApi1ListResponseUpdateOrMergeAListOneOf(
            out var api1ListResponseUpdateOrMergeAListOneOfValue)) onApi1ListResponseUpdateOrMergeAListOneOf(
            api1ListResponseUpdateOrMergeAListOneOfValue);
        else if (TryGetRawError(out var fallback)) otherwise(fallback);
        else throw new InvalidOperationException($"{nameof(UpdateOrMergeAListError)} holds no value.");
    }

    private static Task<UpdateOrMergeAListError> Create(FailedResponse response) =>
        response.StatusCode switch
        {
            400 => response.Json<Api1ListResponseUpdateOrMergeAListOneOf>().As(
                AsApi1ListResponseUpdateOrMergeAListOneOf),
            _ => response.RawBody().As(AsFallback)
        };

    internal static ApiErrorResponse<UpdateOrMergeAListError> Response { get; } = new(Create);
}
