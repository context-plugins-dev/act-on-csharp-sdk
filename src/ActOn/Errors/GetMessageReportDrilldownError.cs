using System;
using System.Diagnostics.CodeAnalysis;
using System.Threading.Tasks;
using ActOn.Core.ErrorResponse;
using ActOn.Core.Models;
using ActOn.Models;

namespace ActOn.Errors;

public sealed class GetMessageReportDrilldownError : ApiError
{
    private readonly Optional<Api1MessageReport400ErrorModel> _api1MessageReport400ErrorModelValue;

    private readonly Optional<Api1MessageReport404ErrorGetMessageReportDrilldown> _api1MessageReport404ErrorGetMessageReportDrilldownValue;

    private GetMessageReportDrilldownError(Optional<Api1MessageReport400ErrorModel> api1MessageReport400ErrorModelValue,
        Optional<Api1MessageReport404ErrorGetMessageReportDrilldown> api1MessageReport404ErrorGetMessageReportDrilldownValue,
        Optional<RawError> fallback) : base(fallback)
    {
        _api1MessageReport400ErrorModelValue = api1MessageReport400ErrorModelValue;
        _api1MessageReport404ErrorGetMessageReportDrilldownValue =
            api1MessageReport404ErrorGetMessageReportDrilldownValue;
    }

    private static GetMessageReportDrilldownError AsApi1MessageReport400ErrorModel(Api1MessageReport400ErrorModel value) =>
        new(Optional<Api1MessageReport400ErrorModel>.Some(value), default, default);

    private static GetMessageReportDrilldownError AsApi1MessageReport404ErrorGetMessageReportDrilldown(Api1MessageReport404ErrorGetMessageReportDrilldown value) =>
        new(default, Optional<Api1MessageReport404ErrorGetMessageReportDrilldown>.Some(value), default);

    private static GetMessageReportDrilldownError AsFallback(RawError value) =>
        new(default, default, Optional<RawError>.Some(value));

    public bool TryGetApi1MessageReport400ErrorModel([NotNullWhen(true)] out Api1MessageReport400ErrorModel? value) =>
        _api1MessageReport400ErrorModelValue.TryGetValue(out value);

    public bool TryGetApi1MessageReport404ErrorGetMessageReportDrilldown([NotNullWhen(true)] out Api1MessageReport404ErrorGetMessageReportDrilldown? value) =>
        _api1MessageReport404ErrorGetMessageReportDrilldownValue.TryGetValue(out value);

    public TResult Match<TResult>(Func<Api1MessageReport400ErrorModel, TResult> onApi1MessageReport400ErrorModel,
        Func<Api1MessageReport404ErrorGetMessageReportDrilldown, TResult> onApi1MessageReport404ErrorGetMessageReportDrilldown,
        Func<RawError, TResult> otherwise) =>
        this switch
        {
            _ when TryGetApi1MessageReport400ErrorModel(
                out var api1MessageReport400ErrorModelValue) => onApi1MessageReport400ErrorModel(
                api1MessageReport400ErrorModelValue),
            _ when TryGetApi1MessageReport404ErrorGetMessageReportDrilldown(
                out var api1MessageReport404ErrorGetMessageReportDrilldownValue) => onApi1MessageReport404ErrorGetMessageReportDrilldown(
                api1MessageReport404ErrorGetMessageReportDrilldownValue),
            _ when TryGetRawError(out var fallback) => otherwise(fallback),
            _ => throw new InvalidOperationException($"{nameof(GetMessageReportDrilldownError)} holds no value.")
        };

    public void Match(Action<Api1MessageReport400ErrorModel> onApi1MessageReport400ErrorModel,
        Action<Api1MessageReport404ErrorGetMessageReportDrilldown> onApi1MessageReport404ErrorGetMessageReportDrilldown,
        Action<RawError> otherwise)
    {
        if (TryGetApi1MessageReport400ErrorModel(
            out var api1MessageReport400ErrorModelValue)) onApi1MessageReport400ErrorModel(
            api1MessageReport400ErrorModelValue);
        else if (TryGetApi1MessageReport404ErrorGetMessageReportDrilldown(
            out var api1MessageReport404ErrorGetMessageReportDrilldownValue)) onApi1MessageReport404ErrorGetMessageReportDrilldown(
            api1MessageReport404ErrorGetMessageReportDrilldownValue);
        else if (TryGetRawError(out var fallback)) otherwise(fallback);
        else throw new InvalidOperationException($"{nameof(GetMessageReportDrilldownError)} holds no value.");
    }

    private static Task<GetMessageReportDrilldownError> Create(FailedResponse response) =>
        response.StatusCode switch
        {
            400 => response.Json<Api1MessageReport400ErrorModel>().As(AsApi1MessageReport400ErrorModel),
            404 => response.Json<Api1MessageReport404ErrorGetMessageReportDrilldown>().As(
                AsApi1MessageReport404ErrorGetMessageReportDrilldown),
            _ => response.RawBody().As(AsFallback)
        };

    internal static ApiErrorResponse<GetMessageReportDrilldownError> Response { get; } = new(Create);
}
