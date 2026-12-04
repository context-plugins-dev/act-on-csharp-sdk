using System;
using System.Text.Json.Serialization;
using ActOn.Core.Models;

namespace ActOn.Models;

/// <summary>
/// The validation request details
/// </summary>
public record ValidationRequestDto
{
    /// <summary>
    /// The file to validate.
    /// </summary>
    [JsonPropertyName("file")]
    public required BinaryContent File
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The type of file being ingested. Either csv or json. Default is csv.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("fileType")]
    public string? FileType { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
