using System;
using System.Collections.Generic;
using System.Text.Json;
using System.Text.Json.Serialization;
using ActOn.Core.Extensions;
using ActOn.Core.Models;

namespace ActOn.Models;

public record DataUclV2ImportDefinitionResponse
{
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("accountId")]
    public string? AccountId { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("importDefinitionId")]
    public int? ImportDefinitionId { get; init; } = 0;

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("importDefinitionName")]
    public string? ImportDefinitionName { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("mergeStrategy")]
    public string? MergeStrategy { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("objectType")]
    public string? ObjectType { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("mappings")]
    public IReadOnlyList<MappingData>? Mappings { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("importSegmentIds")]
    public JsonElement? ImportSegmentIds { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("delimiter")]
    public string? Delimiter { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("quote")]
    public string? Quote { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(DataUclV2ImportDefinitionResponse? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return AccountId.ValueEquals(other.AccountId)
            && ImportDefinitionId.ValueEquals(other.ImportDefinitionId)
            && ImportDefinitionName.ValueEquals(other.ImportDefinitionName)
            && MergeStrategy.ValueEquals(other.MergeStrategy)
            && ObjectType.ValueEquals(other.ObjectType)
            && Mappings.ValueEquals(other.Mappings)
            && ImportSegmentIds.ValueEquals(other.ImportSegmentIds)
            && Delimiter.ValueEquals(other.Delimiter)
            && Quote.ValueEquals(other.Quote)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(AccountId);
        hash.AddValue(ImportDefinitionId);
        hash.AddValue(ImportDefinitionName);
        hash.AddValue(MergeStrategy);
        hash.AddValue(ObjectType);
        hash.AddValue(Mappings);
        hash.AddValue(ImportSegmentIds);
        hash.AddValue(Delimiter);
        hash.AddValue(Quote);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
