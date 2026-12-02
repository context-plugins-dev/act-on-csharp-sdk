using System.Text.Json.Serialization;
using ActOn.Core.Models;

namespace ActOn.Models;

public record IncomingTraffic
{
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Default")]
    public int? Default { get; init; } = 0;

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
