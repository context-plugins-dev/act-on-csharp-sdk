using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using ActOn.Core.Extensions;
using ActOn.Core.Models;

namespace ActOn.Models;

public record Api1ListRecordResponseDeleteRecordsFromAListWithFailedListAsFailedListList
{
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("success_count")]
    public int? SuccessCount { get; init; } = 0;

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("fail_count")]
    public int? FailCount { get; init; } = 0;

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("failedList")]
    public IReadOnlyList<FailedList>? FailedList { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(Api1ListRecordResponseDeleteRecordsFromAListWithFailedListAsFailedListList? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return SuccessCount.ValueEquals(other.SuccessCount)
            && FailCount.ValueEquals(other.FailCount)
            && FailedList.ValueEquals(other.FailedList)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(SuccessCount);
        hash.AddValue(FailCount);
        hash.AddValue(FailedList);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
