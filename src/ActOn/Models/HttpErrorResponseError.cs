using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using ActOn.Core.Extensions;
using ActOn.Core.Models;
using ActOn.Models.Enums;

namespace ActOn.Models;

public record HttpErrorResponseError
{
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("errorId")]
    public string? ErrorId { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("requestUri")]
    public string? RequestUri { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("errorMessage")]
    public string? ErrorMessage { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("errorList")]
    public IReadOnlyList<string>? ErrorList { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("status")]
    public Status? Status { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(HttpErrorResponseError? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return ErrorId.ValueEquals(other.ErrorId)
            && RequestUri.ValueEquals(other.RequestUri)
            && ErrorMessage.ValueEquals(other.ErrorMessage)
            && ErrorList.ValueEquals(other.ErrorList)
            && Status.ValueEquals(other.Status)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(ErrorId);
        hash.AddValue(RequestUri);
        hash.AddValue(ErrorMessage);
        hash.AddValue(ErrorList);
        hash.AddValue(Status);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
