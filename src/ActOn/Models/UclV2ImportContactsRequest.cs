using System.Text.Json.Serialization;
using ActOn.Core.Models;

namespace ActOn.Models;

public record UclV2ImportContactsRequest
{
    /// <summary>
    /// CSV with contact data matching the provided import definition. Limit of 200MB.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("file")]
    public BinaryContent? File { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
