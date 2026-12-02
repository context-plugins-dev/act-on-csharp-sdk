using System.Text.Json.Serialization;
using ActOn.Core.Models;

namespace ActOn.Models;

public record Api1ListRequest
{
    /// <summary>
    /// Specify list name
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("listname")]
    public string? Listname { get; init; }

    /// <summary>
    /// A JSON formatted object to describe the structure of the list that is being created.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("uploadspecs")]
    public string? Uploadspecs { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("file")]
    public BinaryContent? File { get; init; }

    /// <summary>
    /// Set field quote character.&lt;p&gt; ("NONE", "SINGLE_QUOTE", "DOUBLE_QUOTE")&lt;/p&gt;
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("quotecharacter")]
    public string? Quotecharacter { get; init; }

    /// <summary>
    /// Set field separator character.&lt;p&gt; ("COMMA", "SEMICOLON" )&lt;/p&gt;
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("fieldseparator")]
    public string? Fieldseparator { get; init; }

    /// <summary>
    /// Does the first row of the source data contain a heading?&lt;p&gt; ("Y","N")&lt;/p&gt;
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("headings")]
    public string? Headings { get; init; }

    /// <summary>
    /// Specify the folder name to store the list. Lists are stored in the default folder by default.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("foldername")]
    public string? Foldername { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
