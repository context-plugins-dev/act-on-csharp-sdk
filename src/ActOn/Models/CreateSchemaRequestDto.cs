using System.Collections.Generic;
using System.Text.Json.Serialization;
using ActOn.Core.Models;

namespace ActOn.Models;

/// <summary>
/// The schema creation details
/// </summary>
public record CreateSchemaRequestDto
{
    /// <summary>
    /// Name of the custom object
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("name")]
    public string? Name { get; init; }

    /// <summary>
    /// Description of the custom object
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("description")]
    public string? Description { get; init; }

    /// <summary>
    /// Data type of the custom object
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("dataType")]
    public string? DataType { get; init; }

    /// <summary>
    /// List of fields in the custom object
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("fields")]
    public IReadOnlyList<FieldDefinitionDto>? Fields { get; init; }

    /// <summary>
    /// List of required fields in the custom object
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("requiredFields")]
    public IReadOnlyList<string>? RequiredFields { get; init; }

    /// <summary>
    /// List of unique fields in the custom object
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("uniqueFieldSet")]
    public IReadOnlyList<string>? UniqueFieldSet { get; init; }

    /// <summary>
    /// Field name that contains the event timestamp
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("eventTimestampField")]
    public string? EventTimestampField { get; init; }

    /// <summary>
    /// Field name that contains the primary email
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("primaryEmailField")]
    public string? PrimaryEmailField { get; init; }

    /// <summary>
    /// Field name that contains the external id
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("externalIdField")]
    public string? ExternalIdField { get; init; }

    /// <summary>
    /// Field name that contains the object type
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("objectTypeField")]
    public string? ObjectTypeField { get; init; }

    /// <summary>
    /// List of relationships of the custom object
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("relationships")]
    public IReadOnlyList<RelationshipDefinitionDto>? Relationships { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
