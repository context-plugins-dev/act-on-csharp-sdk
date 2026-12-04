using System.Text.Json.Serialization;
using ActOn.Core.Models;

namespace ActOn.Models;

public record UclV2ImportDefinitionResponse
{
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("data")]
    public DataUclV2ImportDefinitionResponse? Data { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
