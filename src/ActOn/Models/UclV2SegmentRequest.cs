using System.Text.Json.Serialization;
using ActOn.Core.Models;
using ActOn.Models.Enums;

namespace ActOn.Models;

public record UclV2SegmentRequest
{
    [JsonPropertyName("name")]
    public required string Name { get; init; }

    /// <summary>
    /// For top-level segments, set this to "l-unified-contacts"
    /// </summary>
    [JsonPropertyName("parentId")]
    public required string ParentId { get; init; }

    /// <summary>
    /// See "What's Next" for information on segmentation types.
    /// </summary>
    [JsonPropertyName("type")]
    public required Type2 Type { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("filter")]
    public object? Filter { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
