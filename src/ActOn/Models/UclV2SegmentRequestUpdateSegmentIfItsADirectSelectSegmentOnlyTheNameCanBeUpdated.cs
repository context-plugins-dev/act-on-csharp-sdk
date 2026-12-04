using System;
using System.Collections.Generic;
using System.Text.Json;
using System.Text.Json.Serialization;
using ActOn.Core.Extensions;
using ActOn.Core.Models;

namespace ActOn.Models;

public record UclV2SegmentRequestUpdateSegmentIfItsADirectSelectSegmentOnlyTheNameCanBeUpdated
{
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("filter")]
    public IReadOnlyDictionary<string, JsonElement>? Filter
    {
        get;
        init => field = value?.ToOrdinalDictionary();
    }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("id")]
    public string? Id { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("name")]
    public string? Name { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("parentId")]
    public string? ParentId { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("type")]
    public string? Type { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(UclV2SegmentRequestUpdateSegmentIfItsADirectSelectSegmentOnlyTheNameCanBeUpdated? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return Filter.ValueEquals(other.Filter)
            && Id.ValueEquals(other.Id)
            && Name.ValueEquals(other.Name)
            && ParentId.ValueEquals(other.ParentId)
            && Type.ValueEquals(other.Type)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(Filter);
        hash.AddValue(Id);
        hash.AddValue(Name);
        hash.AddValue(ParentId);
        hash.AddValue(Type);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
