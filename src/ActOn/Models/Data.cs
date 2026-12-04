using System;
using System.Text.Json;
using System.Text.Json.Serialization;
using ActOn.Core.Extensions;
using ActOn.Core.Models;

namespace ActOn.Models;

public record Data
{
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("accountId")]
    public string? AccountId { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("importId")]
    public string? ImportId { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("importDefinitionId")]
    public int? ImportDefinitionId { get; init; } = 0;

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("importStatus")]
    public string? ImportStatus { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("errorMessage")]
    public JsonElement? ErrorMessage { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("submittedCount")]
    public int? SubmittedCount { get; init; } = 0;

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("unsubmittedCount")]
    public int? UnsubmittedCount { get; init; } = 0;

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("createdCount")]
    public int? CreatedCount { get; init; } = 0;

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("updatedCount")]
    public int? UpdatedCount { get; init; } = 0;

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("failedCount")]
    public int? FailedCount { get; init; } = 0;

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("rejectedCount")]
    public int? RejectedCount { get; init; } = 0;

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(Data? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return AccountId.ValueEquals(other.AccountId)
            && ImportId.ValueEquals(other.ImportId)
            && ImportDefinitionId.ValueEquals(other.ImportDefinitionId)
            && ImportStatus.ValueEquals(other.ImportStatus)
            && ErrorMessage.ValueEquals(other.ErrorMessage)
            && SubmittedCount.ValueEquals(other.SubmittedCount)
            && UnsubmittedCount.ValueEquals(other.UnsubmittedCount)
            && CreatedCount.ValueEquals(other.CreatedCount)
            && UpdatedCount.ValueEquals(other.UpdatedCount)
            && FailedCount.ValueEquals(other.FailedCount)
            && RejectedCount.ValueEquals(other.RejectedCount)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(AccountId);
        hash.AddValue(ImportId);
        hash.AddValue(ImportDefinitionId);
        hash.AddValue(ImportStatus);
        hash.AddValue(ErrorMessage);
        hash.AddValue(SubmittedCount);
        hash.AddValue(UnsubmittedCount);
        hash.AddValue(CreatedCount);
        hash.AddValue(UpdatedCount);
        hash.AddValue(FailedCount);
        hash.AddValue(RejectedCount);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
