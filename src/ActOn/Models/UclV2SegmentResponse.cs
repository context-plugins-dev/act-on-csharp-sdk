using System;
using System.Text.Json;
using System.Text.Json.Serialization;
using ActOn.Core.Extensions;
using ActOn.Core.Models;

namespace ActOn.Models;

public record UclV2SegmentResponse
{
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("source")]
    public SourceUclV2SegmentResponse? Source { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("errorMessage")]
    public JsonElement? ErrorMessage { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("statusCode")]
    public int? StatusCode { get; init; } = 0;

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("objectId")]
    public JsonElement? ObjectId { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("isSuccess")]
    public bool? IsSuccess { get; init; } = true;

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(UclV2SegmentResponse? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return Source.ValueEquals(other.Source)
            && ErrorMessage.ValueEquals(other.ErrorMessage)
            && StatusCode.ValueEquals(other.StatusCode)
            && ObjectId.ValueEquals(other.ObjectId)
            && IsSuccess.ValueEquals(other.IsSuccess)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(Source);
        hash.AddValue(ErrorMessage);
        hash.AddValue(StatusCode);
        hash.AddValue(ObjectId);
        hash.AddValue(IsSuccess);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
