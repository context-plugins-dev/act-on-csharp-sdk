using System.Collections.Generic;
using System.Text.Json.Serialization;
using ActOn.Core.Models;

namespace ActOn.Models;

public record UclV2SegmentContactsRequest1
{
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ADD STRING")]
    public IReadOnlyList<string>? AddString { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
