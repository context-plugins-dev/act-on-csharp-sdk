using System;
using System.Diagnostics.CodeAnalysis;
using System.Threading.Tasks;
using ActOn.Core.ErrorResponse;
using ActOn.Core.Models;
using ActOn.Models;

namespace ActOn.Errors;

public sealed class GetMessageReportError : ApiError
{
    private readonly Optional<Api1MessageReport400ErrorModel> _api1MessageReport400ErrorModelValue;

    private GetMessageReportError(Optional<Api1MessageReport400ErrorModel> api1MessageReport400ErrorModelValue,
        Optional<RawError> fallback) : base(fallback)
    {
        _api1MessageReport400ErrorModelValue = api1MessageReport400ErrorModelValue;
    }

    private static GetMessageReportError AsApi1MessageReport400ErrorModel(Api1MessageReport400ErrorModel value) =>
        new(Optional<Api1MessageReport400ErrorModel>.Some(value), default);

    private static GetMessageReportError AsFallback(RawError value) => new(default, Optional<RawError>.Some(value));

    public bool TryGetApi1MessageReport400ErrorModel([NotNullWhen(true)] out Api1MessageReport400ErrorModel? value) =>
        _api1MessageReport400ErrorModelValue.TryGetValue(out value);

    public TResult Match<TResult>(Func<Api1MessageReport400ErrorModel, TResult> onApi1MessageReport400ErrorModel,
        Func<RawError, TResult> otherwise) =>
        this switch
        {
            _ when TryGetApi1MessageReport400ErrorModel(
                out var api1MessageReport400ErrorModelValue) => onApi1MessageReport400ErrorModel(
                api1MessageReport400ErrorModelValue),
            _ when TryGetRawError(out var fallback) => otherwise(fallback),
            _ => throw new InvalidOperationException($"{nameof(GetMessageReportError)} holds no value.")
        };

    public void Match(Action<Api1MessageReport400ErrorModel> onApi1MessageReport400ErrorModel,
        Action<RawError> otherwise)
    {
        if (TryGetApi1MessageReport400ErrorModel(
            out var api1MessageReport400ErrorModelValue)) onApi1MessageReport400ErrorModel(
            api1MessageReport400ErrorModelValue);
        else if (TryGetRawError(out var fallback)) otherwise(fallback);
        else throw new InvalidOperationException($"{nameof(GetMessageReportError)} holds no value.");
    }

    private static Task<GetMessageReportError> Create(FailedResponse response) =>
        response.StatusCode switch
        {
            400 => response.Json<Api1MessageReport400ErrorModel>().As(AsApi1MessageReport400ErrorModel),
            _ => response.RawBody().As(AsFallback)
        };

    internal static ApiErrorResponse<GetMessageReportError> Response { get; } = new(Create);
}
