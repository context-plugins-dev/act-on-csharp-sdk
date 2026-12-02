using System;
using System.Diagnostics.CodeAnalysis;
using System.Threading.Tasks;
using ActOn.Core.ErrorResponse;
using ActOn.Core.Models;

namespace ActOn.Errors;

public sealed class GetContactFromListBasedOnCookieIdOrEMailError : ApiError
{
    private readonly Optional<object> _anonymousObjectValue;

    private GetContactFromListBasedOnCookieIdOrEMailError(Optional<object> anonymousObjectValue,
        Optional<RawError> fallback) : base(fallback)
    {
        _anonymousObjectValue = anonymousObjectValue;
    }

    private static GetContactFromListBasedOnCookieIdOrEMailError AsAnonymousObject(object value) =>
        new(Optional<object>.Some(value), default);

    private static GetContactFromListBasedOnCookieIdOrEMailError AsFallback(RawError value) =>
        new(default, Optional<RawError>.Some(value));

    public bool TryGetAnonymousObject([NotNullWhen(true)] out object? value) =>
        _anonymousObjectValue.TryGetValue(out value);

    public TResult Match<TResult>(Func<object, TResult> onAnonymousObject, Func<RawError, TResult> otherwise) =>
        this switch
        {
            _ when TryGetAnonymousObject(out var anonymousObjectValue) => onAnonymousObject(anonymousObjectValue),
            _ when TryGetRawError(out var fallback) => otherwise(fallback),
            _ => throw new InvalidOperationException(
                $"{nameof(GetContactFromListBasedOnCookieIdOrEMailError)} holds no value.")
        };

    public void Match(Action<object> onAnonymousObject, Action<RawError> otherwise)
    {
        if (TryGetAnonymousObject(out var anonymousObjectValue)) onAnonymousObject(anonymousObjectValue);
        else if (TryGetRawError(out var fallback)) otherwise(fallback);
        else throw new InvalidOperationException(
            $"{nameof(GetContactFromListBasedOnCookieIdOrEMailError)} holds no value.");
    }

    private static Task<GetContactFromListBasedOnCookieIdOrEMailError> Create(FailedResponse response) =>
        response.StatusCode switch
        {
            400 => response.Json<object>().As(AsAnonymousObject),
            _ => response.RawBody().As(AsFallback)
        };

    internal static ApiErrorResponse<GetContactFromListBasedOnCookieIdOrEMailError> Response { get; } = new(Create);
}
