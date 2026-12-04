using System.Text.Json.Serialization;
using ActOn.Core.Models;

namespace ActOn.Models;

public record Api1ListRequestUpdateOrMergeAList
{
    /// <summary>
    /// Set field quote character ("NONE", "SINGLE_QUOTE", "DOUBLE_QUOTE")
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("quotecharacter")]
    public string? Quotecharacter { get; init; }

    /// <summary>
    /// A JSON formatted object to describe the structure of the list that is being uploaded.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("uploadspecs")]
    public string? Uploadspecs { get; init; }

    /// <summary>
    /// A JSON formatted object to describe the structure of how the list is merged.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("mergespecs")]
    public string? Mergespecs { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("file")]
    public BinaryContent? File { get; init; }

    /// <summary>
    /// Does the first row of the source data contain a heading? ("Y","N")
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("headings")]
    public string? Headings { get; init; } = "Y";

    /// <summary>
    /// Set field separator character ("COMMA", "SEMICOLON" )
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("fieldseparator")]
    public string? Fieldseparator { get; init; }

    /// <summary>
    /// Do you want values in the destination list to be overwritten by blanks if the source list is blank for the corresponding column? ("Y", "N")
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("putEmptyValues")]
    public string? PutEmptyValues { get; init; } = "N";

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
