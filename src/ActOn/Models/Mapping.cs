using System.Text.Json.Serialization;
using ActOn.Core.Models;

namespace ActOn.Models;

public record Mapping
{
    /// <summary>
    /// Header value in the source file
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("csvColumn")]
    public string? CsvColumn { get; init; }

    /// <summary>
    /// Target field name in Act-On
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("actonColumn")]
    public string? ActonColumn { get; init; }

    /// <summary>
    /// Should an existing value in Act-On be replaced, including with a NULL/Empty string from the source file.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("overwriteExistingValue")]
    public bool? OverwriteExistingValue { get; init; }

    /// <summary>
    /// Leave blank or omit for most field types. Required for Date. Provide the format of the date such as "yyyy-MM-dd" (Follow LDML patterns.)
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("dataFormat")]
    public string? DataFormat { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
