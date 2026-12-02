using System.Text.Json.Serialization;
using ActOn.Core.Models;

namespace ActOn.Models;

public record UclV2ImportContactsResponse
{
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("data")]
    public Data? Data { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
