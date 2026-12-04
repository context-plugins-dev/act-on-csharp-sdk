using System;
using System.Diagnostics.CodeAnalysis;
using System.Threading.Tasks;
using ActOn.Core.ErrorResponse;
using ActOn.Core.Models;
using ActOn.Models;

namespace ActOn.Errors;

public sealed class AddAMediaLinkError : ApiError
{
    private readonly Optional<Api1Medialink400ErrorAddAMediaLink> _api1Medialink400ErrorAddAMediaLinkValue;

    private AddAMediaLinkError(Optional<Api1Medialink400ErrorAddAMediaLink> api1Medialink400ErrorAddAMediaLinkValue,
        Optional<RawError> fallback) : base(fallback)
    {
        _api1Medialink400ErrorAddAMediaLinkValue = api1Medialink400ErrorAddAMediaLinkValue;
    }

    private static AddAMediaLinkError AsApi1Medialink400ErrorAddAMediaLink(Api1Medialink400ErrorAddAMediaLink value) =>
        new(Optional<Api1Medialink400ErrorAddAMediaLink>.Some(value), default);

    private static AddAMediaLinkError AsFallback(RawError value) => new(default, Optional<RawError>.Some(value));

    public bool TryGetApi1Medialink400ErrorAddAMediaLink([NotNullWhen(true)] out Api1Medialink400ErrorAddAMediaLink? value) =>
        _api1Medialink400ErrorAddAMediaLinkValue.TryGetValue(out value);

    public TResult Match<TResult>(Func<Api1Medialink400ErrorAddAMediaLink, TResult> onApi1Medialink400ErrorAddAMediaLink,
        Func<RawError, TResult> otherwise) =>
        this switch
        {
            _ when TryGetApi1Medialink400ErrorAddAMediaLink(
                out var api1Medialink400ErrorAddAMediaLinkValue) => onApi1Medialink400ErrorAddAMediaLink(
                api1Medialink400ErrorAddAMediaLinkValue),
            _ when TryGetRawError(out var fallback) => otherwise(fallback),
            _ => throw new InvalidOperationException($"{nameof(AddAMediaLinkError)} holds no value.")
        };

    public void Match(Action<Api1Medialink400ErrorAddAMediaLink> onApi1Medialink400ErrorAddAMediaLink,
        Action<RawError> otherwise)
    {
        if (TryGetApi1Medialink400ErrorAddAMediaLink(
            out var api1Medialink400ErrorAddAMediaLinkValue)) onApi1Medialink400ErrorAddAMediaLink(
            api1Medialink400ErrorAddAMediaLinkValue);
        else if (TryGetRawError(out var fallback)) otherwise(fallback);
        else throw new InvalidOperationException($"{nameof(AddAMediaLinkError)} holds no value.");
    }

    private static Task<AddAMediaLinkError> Create(FailedResponse response) =>
        response.StatusCode switch
        {
            400 => response.Json<Api1Medialink400ErrorAddAMediaLink>().As(AsApi1Medialink400ErrorAddAMediaLink),
            _ => response.RawBody().As(AsFallback)
        };

    internal static ApiErrorResponse<AddAMediaLinkError> Response { get; } = new(Create);
}
