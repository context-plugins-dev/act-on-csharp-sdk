using System;
using System.Diagnostics.CodeAnalysis;
using System.Text.Json;
using System.Threading.Tasks;
using ActOn.Core.ErrorResponse;
using ActOn.Core.Models;

namespace ActOn.Errors;

public sealed class DeleteFieldError : ApiError
{
    private readonly Optional<object> _anonymousObjectValue;

    private readonly Optional<JsonElement> _jsonElementValue;

    private DeleteFieldError(Optional<object> anonymousObjectValue,
        Optional<JsonElement> jsonElementValue,
        Optional<RawError> fallback) : base(fallback)
    {
        _anonymousObjectValue = anonymousObjectValue;
        _jsonElementValue = jsonElementValue;
    }

    private static DeleteFieldError AsAnonymousObject(object value) =>
        new(Optional<object>.Some(value), default, default);

    private static DeleteFieldError AsJsonElement(JsonElement value) =>
        new(default, Optional<JsonElement>.Some(value), default);

    private static DeleteFieldError AsFallback(RawError value) => new(default, default, Optional<RawError>.Some(value));

    public bool TryGetAnonymousObject([NotNullWhen(true)] out object? value) =>
        _anonymousObjectValue.TryGetValue(out value);

    public bool TryGetJsonElement(out JsonElement value) => _jsonElementValue.TryGetValue(out value);

    public TResult Match<TResult>(Func<object, TResult> onAnonymousObject,
        Func<JsonElement, TResult> onJsonElement,
        Func<RawError, TResult> otherwise) =>
        this switch
        {
            _ when TryGetAnonymousObject(out var anonymousObjectValue) => onAnonymousObject(anonymousObjectValue),
            _ when TryGetJsonElement(out var jsonElementValue) => onJsonElement(jsonElementValue),
            _ when TryGetRawError(out var fallback) => otherwise(fallback),
            _ => throw new InvalidOperationException($"{nameof(DeleteFieldError)} holds no value.")
        };

    public void Match(Action<object> onAnonymousObject, Action<JsonElement> onJsonElement, Action<RawError> otherwise)
    {
        if (TryGetAnonymousObject(out var anonymousObjectValue)) onAnonymousObject(anonymousObjectValue);
        else if (TryGetJsonElement(out var jsonElementValue)) onJsonElement(jsonElementValue);
        else if (TryGetRawError(out var fallback)) otherwise(fallback);
        else throw new InvalidOperationException($"{nameof(DeleteFieldError)} holds no value.");
    }

    private static Task<DeleteFieldError> Create(FailedResponse response) =>
        response.StatusCode switch
        {
            400 => response.Json<object>().As(AsAnonymousObject),
            415 or 500 => response.Json<JsonElement>().As(AsJsonElement),
            _ => response.RawBody().As(AsFallback)
        };

    internal static ApiErrorResponse<DeleteFieldError> Response { get; } = new(Create);
}
