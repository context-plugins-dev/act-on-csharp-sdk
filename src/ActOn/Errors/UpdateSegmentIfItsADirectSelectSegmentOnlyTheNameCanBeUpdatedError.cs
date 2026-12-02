using System;
using System.Diagnostics.CodeAnalysis;
using System.Text.Json;
using System.Threading.Tasks;
using ActOn.Core.ErrorResponse;
using ActOn.Core.Models;

namespace ActOn.Errors;

public sealed class UpdateSegmentIfItsADirectSelectSegmentOnlyTheNameCanBeUpdatedError : ApiError
{
    private readonly Optional<object> _anonymousObjectValue;

    private readonly Optional<JsonElement> _jsonElementValue;

    private UpdateSegmentIfItsADirectSelectSegmentOnlyTheNameCanBeUpdatedError(Optional<object> anonymousObjectValue,
        Optional<JsonElement> jsonElementValue,
        Optional<RawError> fallback) : base(fallback)
    {
        _anonymousObjectValue = anonymousObjectValue;
        _jsonElementValue = jsonElementValue;
    }

    private static UpdateSegmentIfItsADirectSelectSegmentOnlyTheNameCanBeUpdatedError AsAnonymousObject(object value) =>
        new(Optional<object>.Some(value), default, default);

    private static UpdateSegmentIfItsADirectSelectSegmentOnlyTheNameCanBeUpdatedError AsJsonElement(JsonElement value) =>
        new(default, Optional<JsonElement>.Some(value), default);

    private static UpdateSegmentIfItsADirectSelectSegmentOnlyTheNameCanBeUpdatedError AsFallback(RawError value) =>
        new(default, default, Optional<RawError>.Some(value));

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
            _ => throw new InvalidOperationException(
                $"{nameof(UpdateSegmentIfItsADirectSelectSegmentOnlyTheNameCanBeUpdatedError)} holds no value.")
        };

    public void Match(Action<object> onAnonymousObject, Action<JsonElement> onJsonElement, Action<RawError> otherwise)
    {
        if (TryGetAnonymousObject(out var anonymousObjectValue)) onAnonymousObject(anonymousObjectValue);
        else if (TryGetJsonElement(out var jsonElementValue)) onJsonElement(jsonElementValue);
        else if (TryGetRawError(out var fallback)) otherwise(fallback);
        else throw new InvalidOperationException(
            $"{nameof(UpdateSegmentIfItsADirectSelectSegmentOnlyTheNameCanBeUpdatedError)} holds no value.");
    }

    private static Task<UpdateSegmentIfItsADirectSelectSegmentOnlyTheNameCanBeUpdatedError> Create(FailedResponse response) =>
        response.StatusCode switch
        {
            400 => response.Json<object>().As(AsAnonymousObject),
            403 or 404 or 415 => response.Json<JsonElement>().As(AsJsonElement),
            _ => response.RawBody().As(AsFallback)
        };

    internal static ApiErrorResponse<UpdateSegmentIfItsADirectSelectSegmentOnlyTheNameCanBeUpdatedError> Response { get; } = new(
        Create);
}
