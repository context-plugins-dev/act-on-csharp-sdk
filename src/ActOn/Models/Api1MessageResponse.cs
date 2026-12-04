using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using ActOn.Core.Extensions;
using ActOn.Core.Models;

namespace ActOn.Models;

public record Api1MessageResponse
{
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("count")]
    public int? Count { get; init; } = 0;

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("totalCount")]
    public int? TotalCount { get; init; } = 0;

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("offset")]
    public int? Offset { get; init; } = 0;

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("msgresult")]
    public IReadOnlyList<Msgresult>? Msgresult { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("id")]
    public int? Id { get; init; } = 0;

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(Api1MessageResponse? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return Count.ValueEquals(other.Count)
            && TotalCount.ValueEquals(other.TotalCount)
            && Offset.ValueEquals(other.Offset)
            && Msgresult.ValueEquals(other.Msgresult)
            && Id.ValueEquals(other.Id)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(Count);
        hash.AddValue(TotalCount);
        hash.AddValue(Offset);
        hash.AddValue(Msgresult);
        hash.AddValue(Id);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
