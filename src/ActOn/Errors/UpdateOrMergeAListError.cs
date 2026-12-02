using System;
using System.Diagnostics.CodeAnalysis;
using System.Threading.Tasks;
using ActOn.Core.ErrorResponse;
using ActOn.Core.Models;
using ActOn.Models.AnyOf;

namespace ActOn.Errors;

public sealed class UpdateOrMergeAListError : ApiError
{
    private readonly Optional<Api1ListResponse2> _api1ListResponse2Value;

    private UpdateOrMergeAListError(Optional<Api1ListResponse2> api1ListResponse2Value,
        Optional<RawError> fallback) : base(fallback)
    {
        _api1ListResponse2Value = api1ListResponse2Value;
    }

    private static UpdateOrMergeAListError AsApi1ListResponse2(Api1ListResponse2 value) =>
        new(Optional<Api1ListResponse2>.Some(value), default);

    private static UpdateOrMergeAListError AsFallback(RawError value) => new(default, Optional<RawError>.Some(value));

    public bool TryGetApi1ListResponse2([NotNullWhen(true)] out Api1ListResponse2? value) =>
        _api1ListResponse2Value.TryGetValue(out value);

    public TResult Match<TResult>(Func<Api1ListResponse2, TResult> onApi1ListResponse2,
        Func<RawError, TResult> otherwise) =>
        this switch
        {
            _ when TryGetApi1ListResponse2(out var api1ListResponse2Value) => onApi1ListResponse2(
                api1ListResponse2Value),
            _ when TryGetRawError(out var fallback) => otherwise(fallback),
            _ => throw new InvalidOperationException($"{nameof(UpdateOrMergeAListError)} holds no value.")
        };

    public void Match(Action<Api1ListResponse2> onApi1ListResponse2, Action<RawError> otherwise)
    {
        if (TryGetApi1ListResponse2(out var api1ListResponse2Value)) onApi1ListResponse2(api1ListResponse2Value);
        else if (TryGetRawError(out var fallback)) otherwise(fallback);
        else throw new InvalidOperationException($"{nameof(UpdateOrMergeAListError)} holds no value.");
    }

    private static Task<UpdateOrMergeAListError> Create(FailedResponse response) =>
        response.StatusCode switch
        {
            400 => response.Json<Api1ListResponse2>().As(AsApi1ListResponse2),
            _ => response.RawBody().As(AsFallback)
        };

    internal static ApiErrorResponse<UpdateOrMergeAListError> Response { get; } = new(Create);
}
