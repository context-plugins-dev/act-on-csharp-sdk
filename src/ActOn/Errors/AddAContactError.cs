using System;
using System.Text.Json;
using System.Threading.Tasks;
using ActOn.Core.ErrorResponse;
using ActOn.Core.Models;

namespace ActOn.Errors;

public sealed class AddAContactError : ApiError
{
    private readonly Optional<JsonElement> _jsonElementValue;

    private AddAContactError(Optional<JsonElement> jsonElementValue, Optional<RawError> fallback) : base(fallback)
    {
        _jsonElementValue = jsonElementValue;
    }

    private static AddAContactError AsJsonElement(JsonElement value) => new(Optional<JsonElement>.Some(value), default);

    private static AddAContactError AsFallback(RawError value) => new(default, Optional<RawError>.Some(value));

    public bool TryGetJsonElement(out JsonElement value) => _jsonElementValue.TryGetValue(out value);

    public TResult Match<TResult>(Func<JsonElement, TResult> onJsonElement, Func<RawError, TResult> otherwise) =>
        this switch
        {
            _ when TryGetJsonElement(out var jsonElementValue) => onJsonElement(jsonElementValue),
            _ when TryGetRawError(out var fallback) => otherwise(fallback),
            _ => throw new InvalidOperationException($"{nameof(AddAContactError)} holds no value.")
        };

    public void Match(Action<JsonElement> onJsonElement, Action<RawError> otherwise)
    {
        if (TryGetJsonElement(out var jsonElementValue)) onJsonElement(jsonElementValue);
        else if (TryGetRawError(out var fallback)) otherwise(fallback);
        else throw new InvalidOperationException($"{nameof(AddAContactError)} holds no value.");
    }

    private static Task<AddAContactError> Create(FailedResponse response) =>
        response.StatusCode switch
        {
            400 => response.Json<JsonElement>().As(AsJsonElement),
            _ => response.RawBody().As(AsFallback)
        };

    internal static ApiErrorResponse<AddAContactError> Response { get; } = new(Create);
}
