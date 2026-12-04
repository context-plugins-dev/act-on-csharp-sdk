using System;
using System.Collections.Generic;
using System.Text.Json;
using System.Text.Json.Serialization;
using ActOn.Core.Extensions;
using ActOn.Core.Models;

namespace ActOn.Models;

public record UclV2ImportDefinitionRequestUpdateAnImportDefinition
{
    /// <summary>
    /// The Act-On account ID
    /// </summary>
    [JsonPropertyName("accountId")]
    public required string AccountId
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// An optional attribute to specify CSV delimiter.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("delimiter")]
    public string? Delimiter { get; init; } = "COMMA";

    /// <summary>
    /// The id of the Import Definition
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("importDefinitionId")]
    public int? ImportDefinitionId { get; init; }

    /// <summary>
    /// The name of the Import Definition
    /// </summary>
    [JsonPropertyName("importDefinitionName")]
    public required string ImportDefinitionName
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// An optional list of segments for the imported records to join
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("importSegmentIds")]
    public IReadOnlyList<string>? ImportSegmentIds { get; init; }

    /// <summary>
    /// Field mappings for the import
    /// </summary>
    [JsonPropertyName("mappings")]
    public required IReadOnlyList<JsonElement> Mappings
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The merge strategy to use for the import
    /// </summary>
    [JsonPropertyName("mergeStrategy")]
    public string MergeStrategy { get; init; } = "EMAIL";

    /// <summary>
    /// Required value for EXTERNAL_ID mergeStrategy
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("objectType")]
    public string? ObjectType { get; init; }

    /// <summary>
    /// An optional attribute to specify CSV delimiter.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("quote")]
    public string? Quote { get; init; } = "QUOTE";

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(UclV2ImportDefinitionRequestUpdateAnImportDefinition? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return AccountId.ValueEquals(other.AccountId)
            && Delimiter.ValueEquals(other.Delimiter)
            && ImportDefinitionId.ValueEquals(other.ImportDefinitionId)
            && ImportDefinitionName.ValueEquals(other.ImportDefinitionName)
            && ImportSegmentIds.ValueEquals(other.ImportSegmentIds)
            && Mappings.ValueEquals(other.Mappings)
            && MergeStrategy.ValueEquals(other.MergeStrategy)
            && ObjectType.ValueEquals(other.ObjectType)
            && Quote.ValueEquals(other.Quote)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(AccountId);
        hash.AddValue(Delimiter);
        hash.AddValue(ImportDefinitionId);
        hash.AddValue(ImportDefinitionName);
        hash.AddValue(ImportSegmentIds);
        hash.AddValue(Mappings);
        hash.AddValue(MergeStrategy);
        hash.AddValue(ObjectType);
        hash.AddValue(Quote);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
