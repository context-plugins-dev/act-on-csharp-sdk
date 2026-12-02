using System.Collections.Generic;
using System.Text.Json.Serialization;
using ActOn.Core.Models;

namespace ActOn.Models;

public record UclV2ImportDefinitionRequest1
{
    /// <summary>
    /// The Act-On account ID
    /// </summary>
    [JsonPropertyName("accountId")]
    public required string AccountId { get; init; }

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
    public required string ImportDefinitionName { get; init; }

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
    public required IReadOnlyList<object> Mappings { get; init; }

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
}
